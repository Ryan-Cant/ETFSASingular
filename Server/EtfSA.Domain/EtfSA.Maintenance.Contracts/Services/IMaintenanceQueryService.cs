namespace EtfSA.Maintenance.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Service interface for maintenance query operations.
/// </summary>
public interface IMaintenanceQueryService
{
  // ── Banks ──────────────────────────────────────────────────────────
  Task<Bank?> GetBankAsync(int bankId);
  Task<IReadOnlyList<BankLookup>> GetBankLookupsAsync();
  Task<PageResult<BankLookup>> GetBankLookupsPagedAsync(PageRequest<BankCriteria> pageRequest);

  // ── Bank Account Types ─────────────────────────────────────────────
  Task<IReadOnlyList<BankAccountTypeLookup>> GetBankAccountTypeLookupsAsync();

  // ── Bank Branches ──────────────────────────────────────────────────
  Task<IReadOnlyList<BankBranchLookup>> GetBankBranchLookupsAsync(int? bankId = null);

  // ── Instruments ────────────────────────────────────────────────────
  Task<Instrument?> GetInstrumentAsync(int instrumentId);
  Task<IReadOnlyList<InstrumentLookup>> GetInstrumentLookupsAsync();
  Task<PageResult<InstrumentLookup>> GetInstrumentLookupsPagedAsync(PageRequest<InstrumentCriteria> pageRequest);

  // ── Asset Classes ──────────────────────────────────────────────────
  Task<AssetClass?> GetAssetClassAsync(int assetClassId);
  Task<IReadOnlyList<AssetClassLookup>> GetAssetClassLookupsAsync();

  // ── Instrument Types ───────────────────────────────────────────────
  Task<IReadOnlyList<InstrumentTypeLookup>> GetInstrumentTypeLookupsAsync();

  // ── Instrument Providers ───────────────────────────────────────────
  Task<IReadOnlyList<InstrumentProviderLookup>> GetInstrumentProviderLookupsAsync(bool activeOnly = true);

  // ── Instrument Risk Ratings ────────────────────────────────────────
  Task<IReadOnlyList<InstrumentRiskRatingLookup>> GetInstrumentRiskRatingLookupsAsync();

  // ── Instrument Portfolio Types ─────────────────────────────────────
  Task<IReadOnlyList<InstrumentPortfolioTypeLookup>> GetInstrumentPortfolioTypeLookupsAsync(int? instrumentId = null);

  // ── Model Portfolio Instruments ────────────────────────────────────
  Task<IReadOnlyList<ModelPortfolioInstrumentLookup>> GetModelPortfolioInstrumentLookupsAsync();

  // ── Market Prices ──────────────────────────────────────────────────
  Task<IReadOnlyList<MarketPriceLookup>> GetMarketPriceLookupsAsync(int? instrumentId = null);

  // ── Investor Types ─────────────────────────────────────────────────
  Task<IReadOnlyList<InvestorTypeLookup>> GetInvestorTypeLookupsAsync();

  // ── Investor Statuses ──────────────────────────────────────────────
  Task<IReadOnlyList<InvestorStatusLookup>> GetInvestorStatusLookupsAsync();

  // ── Investor Sources ───────────────────────────────────────────────
  Task<IReadOnlyList<InvestorSourceLookup>> GetInvestorSourceLookupsAsync();

  // ── Investor FICA Statuses ─────────────────────────────────────────
  Task<IReadOnlyList<InvestorFicaStatusLookup>> GetInvestorFicaStatusLookupsAsync();

  // ── Investor History Statuses ──────────────────────────────────────
  Task<IReadOnlyList<InvestorHistoryStatusLookup>> GetInvestorHistoryStatusLookupsAsync();

  // ── Investable Types ───────────────────────────────────────────────
  Task<IReadOnlyList<InvestableTypeLookup>> GetInvestableTypeLookupsAsync();

  // ── Portfolio Types ────────────────────────────────────────────────
  Task<IReadOnlyList<PortfolioTypeLookup>> GetPortfolioTypeLookupsAsync();

  // ── Trade Types ────────────────────────────────────────────────────
  Task<IReadOnlyList<TradeTypeLookup>> GetTradeTypeLookupsAsync();

  // ── Payment Methods ────────────────────────────────────────────────
  Task<IReadOnlyList<PaymentMethodLookup>> GetPaymentMethodLookupsAsync();

  // ── Source of Funds ────────────────────────────────────────────────
  Task<IReadOnlyList<SourceOfFundsLookup>> GetSourceOfFundsLookupsAsync();

