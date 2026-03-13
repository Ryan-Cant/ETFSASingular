namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.DataAnnotations;
using EtfSA.Maintenance.App;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Controller for maintenance query operations.
/// </summary>
[Route("api/maintenance")]
[ApiController]
public class MaintenanceQueryController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  // ── Banks ──────────────────────────────────────────────────────────

  /// <summary>
  /// Gets a bank by ID.
  /// </summary>
  /// <param name="bankId">The bank ID.</param>
  /// <returns>The bank.</returns>
  [HttpGet("bank/{bankId}")]
  [RequireRole(MaintenanceRoles.Banks.View)]
  public Task<Bank?> GetBank([FromRoute] int bankId)
  {
    return this.maintenanceQueryService.GetBankAsync(bankId);
  }

  /// <summary>
  /// Gets all bank lookups.
  /// </summary>
  /// <returns>A list of bank lookups.</returns>
  [HttpPost("bank/lookup")]
  [RequireRole(MaintenanceRoles.Banks.View)]
  public Task<IReadOnlyList<BankLookup>> GetBankLookups()
  {
    return this.maintenanceQueryService.GetBankLookupsAsync();
  }

  /// <summary>
  /// Gets bank lookups with paging.
  /// </summary>
  /// <param name="pageRequest">The page request.</param>
  /// <returns>A paged result of bank lookups.</returns>
  [HttpPost("bank/lookup/paged")]
  [RequireRole(MaintenanceRoles.Banks.View)]
  public Task<PageResult<BankLookup>> GetBankLookupsPaged(
    [FromBody] PageRequest<BankCriteria> pageRequest)
  {
    return this.maintenanceQueryService.GetBankLookupsPagedAsync(pageRequest);
  }

  // ── Bank Account Types ─────────────────────────────────────────────

  /// <summary>
  /// Gets all bank account type lookups.
  /// </summary>
  /// <returns>A list of bank account type lookups.</returns>
  [HttpPost("bank-account-type/lookup")]
  [RequireRole(MaintenanceRoles.BankAccountTypes.View)]
  public Task<IReadOnlyList<BankAccountTypeLookup>> GetBankAccountTypeLookups()
  {
    return this.maintenanceQueryService.GetBankAccountTypeLookupsAsync();
  }

  // ── Bank Branches ──────────────────────────────────────────────────

  /// <summary>
  /// Gets bank branch lookups, optionally filtered by bank.
  /// </summary>
  /// <param name="bankId">Optional bank ID filter.</param>
  /// <returns>A list of bank branch lookups.</returns>
  [HttpPost("bank-branch/lookup")]
  [RequireRole(MaintenanceRoles.BankBranches.View)]
  public Task<IReadOnlyList<BankBranchLookup>> GetBankBranchLookups([FromQuery] int? bankId = null)
  {
    return this.maintenanceQueryService.GetBankBranchLookupsAsync(bankId);
  }

  // ── Instruments ────────────────────────────────────────────────────

  /// <summary>
  /// Gets an instrument by ID.
  /// </summary>
  /// <param name="instrumentId">The instrument ID.</param>
  /// <returns>The instrument.</returns>
  [HttpGet("instrument/{instrumentId}")]
  [RequireRole(MaintenanceRoles.Instruments.View)]
  public Task<Instrument?> GetInstrument([FromRoute] int instrumentId)
  {
    return this.maintenanceQueryService.GetInstrumentAsync(instrumentId);
  }

  /// <summary>
  /// Gets all instrument lookups.
  /// </summary>
  /// <returns>A list of instrument lookups.</returns>
  [HttpPost("instrument/lookup")]
  [RequireRole(MaintenanceRoles.Instruments.View)]
  public Task<IReadOnlyList<InstrumentLookup>> GetInstrumentLookups()
  {
    return this.maintenanceQueryService.GetInstrumentLookupsAsync();
  }

  /// <summary>
  /// Gets instrument lookups with paging.
  /// </summary>
  /// <param name="pageRequest">The page request.</param>
  /// <returns>A paged result of instrument lookups.</returns>
  [HttpPost("instrument/lookup/paged")]
  [RequireRole(MaintenanceRoles.Instruments.View)]
  public Task<PageResult<InstrumentLookup>> GetInstrumentLookupsPaged(
    [FromBody] PageRequest<InstrumentCriteria> pageRequest)
  {
    return this.maintenanceQueryService.GetInstrumentLookupsPagedAsync(pageRequest);
  }

  // ── Asset Classes ──────────────────────────────────────────────────

  /// <summary>
  /// Gets an asset class by ID.
  /// </summary>
  /// <param name="assetClassId">The asset class ID.</param>
  /// <returns>The asset class.</returns>
  [HttpGet("asset-class/{assetClassId}")]
  [RequireRole(MaintenanceRoles.AssetClasses.View)]
  public Task<AssetClass?> GetAssetClass([FromRoute] int assetClassId)
  {
    return this.maintenanceQueryService.GetAssetClassAsync(assetClassId);
  }

  /// <summary>
  /// Gets all asset class lookups.
  /// </summary>
  /// <returns>A list of asset class lookups.</returns>
  [HttpPost("asset-class/lookup")]
  [RequireRole(MaintenanceRoles.AssetClasses.View)]
  public Task<IReadOnlyList<AssetClassLookup>> GetAssetClassLookups()
  {
    return this.maintenanceQueryService.GetAssetClassLookupsAsync();
  }

  // ── Instrument Types ───────────────────────────────────────────────

  /// <summary>
  /// Gets all instrument type lookups.
  /// </summary>
  /// <returns>A list of instrument type lookups.</returns>
  [HttpPost("instrument-type/lookup")]
  [RequireRole(MaintenanceRoles.InstrumentTypes.View)]
  public Task<IReadOnlyList<InstrumentTypeLookup>> GetInstrumentTypeLookups()
  {
    return this.maintenanceQueryService.GetInstrumentTypeLookupsAsync();
  }

  // ── Instrument Providers ───────────────────────────────────────────

  /// <summary>
  /// Gets instrument provider lookups, optionally filtered to active only.
  /// </summary>
  /// <param name="activeOnly">Whether to return only active providers. Defaults to true.</param>
  /// <returns>A list of instrument provider lookups.</returns>
  [HttpPost("instrument-provider/lookup")]
  [RequireRole(MaintenanceRoles.InstrumentProviders.View)]
  public Task<IReadOnlyList<InstrumentProviderLookup>> GetInstrumentProviderLookups([FromQuery] bool activeOnly = true)
  {
    return this.maintenanceQueryService.GetInstrumentProviderLookupsAsync(activeOnly);
  }

  // ── Instrument Risk Ratings ────────────────────────────────────────

  /// <summary>
  /// Gets all instrument risk rating lookups.
  /// </summary>
  /// <returns>A list of instrument risk rating lookups.</returns>
  [HttpPost("instrument-risk-rating/lookup")]
  [RequireRole(MaintenanceRoles.InstrumentRiskRatings.View)]
  public Task<IReadOnlyList<InstrumentRiskRatingLookup>> GetInstrumentRiskRatingLookups()
  {
    return this.maintenanceQueryService.GetInstrumentRiskRatingLookupsAsync();
  }

  // ── Instrument Portfolio Types ─────────────────────────────────────

  /// <summary>
  /// Gets instrument portfolio type lookups, optionally filtered by instrument.
  /// </summary>
  /// <param name="instrumentId">Optional instrument ID filter.</param>
  /// <returns>A list of instrument portfolio type lookups.</returns>
  [HttpPost("instrument-portfolio-type/lookup")]
  [RequireRole(MaintenanceRoles.InstrumentPortfolioTypes.View)]
  public Task<IReadOnlyList<InstrumentPortfolioTypeLookup>> GetInstrumentPortfolioTypeLookups([FromQuery] int? instrumentId = null)
  {
    return this.maintenanceQueryService.GetInstrumentPortfolioTypeLookupsAsync(instrumentId);
  }

  // ── Model Portfolio Instruments ────────────────────────────────────

  /// <summary>
  /// Gets all model portfolio instrument lookups.
  /// </summary>
  /// <returns>A list of model portfolio instrument lookups.</returns>
  [HttpPost("model-portfolio-instrument/lookup")]
  [RequireRole(MaintenanceRoles.ModelPortfolioInstruments.View)]
  public Task<IReadOnlyList<ModelPortfolioInstrumentLookup>> GetModelPortfolioInstrumentLookups()
  {
    return this.maintenanceQueryService.GetModelPortfolioInstrumentLookupsAsync();
  }

  // ── Market Prices ──────────────────────────────────────────────────

  /// <summary>
  /// Gets market price lookups, optionally filtered by instrument.
  /// </summary>
  /// <param name="instrumentId">Optional instrument ID filter.</param>
  /// <returns>A list of market price lookups.</returns>
  [HttpPost("market-price/lookup")]
  [RequireRole(MaintenanceRoles.MarketPrices.View)]
  public Task<IReadOnlyList<MarketPriceLookup>> GetMarketPriceLookups([FromQuery] int? instrumentId = null)
  {
    return this.maintenanceQueryService.GetMarketPriceLookupsAsync(instrumentId);
  }

  // ── Investor Types ─────────────────────────────────────────────────

  /// <summary>
  /// Gets all investor type lookups.
  /// </summary>
  /// <returns>A list of investor type lookups.</returns>
  [HttpPost("investor-type/lookup")]
  [RequireRole(MaintenanceRoles.InvestorTypes.View)]
  public Task<IReadOnlyList<InvestorTypeLookup>> GetInvestorTypeLookups()
  {
    return this.maintenanceQueryService.GetInvestorTypeLookupsAsync();
  }

  // ── Investor Statuses ──────────────────────────────────────────────

  /// <summary>
  /// Gets all investor status lookups.
  /// </summary>
  /// <returns>A list of investor status lookups.</returns>
  [HttpPost("investor-status/lookup")]
  [RequireRole(MaintenanceRoles.InvestorStatuses.View)]
  public Task<IReadOnlyList<InvestorStatusLookup>> GetInvestorStatusLookups()
  {
    return this.maintenanceQueryService.GetInvestorStatusLookupsAsync();
  }

  // ── Investor Sources ───────────────────────────────────────────────

  /// <summary>
  /// Gets all investor source lookups.
  /// </summary>
  /// <returns>A list of investor source lookups.</returns>
  [HttpPost("investor-source/lookup")]
  [RequireRole(MaintenanceRoles.InvestorSources.View)]
  public Task<IReadOnlyList<InvestorSourceLookup>> GetInvestorSourceLookups()
  {
    return this.maintenanceQueryService.GetInvestorSourceLookupsAsync();
  }

  // ── Investor FICA Statuses ─────────────────────────────────────────

  /// <summary>
  /// Gets all investor FICA status lookups.
  /// </summary>
  /// <returns>A list of investor FICA status lookups.</returns>
  [HttpPost("investor-fica-status/lookup")]
  [RequireRole(MaintenanceRoles.InvestorFicaStatuses.View)]
  public Task<IReadOnlyList<InvestorFicaStatusLookup>> GetInvestorFicaStatusLookups()
  {
    return this.maintenanceQueryService.GetInvestorFicaStatusLookupsAsync();
  }

  // ── Investor History Statuses ──────────────────────────────────────

  /// <summary>
  /// Gets all investor history status lookups.
  /// </summary>
  /// <returns>A list of investor history status lookups.</returns>
  [HttpPost("investor-history-status/lookup")]
  [RequireRole(MaintenanceRoles.InvestorHistoryStatuses.View)]
  public Task<IReadOnlyList<InvestorHistoryStatusLookup>> GetInvestorHistoryStatusLookups()
  {
    return this.maintenanceQueryService.GetInvestorHistoryStatusLookupsAsync();
  }

  // ── Investable Types ───────────────────────────────────────────────

  /// <summary>
  /// Gets all investable type lookups.
  /// </summary>
  /// <returns>A list of investable type lookups.</returns>
  [HttpPost("investable-type/lookup")]
  [RequireRole(MaintenanceRoles.InvestableTypes.View)]
  public Task<IReadOnlyList<InvestableTypeLookup>> GetInvestableTypeLookups()
  {
    return this.maintenanceQueryService.GetInvestableTypeLookupsAsync();
  }

  // ── Portfolio Types ────────────────────────────────────────────────

  /// <summary>
  /// Gets all portfolio type lookups.
  /// </summary>
  /// <returns>A list of portfolio type lookups.</returns>
  [HttpPost("portfolio-type/lookup")]
  [RequireRole(MaintenanceRoles.PortfolioTypes.View)]
  public Task<IReadOnlyList<PortfolioTypeLookup>> GetPortfolioTypeLookups()
  {
    return this.maintenanceQueryService.GetPortfolioTypeLookupsAsync();
  }

  // ── Trade Types ────────────────────────────────────────────────────

  /// <summary>
  /// Gets all trade type lookups.
  /// </summary>
  /// <returns>A list of trade type lookups.</returns>
  [HttpPost("trade-type/lookup")]
  [RequireRole(MaintenanceRoles.TradeTypes.View)]
  public Task<IReadOnlyList<TradeTypeLookup>> GetTradeTypeLookups()
  {
    return this.maintenanceQueryService.GetTradeTypeLookupsAsync();
  }

  // ── Payment Methods ────────────────────────────────────────────────

  /// <summary>
  /// Gets all payment method lookups.
  /// </summary>
  /// <returns>A list of payment method lookups.</returns>
  [HttpPost("payment-method/lookup")]
  [RequireRole(MaintenanceRoles.PaymentMethods.View)]
  public Task<IReadOnlyList<PaymentMethodLookup>> GetPaymentMethodLookups()
  {
    return this.maintenanceQueryService.GetPaymentMethodLookupsAsync();
  }

  // ── Source of Funds ────────────────────────────────────────────────

  /// <summary>
  /// Gets all source of funds lookups.
  /// </summary>
  /// <returns>A list of source of funds lookups.</returns>
  [HttpPost("source-of-funds/lookup")]
  [RequireRole(MaintenanceRoles.SourceOfFunds.View)]
  public Task<IReadOnlyList<SourceOfFundsLookup>> GetSourceOfFundsLookups()
  {
    return this.maintenanceQueryService.GetSourceOfFundsLookupsAsync();
  }

  // ── Income Treatments ──────────────────────────────────────────────

  /// <summary>
  /// Gets all income treatment lookups.
  /// </summary>
  /// <returns>A list of income treatment lookups.</returns>
  [HttpPost("income-treatment/lookup")]
  [RequireRole(MaintenanceRoles.IncomeTreatments.View)]
  public Task<IReadOnlyList<IncomeTreatmentLookup>> GetIncomeTreatmentLookups()
  {
    return this.maintenanceQueryService.GetIncomeTreatmentLookupsAsync();
  }

  // ── Countries ──────────────────────────────────────────────────────

  /// <summary>
  /// Gets all country lookups.
  /// </summary>
  /// <returns>A list of country lookups.</returns>
  [HttpPost("country/lookup")]
  [RequireRole(MaintenanceRoles.Countries.View)]
  public Task<IReadOnlyList<CountryLookup>> GetCountryLookups()
  {
    return this.maintenanceQueryService.GetCountryLookupsAsync();
  }

  // ── Provinces ──────────────────────────────────────────────────────

  /// <summary>
  /// Gets province lookups, optionally filtered by country.
  /// </summary>
  /// <param name="countryId">Optional country ID filter.</param>
  /// <returns>A list of province lookups.</returns>
  [HttpPost("province/lookup")]
  [RequireRole(MaintenanceRoles.Provinces.View)]
  public Task<IReadOnlyList<ProvinceLookup>> GetProvinceLookups([FromQuery] int? countryId = null)
  {
    return this.maintenanceQueryService.GetProvinceLookupsAsync(countryId);
  }

  // ── Regions ────────────────────────────────────────────────────────

  /// <summary>
  /// Gets all region lookups.
  /// </summary>
  /// <returns>A list of region lookups.</returns>
  [HttpPost("region/lookup")]
  [RequireRole(MaintenanceRoles.Regions.View)]
  public Task<IReadOnlyList<RegionLookup>> GetRegionLookups()
  {
    return this.maintenanceQueryService.GetRegionLookupsAsync();
  }

  // ── Languages ──────────────────────────────────────────────────────

  /// <summary>
  /// Gets all language lookups.
  /// </summary>
  /// <returns>A list of language lookups.</returns>
  [HttpPost("language/lookup")]
  [RequireRole(MaintenanceRoles.Languages.View)]
  public Task<IReadOnlyList<LanguageLookup>> GetLanguageLookups()
  {
    return this.maintenanceQueryService.GetLanguageLookupsAsync();
  }

  // ── Strategies ─────────────────────────────────────────────────────

  /// <summary>
  /// Gets all strategy lookups.
  /// </summary>
  /// <returns>A list of strategy lookups.</returns>
  [HttpPost("strategy/lookup")]
  [RequireRole(MaintenanceRoles.Strategies.View)]
  public Task<IReadOnlyList<StrategyLookup>> GetStrategyLookups()
  {
    return this.maintenanceQueryService.GetStrategyLookupsAsync();
  }

  // ── Communication Types ────────────────────────────────────────────

  /// <summary>
  /// Gets all communication type lookups.
  /// </summary>
  /// <returns>A list of communication type lookups.</returns>
  [HttpPost("communication-type/lookup")]
  [RequireRole(MaintenanceRoles.CommunicationTypes.View)]
  public Task<IReadOnlyList<CommunicationTypeLookup>> GetCommunicationTypeLookups()
  {
    return this.maintenanceQueryService.GetCommunicationTypeLookupsAsync();
  }

  // ── Communication Preference Types ─────────────────────────────────

  /// <summary>
  /// Gets all communication preference type lookups.
  /// </summary>
  /// <returns>A list of communication preference type lookups.</returns>
  [HttpPost("communication-preference-type/lookup")]
  [RequireRole(MaintenanceRoles.CommunicationPreferenceTypes.View)]
  public Task<IReadOnlyList<CommunicationPreferenceTypeLookup>> GetCommunicationPreferenceTypeLookups()
  {
    return this.maintenanceQueryService.GetCommunicationPreferenceTypeLookupsAsync();
  }

  // ── Allowed Communication Preference Types ─────────────────────────

  /// <summary>
  /// Gets all allowed communication preference type lookups.
  /// </summary>
  /// <returns>A list of allowed communication preference type lookups.</returns>
  [HttpPost("allowed-communication-preference-type/lookup")]
  [RequireRole(MaintenanceRoles.AllowedCommunicationPreferenceTypes.View)]
  public Task<IReadOnlyList<AllowedCommunicationPreferenceTypeLookup>> GetAllowedCommunicationPreferenceTypeLookups()
  {
    return this.maintenanceQueryService.GetAllowedCommunicationPreferenceTypeLookupsAsync();
  }

  // ── Document Types ─────────────────────────────────────────────────

  /// <summary>
  /// Gets all document type lookups.
  /// </summary>
  /// <returns>A list of document type lookups.</returns>
  [HttpPost("document-type/lookup")]
  [RequireRole(MaintenanceRoles.DocumentTypes.View)]
  public Task<IReadOnlyList<DocumentTypeLookup>> GetDocumentTypeLookups()
  {
    return this.maintenanceQueryService.GetDocumentTypeLookupsAsync();
  }

  // ── Document Rejection Reasons ─────────────────────────────────────

  /// <summary>
  /// Gets all document rejection reason lookups.
  /// </summary>
  /// <returns>A list of document rejection reason lookups.</returns>
  [HttpPost("document-rejection-reason/lookup")]
  [RequireRole(MaintenanceRoles.DocumentRejectionReasons.View)]
  public Task<IReadOnlyList<DocumentRejectionReasonLookup>> GetDocumentRejectionReasonLookups()
  {
    return this.maintenanceQueryService.GetDocumentRejectionReasonLookupsAsync();
  }

  // ── Maintenance Doc Types ──────────────────────────────────────────

  /// <summary>
  /// Gets all maintenance doc type lookups.
  /// </summary>
  /// <returns>A list of maintenance doc type lookups.</returns>
  [HttpPost("maintenance-doc-type/lookup")]
  [RequireRole(MaintenanceRoles.MaintenanceDocTypes.View)]
  public Task<IReadOnlyList<MaintenanceDocTypeLookup>> GetMaintenanceDocTypeLookups()
  {
    return this.maintenanceQueryService.GetMaintenanceDocTypeLookupsAsync();
  }

  // ── Maintenance Documents ──────────────────────────────────────────

  /// <summary>
  /// Gets maintenance document lookups, optionally filtered by doc type.
  /// </summary>
  /// <param name="maintenanceDocTypeId">Optional maintenance doc type ID filter.</param>
  /// <returns>A list of maintenance document lookups.</returns>
  [HttpPost("maintenance-document/lookup")]
  [RequireRole(MaintenanceRoles.MaintenanceDocuments.View)]
  public Task<IReadOnlyList<MaintenanceDocumentLookup>> GetMaintenanceDocumentLookups([FromQuery] int? maintenanceDocTypeId = null)
  {
    return this.maintenanceQueryService.GetMaintenanceDocumentLookupsAsync(maintenanceDocTypeId);
  }

  // ── FAQs ───────────────────────────────────────────────────────────

  /// <summary>
  /// Gets FAQ lookups, optionally filtered to active only.
  /// </summary>
  /// <param name="activeOnly">Whether to return only active FAQs. Defaults to true.</param>
  /// <returns>A list of FAQ lookups.</returns>
  [HttpPost("faq/lookup")]
  [RequireRole(MaintenanceRoles.FAQs.View)]
  public Task<IReadOnlyList<FaqLookup>> GetFaqLookups([FromQuery] bool activeOnly = true)
  {
    return this.maintenanceQueryService.GetFaqLookupsAsync(activeOnly);
  }

  // ── Call Types ─────────────────────────────────────────────────────

  /// <summary>
  /// Gets all call type lookups.
  /// </summary>
  /// <returns>A list of call type lookups.</returns>
  [HttpPost("call-type/lookup")]
  [RequireRole(MaintenanceRoles.CallTypes.View)]
  public Task<IReadOnlyList<CallTypeLookup>> GetCallTypeLookups()
  {
    return this.maintenanceQueryService.GetCallTypeLookupsAsync();
  }

  // ── Debit Order Frequencies ────────────────────────────────────────

  /// <summary>
  /// Gets all debit order frequency lookups.
  /// </summary>
  /// <returns>A list of debit order frequency lookups.</returns>
  [HttpPost("debit-order-frequency/lookup")]
  [RequireRole(MaintenanceRoles.DebitOrderFrequencies.View)]
  public Task<IReadOnlyList<DebitOrderFrequencyLookup>> GetDebitOrderFrequencyLookups()
  {
    return this.maintenanceQueryService.GetDebitOrderFrequencyLookupsAsync();
  }
}
