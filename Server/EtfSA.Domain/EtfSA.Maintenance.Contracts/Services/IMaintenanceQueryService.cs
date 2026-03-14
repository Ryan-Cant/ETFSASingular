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
  Task<List<BankLookup>> GetBankLookupsAsync();
  Task<PageResult<BankLookup>> GetBankLookupsPagedAsync(PageRequest<BankCriteria> pageRequest);

  // ── Bank Account Types ─────────────────────────────────────────────
  Task<List<BankAccountTypeLookup>> GetBankAccountTypeLookupsAsync();

  // ── Bank Branches ──────────────────────────────────────────────────
  Task<List<BankBranchLookup>> GetBankBranchLookupsAsync(int? bankId = null);

  // ── Instruments ────────────────────────────────────────────────────
  Task<Instrument?> GetInstrumentAsync(int instrumentId);
  Task<List<InstrumentLookup>> GetInstrumentLookupsAsync();
  Task<PageResult<InstrumentLookup>> GetInstrumentLookupsPagedAsync(PageRequest<InstrumentCriteria> pageRequest);

  // ── Asset Classes ──────────────────────────────────────────────────
  Task<AssetClass?> GetAssetClassAsync(int assetClassId);
  Task<List<AssetClassLookup>> GetAssetClassLookupsAsync();

  // ── Instrument Types ───────────────────────────────────────────────
  Task<List<InstrumentTypeLookup>> GetInstrumentTypeLookupsAsync();

  // ── Instrument Providers ───────────────────────────────────────────
  Task<List<InstrumentProviderLookup>> GetInstrumentProviderLookupsAsync(bool activeOnly = true);

  // ── Instrument Risk Ratings ────────────────────────────────────────
  Task<List<InstrumentRiskRatingLookup>> GetInstrumentRiskRatingLookupsAsync();

  // ── Instrument Portfolio Types ─────────────────────────────────────
  Task<List<InstrumentPortfolioTypeLookup>> GetInstrumentPortfolioTypeLookupsAsync(int? instrumentId = null);

  // ── Model Portfolio Instruments ────────────────────────────────────
  Task<List<ModelPortfolioInstrumentLookup>> GetModelPortfolioInstrumentLookupsAsync();

  // ── Market Prices ──────────────────────────────────────────────────
  Task<List<MarketPriceLookup>> GetMarketPriceLookupsAsync(int? instrumentId = null);

  // ── Investor Types ─────────────────────────────────────────────────
  Task<List<InvestorTypeLookup>> GetInvestorTypeLookupsAsync();

  // ── Investor Statuses ──────────────────────────────────────────────
  Task<List<InvestorStatusLookup>> GetInvestorStatusLookupsAsync();

  // ── Investor Sources ───────────────────────────────────────────────
  Task<List<InvestorSourceLookup>> GetInvestorSourceLookupsAsync();

  // ── Investor FICA Statuses ─────────────────────────────────────────
  Task<List<InvestorFicaStatusLookup>> GetInvestorFicaStatusLookupsAsync();

  // ── Investor History Statuses ──────────────────────────────────────
  Task<List<InvestorHistoryStatusLookup>> GetInvestorHistoryStatusLookupsAsync();

  // ── Investable Types ───────────────────────────────────────────────
  Task<List<InvestableTypeLookup>> GetInvestableTypeLookupsAsync();

  // ── Portfolio Types ────────────────────────────────────────────────
  Task<List<PortfolioTypeLookup>> GetPortfolioTypeLookupsAsync();

  // ── Trade Types ────────────────────────────────────────────────────
  Task<List<TradeTypeLookup>> GetTradeTypeLookupsAsync();

  // ── Payment Methods ────────────────────────────────────────────────
  Task<List<PaymentMethodLookup>> GetPaymentMethodLookupsAsync();

  // ── Source of Funds ────────────────────────────────────────────────
  Task<List<SourceOfFundsLookup>> GetSourceOfFundsLookupsAsync();

  // ── Income Treatments ──────────────────────────────────────────────
  Task<List<IncomeTreatmentLookup>> GetIncomeTreatmentLookupsAsync();

  // ── Countries ──────────────────────────────────────────────────────
  Task<List<CountryLookup>> GetCountryLookupsAsync();

  // ── Provinces ──────────────────────────────────────────────────────
  Task<List<ProvinceLookup>> GetProvinceLookupsAsync(int? countryId = null);

  // ── Regions ────────────────────────────────────────────────────────
  Task<List<RegionLookup>> GetRegionLookupsAsync();

  // ── Languages ──────────────────────────────────────────────────────
  Task<List<LanguageLookup>> GetLanguageLookupsAsync();

  // ── Strategies ─────────────────────────────────────────────────────
  Task<List<StrategyLookup>> GetStrategyLookupsAsync();

  // ── Communication Types ────────────────────────────────────────────
  Task<List<CommunicationTypeLookup>> GetCommunicationTypeLookupsAsync();

  // ── Communication Preference Types ─────────────────────────────────
  Task<List<CommunicationPreferenceTypeLookup>> GetCommunicationPreferenceTypeLookupsAsync();

  // ── Allowed Communication Preference Types ─────────────────────────
  Task<List<AllowedCommunicationPreferenceTypeLookup>> GetAllowedCommunicationPreferenceTypeLookupsAsync();

  // ── Document Types ─────────────────────────────────────────────────
  Task<List<DocumentTypeLookup>> GetDocumentTypeLookupsAsync();

  // ── Document Rejection Reasons ─────────────────────────────────────
  Task<List<DocumentRejectionReasonLookup>> GetDocumentRejectionReasonLookupsAsync();

  // ── Maintenance Doc Types ──────────────────────────────────────────
  Task<List<MaintenanceDocTypeLookup>> GetMaintenanceDocTypeLookupsAsync();

  // ── Maintenance Documents ──────────────────────────────────────────
  Task<List<MaintenanceDocumentLookup>> GetMaintenanceDocumentLookupsAsync(int? maintenanceDocTypeId = null);

  // ── Trade Costs ────────────────────────────────────────────────────

  /// <summary>
  /// Returns the current trade cost parameters from system settings.
  /// </summary>
  Task<TradeCost> GetTradeCostsAsync();

  // ── FAQs ───────────────────────────────────────────────────────────
  Task<List<FaqLookup>> GetFaqLookupsAsync(bool activeOnly = true);

  // ── Call Types ─────────────────────────────────────────────────────
  Task<List<CallTypeLookup>> GetCallTypeLookupsAsync();

  // ── Debit Order Frequencies ────────────────────────────────────────
  Task<List<DebitOrderFrequencyLookup>> GetDebitOrderFrequencyLookupsAsync();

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