  // ── Income Treatments ──────────────────────────────────────────────
  Task<IReadOnlyList<IncomeTreatmentLookup>> GetIncomeTreatmentLookupsAsync();

  // ── Countries ──────────────────────────────────────────────────────
  Task<IReadOnlyList<CountryLookup>> GetCountryLookupsAsync();

  // ── Provinces ──────────────────────────────────────────────────────
  Task<IReadOnlyList<ProvinceLookup>> GetProvinceLookupsAsync(int? countryId = null);

  // ── Regions ────────────────────────────────────────────────────────
  Task<IReadOnlyList<RegionLookup>> GetRegionLookupsAsync();

  // ── Languages ──────────────────────────────────────────────────────
  Task<IReadOnlyList<LanguageLookup>> GetLanguageLookupsAsync();

  // ── Strategies ─────────────────────────────────────────────────────
  Task<IReadOnlyList<StrategyLookup>> GetStrategyLookupsAsync();

  // ── Communication Types ────────────────────────────────────────────
  Task<IReadOnlyList<CommunicationTypeLookup>> GetCommunicationTypeLookupsAsync();

  // ── Communication Preference Types ─────────────────────────────────
  Task<IReadOnlyList<CommunicationPreferenceTypeLookup>> GetCommunicationPreferenceTypeLookupsAsync();

  // ── Allowed Communication Preference Types ─────────────────────────
  Task<IReadOnlyList<AllowedCommunicationPreferenceTypeLookup>> GetAllowedCommunicationPreferenceTypeLookupsAsync();

  // ── Document Types ─────────────────────────────────────────────────
  Task<IReadOnlyList<DocumentTypeLookup>> GetDocumentTypeLookupsAsync();

  // ── Document Rejection Reasons ─────────────────────────────────────
  Task<IReadOnlyList<DocumentRejectionReasonLookup>> GetDocumentRejectionReasonLookupsAsync();

  // ── Maintenance Doc Types ──────────────────────────────────────────
  Task<IReadOnlyList<MaintenanceDocTypeLookup>> GetMaintenanceDocTypeLookupsAsync();

  // ── Maintenance Documents ──────────────────────────────────────────
  Task<IReadOnlyList<MaintenanceDocumentLookup>> GetMaintenanceDocumentLookupsAsync(int? maintenanceDocTypeId = null);

  // ── Trade Costs ────────────────────────────────────────────────────

  /// <summary>
  /// Returns the current trade cost parameters from system settings.
  /// </summary>
  Task<TradeCost> GetTradeCostsAsync();

  // ── FAQs ───────────────────────────────────────────────────────────
  Task<IReadOnlyList<FaqLookup>> GetFaqLookupsAsync(bool activeOnly = true);

  // ── Call Types ─────────────────────────────────────────────────────
  Task<IReadOnlyList<CallTypeLookup>> GetCallTypeLookupsAsync();

  // ── Debit Order Frequencies ────────────────────────────────────────
  Task<IReadOnlyList<DebitOrderFrequencyLookup>> GetDebitOrderFrequencyLookupsAsync();

  // ── Documents (file blob) ──────────────────────────────────────────

  /// <summary>
  /// Gets a document entity by ID (includes FileContent).
  /// </summary>
  Task<Document?> GetDocumentByIdAsync(int documentId);

  /// <summary>
  /// Gets the single maintenance document for a maintenance doc type.
  /// </summary>
  Task<MaintenanceDocument?> GetMaintenanceDocumentByTypeIdAsync(int maintenanceDocTypeId);

  /// <summary>
  /// Checks whether the maintenance doc type is marked as public.
  /// </summary>
  Task<bool> IsMaintenanceDocTypePublicAsync(int maintenanceDocTypeId);

  /// <summary>
  /// Gets the image document ID for an instrument provider.
  /// </summary>
  Task<int?> GetInstrumentProviderImageIdAsync(int instrumentProviderId);

  // ── Lookup by Name/Code (for KYCDD integration) ────────────────────

  /// <summary>
  /// Gets a bank by name (case-insensitive).
  /// </summary>
  Task<Bank?> GetBankByNameAsync(string bankName);

  /// <summary>
  /// Gets a bank account type by name (case-insensitive).
  /// </summary>
  Task<BankAccountType?> GetBankAccountTypeByNameAsync(string accountTypeName);

  /// <summary>
  /// Gets a province by name (case-insensitive).
  /// </summary>
  Task<Province?> GetProvinceByNameAsync(string provinceName);

  /// <summary>
  /// Gets a country by ISO country code.
  /// </summary>
  Task<Country?> GetCountryByCodeAsync(string countryCode);
}
