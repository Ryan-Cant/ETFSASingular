namespace EtfSA.Integrations.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EtfSA.Integrations.Contracts.Dtos.Kycdd;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Dtos.Kycdd;
using MaintenanceDocument = EtfSA.Maintenance.Models.Models.Document;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Contracts.Services;

/// <summary>
/// Orchestration service for KYCDD webhook processing.
/// Implements the 11-step individual investor flow and partial legal entity flow,
/// matching the VB KYCDDController + Investor.vb + InvestorIntegration.vb logic.
/// </summary>
public class KycddWebhookOrchestrationService(
  IInvestorQueryService investorQueryService,
  IInvestorCommandService investorCommandService,
  IMaintenanceQueryService maintenanceQueryService,
  IMaintenanceCommandService maintenanceCommandService,
  IKycddClient kycddClient,
  IHttpClientFactory httpClientFactory,
  ILogger<KycddWebhookOrchestrationService> logger) : IKycddWebhookOrchestrationService
{
  // Well-known portfolio type names for matching.
  private const string TaxFreePortfolioType = "Tax Free";
  private const string DiscretionaryPortfolioType = "Discretionary";

  /// <inheritdoc/>
  public async Task ProcessInvestorIndividualAsync(KycddInvestorPayload payload)
  {
    // Step 3: Look up investor by KYCDD ClientID.
    var investor = await investorQueryService
      .GetInvestorByExternalRegistrationIdAsync(payload.ClientId!)
      .ConfigureAwait(false)
      ?? throw new InvalidOperationException(
        $"Investor not found for KYCDD ClientID '{payload.ClientId}'.");

    // Step 4: Update personal information (~20 fields).
    await UpdateInvestorPersonalInformationAsync(investor, payload).ConfigureAwait(false);

    // Step 5: Create investor bank detail.
    await CreateInvestorBankDetailAsync(investor, payload).ConfigureAwait(false);

    // Step 6: Fetch and save verified documents from KYCDD.
    await FetchAndSaveVerifiedDocumentsAsync(investor, payload.ClientId!).ConfigureAwait(false);

    // Step 7: Update third-party bank details.
    await UpdateThirdPartyBankDetailsAsync(investor, payload).ConfigureAwait(false);

    // Step 8: Handle foreign tax.
    await HandleForeignTaxAsync(investor, payload).ConfigureAwait(false);

    // Step 9: Create investor portfolios.
    await CreateInvestorPortfoliosAsync(investor, payload).ConfigureAwait(false);

    // Step 10: Handle authorised representative (minor investor flow).
    await HandleAuthorisedRepresentativeAsync(investor, payload).ConfigureAwait(false);

    // First save before registration step.
    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    // Step 11: Handle registration step.
    await HandleRegistrationStepAsync(investor, payload).ConfigureAwait(false);

    // Second save after registration step.
    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    logger.LogInformation(
      "KYCDD individual webhook processed for investor {InvestorId}, step: {Step}",
      investor.InvestorId, payload.Step);
  }

  /// <inheritdoc/>
  public async Task ProcessLegalEntityAsync(KycddLegalEntityPayload payload)
  {
    var rep = payload.AuthorisedRepresentative?.FirstOrDefault();
    if (rep == null)
    {
      logger.LogWarning("KYCDD legal entity payload has no authorised representative.");
      return;
    }

    // Look up investor by the representative's ClientID.
    var investor = await investorQueryService
      .GetInvestorByExternalRegistrationIdAsync(rep.ClientId!)
      .ConfigureAwait(false)
      ?? throw new InvalidOperationException(
        $"Investor not found for KYCDD ClientID '{rep.ClientId}'.");

    // Fetch verified documents for this representative.
    await FetchAndSaveVerifiedDocumentsAsync(investor, rep.ClientId!).ConfigureAwait(false);

    // Map representative personal fields.
    MapAuthorisedRepresentativeFields(investor, rep);

    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    // TODO: Populate company data (VB has this as a TODO as well).

    logger.LogInformation(
      "KYCDD legal entity webhook processed for investor {InvestorId}",
      investor.InvestorId);
  }

  private async Task UpdateInvestorPersonalInformationAsync(
    Investor investor, KycddInvestorPayload payload)
  {
    investor.FirstNames = CombineNames(payload.FirstName, payload.MiddleName) ?? investor.FirstNames;
    investor.Surname = payload.Surname ?? investor.Surname;
    investor.EmailAddress = payload.Email;
    investor.CellphoneNo = payload.CellNumber;
    investor.IDNumber = payload.IdNumber;
    investor.PassportNo = payload.PassportNumber;
    investor.DateOfBirth = payload.DateOfBirth;
    investor.Gender = payload.Gender;
    investor.ForeignTaxNo = payload.TaxNumber;

    // Address fields.
    investor.AddressLine1 = CombineAddress(
      payload.PhysicalAddress1, payload.PhysicalAddress2, payload.PhysicalSuburb);
    investor.City = payload.PhysicalCity;
    investor.PostalCode = payload.PhysicalPostCode;

    // Province lookup by name.
    if (!string.IsNullOrEmpty(payload.PhysicalProvince))
    {
      var province = await maintenanceQueryService
        .GetProvinceByNameAsync(payload.PhysicalProvince)
        .ConfigureAwait(false);
      if (province != null)
      {
        investor.ProvinceId = province.ProvinceId;
      }
      else
      {
        logger.LogWarning("Province not found for name: {Province}", payload.PhysicalProvince);
      }
    }

    // Country lookup by ISO code.
    if (!string.IsNullOrEmpty(payload.PhysicalCountry))
    {
      var country = await maintenanceQueryService
        .GetCountryByCodeAsync(payload.PhysicalCountry)
        .ConfigureAwait(false);
      if (country != null)
      {
        investor.CountryId = country.CountryId;
      }
      else
      {
        logger.LogWarning("Country not found for code: {Country}", payload.PhysicalCountry);
      }
    }
  }

  private async Task CreateInvestorBankDetailAsync(
    Investor investor, KycddInvestorPayload payload)
  {
    if (string.IsNullOrEmpty(payload.AccountNumber))
    {
      return;
    }

    string accountNumber = payload.AccountNumber.Replace(" ", "");

    // Check for duplicate.
    bool exists = investor.BankDetails
      .Any(bankDtl => bankDtl.AccountNo.Replace(" ", "") == accountNumber);
    if (exists)
    {
      return;
    }

    var bankDetail = new InvestorBankDetail
    {
      InvestorId = investor.InvestorId,
      AccountName = payload.AccountHolderName ?? "",
      AccountNo = accountNumber,
      BranchCode = payload.BranchNumber ?? "",
    };

    // Bank lookup by name.
    if (!string.IsNullOrEmpty(payload.BankName))
    {
      var bank = await maintenanceQueryService
        .GetBankByNameAsync(payload.BankName)
        .ConfigureAwait(false);
      if (bank != null)
      {
        bankDetail.BankId = bank.BankId;
      }
    }

    // Account type lookup by name.
    if (!string.IsNullOrEmpty(payload.AccountType))
    {
      var accountType = await maintenanceQueryService
        .GetBankAccountTypeByNameAsync(payload.AccountType)
        .ConfigureAwait(false);
      if (accountType != null)
      {
        bankDetail.BankAccountTypeId = accountType.BankAccountTypeId;
      }
    }

    await investorCommandService.SaveBankDetailAsync(bankDetail).ConfigureAwait(false);
  }

  private async Task FetchAndSaveVerifiedDocumentsAsync(
    Investor investor, string clientId)
  {
    ClientDocumentsResponse? docs;
    try
    {
      docs = await kycddClient.GetClientDocumentsAsync(
        new ClientDocumentRequest { ClientId = clientId })
        .ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex, "Failed to fetch KYCDD documents for ClientID {ClientId}", clientId);
      return;
    }

    if (docs == null)
    {
      return;
    }

    // Map KYCDD document types to local DocumentTypeIds.
    // 1 = Identity, 2 = Proof of Address, 3 = Tax Document.
    await TryDownloadAndSaveDocumentAsync(investor, docs.IdentityDocument, 1)
      .ConfigureAwait(false);
    await TryDownloadAndSaveDocumentAsync(investor, docs.ProofOfAddress, 2)
      .ConfigureAwait(false);
    await TryDownloadAndSaveDocumentAsync(investor, docs.ProofOfTax, 3)
      .ConfigureAwait(false);
    await TryDownloadAndSaveDocumentAsync(investor, docs.BankingDocuments, 4)
      .ConfigureAwait(false);
  }

  private async Task TryDownloadAndSaveDocumentAsync(
    Investor investor, EtfSA.Integrations.Models.Dtos.Kycdd.Document? docRef, int documentTypeId)
  {
    if (docRef == null || string.IsNullOrEmpty(docRef.Link))
    {
      return;
    }

    try
    {
      // Download the document from the KYCDD link.
      using var httpClient = httpClientFactory.CreateClient();
      byte[] fileContent = await httpClient.GetByteArrayAsync(docRef.Link).ConfigureAwait(false);

      // Save the blob.
      var document = new MaintenanceDocument
      {
        DocumentName = docRef.Name ?? "kycdd-document",
        ContentType = "application/octet-stream",
        FileContent = fileContent,
        FileSize = fileContent.Length,
      };

      var savedDoc = await maintenanceCommandService.SaveDocumentAsync(document)
        .ConfigureAwait(false);

      if (savedDoc == null)
      {
        return;
      }

      // Save the InvestorDocument metadata.
      var investorDocument = new InvestorDocument
      {
        InvestorId = investor.InvestorId,
        DocumentTypeId = documentTypeId,
        DocumentId = savedDoc.DocumentId,
        DocumentName = docRef.Name ?? "kycdd-document",
      };

      await investorCommandService.SaveDocumentAsync(investorDocument).ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      logger.LogWarning(ex,
        "Failed to download KYCDD document '{Name}' for investor {InvestorId}",
        docRef.Name, investor.InvestorId);
    }
  }

  private async Task UpdateThirdPartyBankDetailsAsync(
    Investor investor, KycddInvestorPayload payload)
  {
    if (payload.ThirdPartyBankDetails == null || payload.ThirdPartyBankDetails.Count == 0)
    {
      return;
    }

    foreach (var tp in payload.ThirdPartyBankDetails)
    {
      if (string.IsNullOrEmpty(tp.AccountNumber))
      {
        continue;
      }

      string accountNumber = tp.AccountNumber.Replace(" ", "");
      bool exists = investor.BankDetails
        .Any(bankDtl => bankDtl.AccountNo.Replace(" ", "") == accountNumber);
      if (exists)
      {
        continue;
      }

      var bankDetail = new InvestorBankDetail
      {
        InvestorId = investor.InvestorId,
        AccountName = tp.AccountHolderName ?? "",
        AccountNo = accountNumber,
        BranchCode = tp.BranchNumber ?? "",
        ThirdPartyIDNo = tp.ThirdPartyIdNo,
      };

      if (!string.IsNullOrEmpty(tp.BankName))
      {
        var bank = await maintenanceQueryService.GetBankByNameAsync(tp.BankName)
          .ConfigureAwait(false);
        if (bank != null)
        {
          bankDetail.BankId = bank.BankId;
        }
      }

      if (!string.IsNullOrEmpty(tp.AccountType))
      {
        var accountType = await maintenanceQueryService
          .GetBankAccountTypeByNameAsync(tp.AccountType)
          .ConfigureAwait(false);
        if (accountType != null)
        {
          bankDetail.BankAccountTypeId = accountType.BankAccountTypeId;
        }
      }

      await investorCommandService.SaveBankDetailAsync(bankDetail).ConfigureAwait(false);
    }
  }

  private async Task HandleForeignTaxAsync(
    Investor investor, KycddInvestorPayload payload)
  {
    bool hasForeignTax = string.Equals(
      payload.RegisteredForTaxInAnotherCountry, "Yes", StringComparison.OrdinalIgnoreCase);

    if (!hasForeignTax)
    {
      return;
    }

    if (string.IsNullOrEmpty(payload.ForeignTaxCountry))
    {
      return;
    }

    var country = await maintenanceQueryService
      .GetCountryByCodeAsync(payload.ForeignTaxCountry)
      .ConfigureAwait(false);

    if (country == null)
    {
      logger.LogWarning("Foreign tax country not found for code: {Code}", payload.ForeignTaxCountry);
      return;
    }

    var foreignTax = new InvestorForeignTax
    {
      InvestorId = investor.InvestorId,
      CountryId = country.CountryId,
      TaxNumber = payload.ForeignTaxNumber,
    };

    await investorCommandService.SaveForeignTaxAsync(foreignTax).ConfigureAwait(false);
  }

  private async Task CreateInvestorPortfoliosAsync(
    Investor investor, KycddInvestorPayload payload)
  {
    if (payload.PortfolioTypesSelection == null)
    {
      return;
    }

    var portfolioTypes = await maintenanceQueryService.GetPortfolioTypeLookupsAsync()
      .ConfigureAwait(false);

    if (payload.PortfolioTypesSelection.TaxFree)
    {
      var taxFreeType = portfolioTypes
        .FirstOrDefault(pt => pt.PortfolioTypeName.Contains(TaxFreePortfolioType,
          StringComparison.OrdinalIgnoreCase));
      if (taxFreeType != null &&
        !investor.Portfolios.Any(portfolio => portfolio.PortfolioTypeId == taxFreeType.PortfolioTypeId))
      {
        var portfolio = new Portfolio
        {
          InvestorId = investor.InvestorId,
          PortfolioTypeId = taxFreeType.PortfolioTypeId,
        };
        await investorCommandService.SavePortfolioAsync(portfolio).ConfigureAwait(false);
      }
    }

    if (payload.PortfolioTypesSelection.Discretionary)
    {
      var discretionaryType = portfolioTypes
        .FirstOrDefault(pt => pt.PortfolioTypeName.Contains(DiscretionaryPortfolioType,
          StringComparison.OrdinalIgnoreCase));
      if (discretionaryType != null &&
        !investor.Portfolios.Any(portfolio => portfolio.PortfolioTypeId == discretionaryType.PortfolioTypeId))
      {
        var portfolio = new Portfolio
        {
          InvestorId = investor.InvestorId,
          PortfolioTypeId = discretionaryType.PortfolioTypeId,
        };
        await investorCommandService.SavePortfolioAsync(portfolio).ConfigureAwait(false);
      }
    }
  }

  private async Task HandleAuthorisedRepresentativeAsync(
    Investor investor, KycddInvestorPayload payload)
  {
    if (payload.ParentGuardian == null || payload.ParentGuardian.Count == 0)
    {
      return;
    }

    var guardian = payload.ParentGuardian[0];

    // Create or update the parent/guardian investor.
    var arInvestor = await investorQueryService
      .GetInvestorByIdNumberAsync(guardian.IdNumber ?? "")
      .ConfigureAwait(false);

    if (arInvestor == null)
    {
      arInvestor = new Investor
      {
        InvestorTypeId = 1, // Individual
        InvestorStatusId = 1,
        FirstNames = CombineNames(guardian.FirstName, guardian.MiddleName) ?? "",
        Surname = guardian.Surname ?? "",
        EmailAddress = guardian.Email,
        CellphoneNo = guardian.CellNumber,
        IDNumber = guardian.IdNumber,
        DateOfBirth = guardian.DateOfBirth,
        Gender = guardian.Gender,
        ForeignTaxNo = guardian.TaxNumber,
      };

      await investorCommandService.SaveInvestorAsync(arInvestor).ConfigureAwait(false);
    }

    // Create InvestorLink if not already linked.
    var links = await investorQueryService
      .GetLinksForInvestorAsync(investor.InvestorId)
      .ConfigureAwait(false);

    bool alreadyLinked = links.Any(link => link.LinkedInvestorId == arInvestor.InvestorId);
    if (!alreadyLinked)
    {
      var link = new InvestorLink
      {
        InvestorId = investor.InvestorId,
        LinkedInvestorId = arInvestor.InvestorId,
      };
      await investorCommandService.SaveLinkAsync(link).ConfigureAwait(false);
    }

    // Fetch and save guardian documents.
    if (!string.IsNullOrEmpty(guardian.IdNumber))
    {
      // TODO: Fetch guardian-specific documents from KYCDD.
      // The VB implementation uses the guardian's own KYCDD ClientID here.
    }
  }

  private async Task HandleRegistrationStepAsync(
    Investor investor, KycddInvestorPayload payload)
  {
    if (string.IsNullOrEmpty(payload.Step))
    {
      return;
    }

    switch (payload.Step.ToLowerInvariant())
    {
      case "incomplete":
      case "awaiting_review":
        // Just update status tracking — no action needed.
        logger.LogInformation(
          "Investor {InvestorId} at registration step: {Step}",
          investor.InvestorId, payload.Step);
        break;

      case "passed":
        // Accept portfolios.
        foreach (var portfolio in investor.Portfolios)
        {
          if (portfolio.TermsAcceptedDate == null)
          {
            portfolio.TermsAcceptedDate = DateTime.UtcNow;
            await investorCommandService.SavePortfolioAsync(portfolio).ConfigureAwait(false);
          }
        }

        // Create political sensitivity record if applicable.
        bool isPep = string.Equals(payload.PoliticallyExposed, "Yes", StringComparison.OrdinalIgnoreCase);
        bool isPepRelated = string.Equals(payload.PoliticallyExposedRelated, "Yes", StringComparison.OrdinalIgnoreCase);
        if (isPep || isPepRelated)
        {
          var ps = new PoliticalSensitivity
          {
            InvestorId = investor.InvestorId,
            AssociatedInd = isPepRelated,
            Position = payload.PoliticallyExposedDescription,
          };
          await investorCommandService.SavePoliticalSensitivityAsync(ps).ConfigureAwait(false);
        }

        // Mark FICA as verified.
        investor.FicaVerified = true;
        investor.FicaStatusIdIdentity = 1; // Verified
        investor.FicaStatusIdAddress = 1;
        investor.FicaStatusIdTaxNumber = 1;

        // TODO: Authorise all KYCDD documents (matching VB AuthoriseKYCDDDocuments).
        // TODO: Insert InvestorStatusHistory record.

        logger.LogInformation("Investor {InvestorId} registration passed", investor.InvestorId);
        break;

      default:
        logger.LogWarning(
          "Unknown registration step '{Step}' for investor {InvestorId}",
          payload.Step, investor.InvestorId);
        break;
    }
  }

  private static void MapAuthorisedRepresentativeFields(
    Investor investor, KycddAuthorisedRepresentative rep)
  {
    investor.FirstNames = CombineNames(rep.FirstName, rep.MiddleName) ?? investor.FirstNames;
    investor.Surname = rep.Surname ?? investor.Surname;
    investor.EmailAddress = rep.Email;
    investor.CellphoneNo = rep.CellNumber;
    investor.IDNumber = rep.IdNumber;
    investor.PassportNo = rep.PassportNumber;
    investor.DateOfBirth = rep.DateOfBirth;
    investor.Gender = rep.Gender;
    investor.ForeignTaxNo = rep.TaxNumber;
    investor.AddressLine1 = rep.PhysicalAddress1;
    investor.City = rep.PhysicalCity;
    investor.PostalCode = rep.PhysicalPostCode;
  }

  private static string? CombineNames(string? first, string? middle)
  {
    if (string.IsNullOrEmpty(first))
    {
      return middle;
    }
    if (string.IsNullOrEmpty(middle))
    {
      return first;
    }
    return $"{first} {middle}";
  }

  private static string? CombineAddress(string? line1, string? line2, string? suburb)
  {
    var parts = new[] { line1, line2, suburb }
      .Where(part => !string.IsNullOrEmpty(part));
    string combined = string.Join(", ", parts);
    return string.IsNullOrEmpty(combined) ? null : combined;
  }
}
