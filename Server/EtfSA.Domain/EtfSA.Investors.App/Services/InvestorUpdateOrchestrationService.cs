namespace EtfSA.Investors.App.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Contracts.Dtos;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Orchestrates investor profile updates with optional FICA document verification.
/// BypassFicaSubmit is checked before any external FICA calls.
/// Matches VB InvestorController address-details, tax-details, and investor-identity logic.
/// </summary>
public class InvestorUpdateOrchestrationService(
  IInvestorQueryService investorQueryService,
  IInvestorCommandService investorCommandService,
  ILogger<InvestorUpdateOrchestrationService> logger) : IInvestorUpdateOrchestrationService
{
  /// <summary>Investor status ID indicating FICA verification is complete.</summary>
  private const int FicaVerifiedInvestorStatusId = 8;

  /// <summary>Investor status ID indicating the investor is ready to invest.</summary>
  private const int ReadyToInvestInvestorStatusId = 9;

  /// <inheritdoc/>
  public async Task UpdateAddressDetailsAsync(UpdateAddressCommand command)
  {
    var investor = await investorQueryService.GetInvestorAsync(command.InvestorId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor not found.");

    if (command.AddressDetail != null)
    {
      investor.AddressLine1 = command.AddressDetail.AddressLine1;
      investor.AddressLine2 = command.AddressDetail.AddressLine2;
      investor.City = command.AddressDetail.City;
      investor.PostalCode = command.AddressDetail.PostalCode;
      investor.ProvinceId = command.AddressDetail.ProvinceId;
      investor.CountryId = command.AddressDetail.CountryId;
    }

    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    // Link proof of address document
    if (command.DocumentId.HasValue && command.DocumentId.Value > 0)
    {
      var doc = new InvestorDocument
      {
        InvestorId = command.InvestorId,
        DocumentId = command.DocumentId.Value,
        DocumentTypeId = (int)DocumentTypeEnum.ProofOfAddress,
      };
      await investorCommandService.SaveDocumentAsync(doc).ConfigureAwait(false);
    }

    // FICA verification — bypassed by default (BypassFicaSubmit = true in VB)
    await TryVerifyFicaAsync(investor, "address").ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task UpdateTaxDetailsAsync(InvestorTaxDetailCommand command)
  {
    var investor = await investorQueryService.GetInvestorAsync(command.InvestorId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor not found.");

    // Default empty tax number to "0000000000" (matching VB behavior)
    investor.ForeignTaxNo = string.IsNullOrWhiteSpace(command.TaxNumber) ? "0000000000" : command.TaxNumber;

    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    // Handle foreign tax records
    if (command.InvestorForeignTaxes != null)
    {
      var existingTaxes = await investorQueryService
        .GetForeignTaxesForInvestorAsync(command.InvestorId)
        .ConfigureAwait(false);

      foreach (var taxDto in command.InvestorForeignTaxes)
      {
        var existing = existingTaxes
          .FirstOrDefault(foreignTax => foreignTax.InvestorForeignTaxId == taxDto.InvestorForeignTaxId);

        if (existing != null)
        {
          // Update existing — need to load full entity
          var foreignTax = new InvestorForeignTax
          {
            InvestorForeignTaxId = existing.InvestorForeignTaxId,
            InvestorId = command.InvestorId,
            TaxNumber = taxDto.TaxNumber,
            CountryId = taxDto.CountryId ?? 0,
          };
          await investorCommandService.SaveForeignTaxAsync(foreignTax).ConfigureAwait(false);
        }
        else
        {
          // Create new
          var newTax = new InvestorForeignTax
          {
            InvestorId = command.InvestorId,
            TaxNumber = taxDto.TaxNumber,
            CountryId = taxDto.CountryId ?? 0,
          };
          await investorCommandService.SaveForeignTaxAsync(newTax).ConfigureAwait(false);
        }
      }
    }

    // Link tax document
    if (command.DocumentId.HasValue && command.DocumentId.Value > 0)
    {
      var doc = new InvestorDocument
      {
        InvestorId = command.InvestorId,
        DocumentId = command.DocumentId.Value,
        DocumentTypeId = (int)DocumentTypeEnum.TaxDocument,
      };
      await investorCommandService.SaveDocumentAsync(doc).ConfigureAwait(false);
    }

    await TryVerifyFicaAsync(investor, "tax").ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task UpdateIdentityAsync(UpdateIdentityCommand command)
  {
    var investor = await investorQueryService.GetInvestorAsync(command.InvestorId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor not found.");

    if (command.IdNo != null)
    {
      investor.IDNumber = command.IdNo;
    }

    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    // Link identity document (no image combining — decision confirmed)
    if (command.DocumentId.HasValue && command.DocumentId.Value > 0)
    {
      var doc = new InvestorDocument
      {
        InvestorId = command.InvestorId,
        DocumentId = command.DocumentId.Value,
        DocumentTypeId = (int)DocumentTypeEnum.Identity,
      };
      await investorCommandService.SaveDocumentAsync(doc).ConfigureAwait(false);
    }

    await TryVerifyFicaAsync(investor, "identity").ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<bool> MarkReadyToInvestAsync(int investorId)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor not found.");

    if (investor.InvestorStatusId >= FicaVerifiedInvestorStatusId)
    {
      investor.ReadyToInvest = true;
      // TODO: Create InvestorStatusHistory record when SaveStatusHistoryAsync is available
      await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);
      return true;
    }

    return false;
  }

  /// <summary>
  /// Attempts FICA verification. Silently swallows exceptions (matches VB behavior).
  /// Currently bypassed — BypassFicaSubmit defaults to true.
  /// </summary>
  private async Task TryVerifyFicaAsync(Investors.Models.Models.Investor investor, string documentType)
  {
    try
    {
      // BypassFicaSubmit = true (default). When false, this would call ThisIsMe/FICA API.
      // TODO: Implement actual FICA verification via IThisIsMeClient when BypassFicaSubmit is configurable
      await Task.CompletedTask.ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      // VB silently swallows FICA verification errors
      logger.LogWarning(ex, "FICA verification failed for investor {InvestorId}, document type: {DocType}", investor.InvestorId, documentType);
    }
  }

  private enum DocumentTypeEnum
  {
    Identity = 1,
    ProofOfAddress = 2,
    TaxDocument = 3,
  }
}
