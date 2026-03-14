namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.BackgroundServices.Models;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Configuration;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Models;
using EtfSA.Maintenance.Models.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

/// <summary>
/// Scheduled program that synchronises instruments, investor details, fee configurations,
/// and model portfolios between the local database and the TAU (Global) platform.
/// Each of the four sub-jobs runs once per day.
/// Corresponds to ServerProgramId = 7.
/// </summary>
public class TauSynchronisationProgram : Infrastructure.ScheduledProgramBase
{
  private const string JobInstruments = "Instruments";
  private const string JobPersons = "Persons";
  private const string JobContracts = "Contracts";
  private const string JobModels = "Models";

  /// <summary>
  /// Initializes a new instance of the <see cref="TauSynchronisationProgram"/> class.
  /// </summary>
  /// <param name="serviceScopeFactory">The service scope factory.</param>
  /// <param name="logger">The logger.</param>
  public TauSynchronisationProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<TauSynchronisationProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 7;

  /// <inheritdoc/>
  protected override string ProgramName => "TAU Synchronisation Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 60_000; // Check every minute; jobs run once daily.

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    await RunSubJobIfDueAsync(JobInstruments, () => SyncInstrumentsAsync(serviceProvider, cancellationToken), serviceProvider).ConfigureAwait(false);
    await RunSubJobIfDueAsync(JobPersons, () => SyncPersonsAsync(serviceProvider, cancellationToken), serviceProvider).ConfigureAwait(false);
    await RunSubJobIfDueAsync(JobContracts, () => SyncContractsAsync(serviceProvider, cancellationToken), serviceProvider).ConfigureAwait(false);
    await RunSubJobIfDueAsync(JobModels, () => SyncModelPortfoliosAsync(serviceProvider, cancellationToken), serviceProvider).ConfigureAwait(false);
  }

  private async Task RunSubJobIfDueAsync(
    string jobName,
    Func<Task> job,
    IServiceProvider serviceProvider)
  {
    var lastRun = await GetLastRunDateAsync(serviceProvider, jobName).ConfigureAwait(false);

    if (lastRun.Date >= DateTime.UtcNow.Date)
    {
      return;
    }

    try
    {
      await job().ConfigureAwait(false);
      await MarkJobCompleteAsync(serviceProvider, jobName, DateTime.UtcNow).ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      await WriteLogAsync($"TAU sync sub-job '{jobName}' failed: {ex.Message}").ConfigureAwait(false);
    }
  }

  private async Task SyncInstrumentsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
  {
    var tauClient = serviceProvider.GetRequiredService<ITauApiClient>();
    var dbContext = serviceProvider.GetRequiredService<MaintenanceDbContext>();
    var settings = serviceProvider.GetRequiredService<IOptions<TauApiSettings>>().Value;

    // GET /rest/instruments/?limit={InstrumentLimit}
    // Response: { elements: [ { name, text, all_ids: ["urn:tau:persistent:...:0", "urn:tau:natural:instrument:{CODE}"] } ] }
    var listResponse = await tauClient.GetAsync<TauInstrumentListResponse>(
      $"rest/instruments/?limit={settings.InstrumentLimit}", cancellationToken).ConfigureAwait(false);

    if (listResponse?.Elements == null || listResponse.Elements.Count == 0)
    {
      await WriteLogAsync("TAU Instruments sync: no instruments returned.").ConfigureAwait(false);
      return;
    }

    var localInstruments = await dbContext.Instruments.ToListAsync(cancellationToken).ConfigureAwait(false);
    var today = DateTime.UtcNow.Date;
    int updated = 0;

    foreach (var tauInstr in listResponse.Elements)
    {
      // Code is in all_ids[1]: "urn:tau:natural:instrument:{CODE}" → split on ':' → index 4
      var naturalId = tauInstr.AllIds?.ElementAtOrDefault(1);
      if (string.IsNullOrEmpty(naturalId))
      {
        continue;
      }

      var parts = naturalId.Split(':');
      var code = parts.Length > 4 ? parts[4] : null;
      if (string.IsNullOrEmpty(code))
      {
        continue;
      }

      var local = localInstruments.FirstOrDefault(instrument =>
        string.Equals(instrument.InstrumentCode, code, StringComparison.OrdinalIgnoreCase));

      if (local == null)
      {
        continue;
      }

      try
      {
        // GET /rest/instruments/urn:tau:natural:instrument:{code}/prices?start_date={T-1}&end_date={T}
        var priceUrl = $"rest/instruments/urn:tau:natural:instrument:{code}/prices" +
          $"?start_date={today.AddDays(-1):yyyy-MM-dd}&end_date={today:yyyy-MM-dd}";
        var priceResponse = await tauClient.GetAsync<TauPriceListResponse>(priceUrl, cancellationToken).ConfigureAwait(false);

        // Fallback: try last week if no prices today
        if (priceResponse?.Elements == null || priceResponse.Elements.Count == 0)
        {
          priceUrl = $"rest/instruments/urn:tau:natural:instrument:{code}/prices" +
            $"?start_date={today.AddDays(-8):yyyy-MM-dd}&end_date={today:yyyy-MM-dd}";
          priceResponse = await tauClient.GetAsync<TauPriceListResponse>(priceUrl, cancellationToken).ConfigureAwait(false);
        }

        var latestPrice = priceResponse?.Elements?.LastOrDefault();

        if (latestPrice == null)
        {
          continue;
        }

        if (decimal.TryParse(latestPrice.SellPrice?.Number, out var sellPrice))
        {
          local.SellPrice = sellPrice;
        }

        if (decimal.TryParse(latestPrice.BuyPrice?.Number, out var buyPrice))
        {
          local.BuyPrice = buyPrice;
        }

        updated++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Failed to get prices for instrument '{code}': {ex.Message}").ConfigureAwait(false);
      }
    }

    await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    await WriteLogAsync($"Instruments sync complete: {updated} prices updated.").ConfigureAwait(false);
  }

  private async Task SyncPersonsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
  {
    var tauClient = serviceProvider.GetRequiredService<ITauApiClient>();
    var investorsDb = serviceProvider.GetRequiredService<InvestorsDbContext>();
    var maintenanceDb = serviceProvider.GetRequiredService<MaintenanceDbContext>();
    var settings = serviceProvider.GetRequiredService<IOptions<TauApiSettings>>().Value;

    var lastRun = await GetLastRunDateAsync(serviceProvider, JobPersons).ConfigureAwait(false);

    // Load countries lookup for TAU URN references.
    // TODO: Country entity has no TAU OID field — using country name as fallback in URNs.
    var countries = await maintenanceDb.Countries
      .ToDictionaryAsync(country => country.CountryId, cancellationToken)
      .ConfigureAwait(false);

    // --- Step 1: Update existing persons changed since last run ---
    var changedInvestors = await investorsDb.Investors
      .Where(investor => investor.ModifiedOn >= lastRun && investor.IDNumber != null)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    int updatedCount = 0;

    foreach (var investor in changedInvestors)
    {
      try
      {
        var personUrn = $"urn:tau:natural:person:{investor.IDNumber}";

        // Verify person exists in TAU before updating.
        try
        {
          await tauClient.GetAsync($"rest/party/people/{personUrn}", cancellationToken).ConfigureAwait(false);
        }
        catch
        {
          continue;
        }

        // POST contact_detail → follow submit_request
        var contactDetail = new TauContactDetail
        {
          Cell = investor.CellphoneNo ?? "",
          EmailAddress = investor.EmailAddress ?? "",
          HomePhone = investor.TelephoneNo ?? "",
          Fax = investor.FaxNo ?? "",
          Party = new TauReference { Id = personUrn }
        };

        var contactResp = await tauClient.PostAsync(
          $"rest/party/people/{personUrn}/contact_detail", contactDetail, cancellationToken).ConfigureAwait(false);
        await FollowSubmitRequestAsync(tauClient, contactResp, cancellationToken).ConfigureAwait(false);

        // POST personal_detail → follow submit_request
        var personalDetail = BuildPersonalDetail(investor);
        var personalResp = await tauClient.PostAsync(
          $"rest/party/people/{personUrn}/personal_detail", personalDetail, cancellationToken).ConfigureAwait(false);
        await FollowSubmitRequestAsync(tauClient, personalResp, cancellationToken).ConfigureAwait(false);

        // POST physical_address → follow submit_request
        var countryRef = BuildCountryRef(investor.CountryId, countries);
        var address = new TauPhysicalAddress
        {
          AddressOwner = new TauReference { Id = personUrn },
          Line1 = investor.AddressLine1 ?? "",
          Line2 = investor.AddressLine2 ?? "",
          // Investor entity has no AddressLine3 or Suburb fields.
          City = investor.City ?? "",
          Code = investor.PostalCode ?? "",
          Country = countryRef
        };

        var addressResp = await tauClient.PostAsync(
          $"rest/party/people/{personUrn}/physical_address", address, cancellationToken).ConfigureAwait(false);
        await FollowSubmitRequestAsync(tauClient, addressResp, cancellationToken).ConfigureAwait(false);

        // AEOI and tax residences for investors with foreign tax details.
        var foreignTaxes = await investorsDb.InvestorForeignTaxes
          .Where(foreignTax => foreignTax.InvestorId == investor.InvestorId)
          .ToListAsync(cancellationToken)
          .ConfigureAwait(false);

        if (foreignTaxes.Count > 0)
        {
          var aeoi = new TauAeoiStatus
          {
            SelfCertificationReceivedDate = DateTime.UtcNow.ToString("yyyy-MM-dd")
          };

          var aeoiResp = await tauClient.PostAsync(
            $"rest/party/people/{personUrn}/aeoi_status", aeoi, cancellationToken).ConfigureAwait(false);
          await FollowSubmitRequestAsync(tauClient, aeoiResp, cancellationToken).ConfigureAwait(false);

          var taxResidences = foreignTaxes.Select(foreignTax => new TauTaxResidence
          {
            TaxNumber = foreignTax.TaxNumber ?? "",
            Country = BuildCountryRef(foreignTax.CountryId, countries)
          }).ToList();

          var taxConfig = new TauTaxResidenceConfiguration
          {
            TaxResidences = new TauTaxResidenceList { Elements = taxResidences }
          };

          // TODO: Investor has no InvestorOid — posting to person endpoint as fallback.
          await tauClient.PostAsync(
            $"rest/party/people/{personUrn}/tax_residences", taxConfig, cancellationToken).ConfigureAwait(false);
        }

        updatedCount++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Failed to sync person for investor {investor.InvestorId}: {ex.Message}").ConfigureAwait(false);
      }
    }

    await WriteLogAsync($"Persons sync (updates): {updatedCount} of {changedInvestors.Count} investor(s) updated.").ConfigureAwait(false);

    // --- Step 2: Create new investors (portfolios without TAU contracts) ---
    // TODO: Portfolio entity has no AutoCreateContract field. Using ContractCreatedDate IS NULL
    // and ContractNumber IS NULL as best-effort approximation.
    var newPortfolios = await investorsDb.Portfolios
      .Include(portfolio => portfolio.Investor)
      .Where(portfolio => portfolio.ContractCreatedDate == null && portfolio.ContractNumber == null
                   && portfolio.ClosedDate == null
                   && portfolio.Investor != null && portfolio.Investor.IDNumber != null)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    // Load portfolio types for product mapping.
    var portfolioTypeIds = newPortfolios.Select(portfolio => portfolio.PortfolioTypeId).Distinct().ToList();
    var portfolioTypes = await maintenanceDb.PortfolioTypes
      .Where(portfolioType => portfolioTypeIds.Contains(portfolioType.PortfolioTypeId))
      .ToDictionaryAsync(portfolioType => portfolioType.PortfolioTypeId, cancellationToken)
      .ConfigureAwait(false);

    int createdCount = 0;

    foreach (var portfolio in newPortfolios)
    {
      try
      {
        var investor = portfolio.Investor!;
        var countryRef = BuildCountryRef(investor.CountryId, countries);

        // Create person in TAU.
        var personCreate = new TauPersonCreate
        {
          PersonalDetail = BuildPersonalDetail(investor),
          ContactDetails = new TauContactDetail
          {
            Cell = investor.CellphoneNo ?? "",
            EmailAddress = investor.EmailAddress ?? "",
            HomePhone = investor.TelephoneNo ?? "",
            Fax = investor.FaxNo ?? "",
          },
          PhysicalAddress = new TauPhysicalAddress
          {
            Line1 = investor.AddressLine1 ?? "",
            Line2 = investor.AddressLine2 ?? "",
            City = investor.City ?? "",
            Code = investor.PostalCode ?? "",
            Country = countryRef
          }
        };

        var personResponse = await tauClient.PostAsync<TauLinkedResponse>(
          "rest/party/people", personCreate, cancellationToken).ConfigureAwait(false);

        // Extract person OID from all_ids[0] (urn:tau:persistent:{OID}:0).
        // TODO: Investor entity has no InvestorOid field to store this.
        var personOid = personResponse?.AllIds?.FirstOrDefault();

        if (string.IsNullOrEmpty(personOid))
        {
          await WriteLogAsync($"No person OID returned for investor {investor.InvestorId}.").ConfigureAwait(false);
          continue;
        }

        // Submit person if auto-approve is enabled.
        if (settings.AutoApprovePerson)
        {
          await FollowSubmitRequestAsync(tauClient, personResponse, cancellationToken).ConfigureAwait(false);
        }

        // Create investor role with tax residence.
        var foreignTaxes = await investorsDb.InvestorForeignTaxes
          .Where(foreignTax => foreignTax.InvestorId == investor.InvestorId)
          .ToListAsync(cancellationToken)
          .ConfigureAwait(false);

        var taxResidences = foreignTaxes.Count > 0
          ? foreignTaxes.Select(foreignTax => new TauTaxResidence
            {
              TaxNumber = foreignTax.TaxNumber ?? "",
              Country = BuildCountryRef(foreignTax.CountryId, countries)
            }).ToList()
          : [new TauTaxResidence
            {
              TaxNumber = investor.ForeignTaxNo ?? "",
              Country = countryRef ?? new TauReference { Id = "urn:tau:natural:country:South Africa" }
            }];

        var investorRole = new TauInvestorRole
        {
          Party = new TauReference { Id = personOid },
          TaxResidenceConfiguration = new TauTaxResidenceConfiguration
          {
            TaxResidences = new TauTaxResidenceList { Elements = taxResidences }
          }
        };

        var investorRoleResp = await tauClient.PostAsync<TauLinkedResponse>(
          "rest/role/investors", investorRole, cancellationToken).ConfigureAwait(false);

        var investorOid = investorRoleResp?.AllIds?.FirstOrDefault();

        // Create contract — map product from PortfolioType.
        portfolioTypes.TryGetValue(portfolio.PortfolioTypeId, out var portfolioType);
        var productName = portfolioType?.TaxFree == true
          ? settings.TaxFreeSavingsPlanName
          : settings.NormalInvestmentPlanName;
        // TODO: RA portfolio type mapping can be added later.

        var contractCreate = new TauContractCreate
        {
          CommencementDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
          Agency = new TauReference { Id = $"urn:tau:natural:agency:{settings.AgencyName}" },
          Ifa = new TauReference { Id = $"urn:tau:natural:ifa:{settings.IFAName}" },
          Investor = investorOid != null ? new TauReference { Id = investorOid } : null,
          FeeSplit = new TauReference { Id = $"urn:tau:natural:fee_split:{settings.FeeSplitName}" },
          FeeStructureName = new TauReference { Id = $"urn:tau:natural:fee_structure:{settings.FeeStructureName}" },
          Product = new TauReference { Id = $"urn:tau:natural:product:{productName}" },
          Brand = new TauReference { Id = $"urn:tau:natural:brand:{settings.BrandName}" }
        };

        var contractResponse = await tauClient.PostAsync<TauLinkedResponse>(
          "rest/contracts", contractCreate, cancellationToken).ConfigureAwait(false);

        // Submit contract if auto-approve is enabled.
        if (settings.AutoApproveContract)
        {
          await FollowSubmitRequestAsync(tauClient, contractResponse, cancellationToken).ConfigureAwait(false);
        }

        // Extract contract OID and natural ID (contract number).
        var contractOid = contractResponse?.AllIds?.FirstOrDefault();
        var contractNaturalId = contractResponse?.AllIds?.ElementAtOrDefault(1);
        var contractNumber = contractNaturalId?.Split(':').LastOrDefault();

        // Create fund raising strategy.
        if (contractOid != null)
        {
          var fundRaisingStrategy = new TauFundRaisingStrategy
          {
            Contract = new TauReference { Id = contractOid }
          };

          await tauClient.PostAsync(
            "rest/fund_raising_strategies", fundRaisingStrategy, cancellationToken).ConfigureAwait(false);
        }

        // Update local portfolio.
        portfolio.ContractCreatedDate = DateTime.UtcNow;
        portfolio.TauContractOid = contractOid;
        portfolio.ContractNumber = contractNumber;

        createdCount++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Failed to create TAU contract for portfolio {portfolio.PortfolioId}: {ex.Message}").ConfigureAwait(false);
      }
    }

    if (createdCount > 0)
    {
      await investorsDb.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    await WriteLogAsync($"Persons sync (new): {createdCount} of {newPortfolios.Count} investor(s) created.").ConfigureAwait(false);
  }

  private async Task SyncContractsAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
  {
    var tauClient = serviceProvider.GetRequiredService<ITauApiClient>();
    var investorsDb = serviceProvider.GetRequiredService<InvestorsDbContext>();

    var portfolios = await investorsDb.Portfolios
      .Where(portfolio => portfolio.ContractNumber != null && portfolio.ClosedDate == null)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    if (portfolios.Count == 0)
    {
      await WriteLogAsync("Contracts sync: no active portfolios with contract numbers.").ConfigureAwait(false);
      return;
    }

    int synced = 0;
    int oidBackfilled = 0;

    foreach (var portfolio in portfolios)
    {
      try
      {
        var contractUrn = $"urn:tau:natural:contract:{portfolio.ContractNumber}";

        if (portfolio.TauContractOid == null)
        {
          var contractResponse = await tauClient.GetAsync<TauLinkedResponse>(
            $"rest/contracts/{contractUrn}", cancellationToken).ConfigureAwait(false);

          var persistentOid = contractResponse?.AllIds?.FirstOrDefault();
          if (persistentOid != null)
          {
            portfolio.TauContractOid = persistentOid;
            oidBackfilled++;
            await WriteLogAsync($"Contract {portfolio.ContractNumber}: backfilled TauContractOid = {persistentOid}.").ConfigureAwait(false);
          }
          else
          {
            await WriteLogAsync($"Contract {portfolio.ContractNumber}: TAU returned no persistent OID — skipping.").ConfigureAwait(false);
          }
        }

        var feeConfig = await tauClient.GetAsync<TauFeeConfigurationResponse>(
          $"rest/contracts/{contractUrn}/fee_configuration", cancellationToken).ConfigureAwait(false);

        var currentRate = feeConfig?.IfaFixedFeeRules?.Elements?.FirstOrDefault()?.FixedRate?.Number;

        // TODO: Portfolio entity has no FinancialAdviseFeePercentage field to compare against.
        // When this field is added, compare localFee vs currentRate and POST a TauFeeChangeRequest
        // via POST /rest/fees → follow submit_request if different.
        if (currentRate != null)
        {
          await WriteLogAsync(
            $"Contract {portfolio.ContractNumber}: TAU IFA fixed fee rate = {currentRate} " +
            "(comparison skipped — local fee field not yet available).").ConfigureAwait(false);
        }

        synced++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Failed to sync contract for portfolio {portfolio.PortfolioId}: {ex.Message}").ConfigureAwait(false);
      }
    }

    if (oidBackfilled > 0)
    {
      await investorsDb.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    await WriteLogAsync($"Contracts sync: {synced} of {portfolios.Count} contract(s) checked, {oidBackfilled} TauContractOid(s) backfilled.").ConfigureAwait(false);
  }

  private async Task SyncModelPortfoliosAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
  {
    var tauClient = serviceProvider.GetRequiredService<ITauApiClient>();
    var dbContext = serviceProvider.GetRequiredService<MaintenanceDbContext>();
    var today = DateTime.UtcNow.Date;

    // Get all model portfolio instrument records grouped by parent instrument (the model portfolio).
    var allRecords = await dbContext.ModelPortfolioInstruments
      .Include(modelPortfolioInstrument => modelPortfolioInstrument.Instrument)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    var portfolioGroups = allRecords
      .Where(modelPortfolioInstrument => modelPortfolioInstrument.InstrumentId != null && modelPortfolioInstrument.Instrument != null)
      .GroupBy(modelPortfolioInstrument => new { modelPortfolioInstrument.InstrumentId, ModelPortfolioCode = modelPortfolioInstrument.Instrument!.InstrumentCode })
      .ToList();

    if (portfolioGroups.Count == 0)
    {
      await WriteLogAsync("Model portfolios sync: no model portfolio groups found.").ConfigureAwait(false);
      return;
    }

    int added = 0, removed = 0;

    foreach (var group in portfolioGroups)
    {
      var modelPortfolioName = group.Key.ModelPortfolioCode;

      try
      {
        var url = $"rest/model_portfolios/urn:tau:natural:model_portfolio:{modelPortfolioName}" +
          $"/investment_choice/?effective_date={today:yyyy-MM-dd}";
        var response = await tauClient.GetAsync<TauInvestmentChoiceResponse>(url, cancellationToken)
          .ConfigureAwait(false);

        // Parse instrument codes from TAU response: extract code from "Name (CODE)" text format.
        var tauCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (response?.InvestmentChoices?.Elements != null)
        {
          foreach (var choice in response.InvestmentChoices.Elements)
          {
            if (choice.InstrumentSelections?.Elements == null)
            {
              continue;
            }

            foreach (var sel in choice.InstrumentSelections.Elements)
            {
              var text = sel.Instrument?.Text;
              if (string.IsNullOrEmpty(text))
              {
                continue;
              }

              var match = Regex.Match(text, @"\(([^)]+)\)\s*$");
              if (match.Success)
              {
                tauCodes.Add(match.Groups[1].Value);
              }
            }
          }
        }

        var localCodes = group
          .Select(record => record.InstrumentCode)
          .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Add instruments present in TAU but not locally.
        foreach (var code in tauCodes.Where(tauCode => !localCodes.Contains(tauCode)))
        {
          dbContext.ModelPortfolioInstruments.Add(new ModelPortfolioInstrument
          {
            InstrumentCode = code,
            InstrumentId = group.Key.InstrumentId,
          });
          added++;
        }

        // Remove instruments present locally but not in TAU.
        foreach (var record in group.Where(modelPortfolioInstrument => !tauCodes.Contains(modelPortfolioInstrument.InstrumentCode)))
        {
          dbContext.ModelPortfolioInstruments.Remove(record);
          removed++;
        }
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Failed to sync model portfolio '{modelPortfolioName}': {ex.Message}").ConfigureAwait(false);
      }
    }

    if (added > 0 || removed > 0)
    {
      await dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    await WriteLogAsync($"Model portfolios sync complete: {added} added, {removed} removed.").ConfigureAwait(false);
  }

  private Task FollowSubmitRequestAsync(
    ITauApiClient tauClient,
    string responseJson,
    CancellationToken cancellationToken)
  {
    var response = JsonSerializer.Deserialize<TauLinkedResponse>(responseJson);
    return FollowSubmitRequestAsync(tauClient, response, cancellationToken);
  }

  private async Task FollowSubmitRequestAsync(
    ITauApiClient tauClient,
    TauLinkedResponse? response,
    CancellationToken cancellationToken)
  {
    var submitLink = response?.Links?.FirstOrDefault(link => link.Rel == "submit_request");
    if (submitLink?.Href != null)
    {
      await tauClient.FollowLinkAsync(submitLink.Href, cancellationToken).ConfigureAwait(false);
    }
  }

  private static TauPersonalDetail BuildPersonalDetail(Investor investor)
  {
    return new TauPersonalDetail
    {
      FirstNames = investor.FirstNames,
      Surname = investor.Surname,
      IdNumber = investor.IDNumber ?? "",
      Initials = !string.IsNullOrEmpty(investor.FirstNames) ? investor.FirstNames[..1] : "",
      DateOfBirth = investor.DateOfBirth?.ToString("yyyy-MM-dd") ?? "",
      Gender = !string.IsNullOrEmpty(investor.Gender)
        ? new TauReference { Id = $"urn:tau:natural:gender:{investor.Gender}" }
        : null,
      PassportNumber = investor.PassportNo
      // TODO: No Title or IDTypeId on Investor entity.
    };
  }

  private static TauReference? BuildCountryRef(int? countryId, Dictionary<int, Country> countries)
  {
    if (countryId == null || !countries.TryGetValue(countryId.Value, out var country))
    {
      return null;
    }

    // TODO: Country entity has no TAU OID field — using country name as fallback in URN.
    return new TauReference { Id = $"urn:tau:natural:country:{country.CountryName}" };
  }

  /// <summary>TAU paged list response for instruments. Maps GET /rest/instruments/?limit={n}.</summary>
  private sealed class TauInstrumentListResponse
  {
    /// <summary>Gets or sets the list of instrument items.</summary>
    [JsonPropertyName("elements")]
    public List<TauInstrumentItem>? Elements { get; set; }
  }

  /// <summary>A single TAU instrument item.</summary>
  private sealed class TauInstrumentItem
  {
    /// <summary>Gets or sets all URN identifiers for this instrument. Index 1 is the natural URN (e.g. urn:tau:natural:instrument:ETFSWIX).</summary>
    [JsonPropertyName("all_ids")]
    public List<string>? AllIds { get; set; }
  }

  /// <summary>TAU paged list response for instrument prices. Maps GET /rest/instruments/{urn}/prices.</summary>
  private sealed class TauPriceListResponse
  {
    /// <summary>Gets or sets the list of price entries (ordered chronologically).</summary>
    [JsonPropertyName("elements")]
    public List<TauPriceItem>? Elements { get; set; }
  }

  /// <summary>A single TAU instrument price entry.</summary>
  private sealed class TauPriceItem
  {
    /// <summary>Gets or sets the buy price.</summary>
    [JsonPropertyName("buy_price")]
    public TauPriceNumber? BuyPrice { get; set; }

    /// <summary>Gets or sets the sell price.</summary>
    [JsonPropertyName("sell_price")]
    public TauPriceNumber? SellPrice { get; set; }
  }

  /// <summary>A TAU numeric amount returned as a string.</summary>
  private sealed class TauPriceNumber
  {
    /// <summary>Gets or sets the numeric value as a string (e.g. "123.45").</summary>
    [JsonPropertyName("number")]
    public string? Number { get; set; }
  }
}
