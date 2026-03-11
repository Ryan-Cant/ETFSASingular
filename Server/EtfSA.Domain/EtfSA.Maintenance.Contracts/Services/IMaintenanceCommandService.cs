namespace EtfSA.Maintenance.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Service interface for maintenance command operations.
/// </summary>
public interface IMaintenanceCommandService
{
  // ── Banks ──────────────────────────────────────────────────────────
  Task<BankLookup?> SaveBankAsync(Bank bank);
  Task DeleteBankAsync(int bankId);

  // ── Bank Account Types ─────────────────────────────────────────────
  Task<BankAccountTypeLookup?> SaveBankAccountTypeAsync(BankAccountType bankAccountType);
  Task DeleteBankAccountTypeAsync(int bankAccountTypeId);

  // ── Bank Branches ──────────────────────────────────────────────────
  Task<BankBranchLookup?> SaveBankBranchAsync(BankBranch bankBranch);
  Task DeleteBankBranchAsync(int bankBranchId);

  // ── Instruments ────────────────────────────────────────────────────
  Task<InstrumentLookup?> SaveInstrumentAsync(Instrument instrument);
  Task DeleteInstrumentAsync(int instrumentId);

  // ── Asset Classes ──────────────────────────────────────────────────
  Task<AssetClassLookup?> SaveAssetClassAsync(AssetClass assetClass);
  Task DeleteAssetClassAsync(int assetClassId);

  // ── Instrument Types ───────────────────────────────────────────────
  Task<InstrumentTypeLookup?> SaveInstrumentTypeAsync(InstrumentType instrumentType);
  Task DeleteInstrumentTypeAsync(int instrumentTypeId);

  // ── Instrument Providers ───────────────────────────────────────────
  Task<InstrumentProviderLookup?> SaveInstrumentProviderAsync(InstrumentProvider provider);
  Task DeleteInstrumentProviderAsync(int instrumentProviderId);

  // ── Instrument Risk Ratings ────────────────────────────────────────
  Task<InstrumentRiskRatingLookup?> SaveInstrumentRiskRatingAsync(InstrumentRiskRating riskRating);
  Task DeleteInstrumentRiskRatingAsync(int instrumentRiskRatingId);

  // ── Instrument Portfolio Types ─────────────────────────────────────
  Task<InstrumentPortfolioTypeLookup?> SaveInstrumentPortfolioTypeAsync(InstrumentPortfolioType instrumentPortfolioType);
  Task DeleteInstrumentPortfolioTypeAsync(int instrumentPortfolioTypeId);

  // ── Model Portfolio Instruments ────────────────────────────────────
  Task<ModelPortfolioInstrumentLookup?> SaveModelPortfolioInstrumentAsync(ModelPortfolioInstrument modelPortfolioInstrument);
  Task DeleteModelPortfolioInstrumentAsync(int modelPortfolioInstrumentId);

  // ── Market Prices ──────────────────────────────────────────────────
  Task<MarketPriceLookup?> SaveMarketPriceAsync(MarketPrice marketPrice);
  Task DeleteMarketPriceAsync(int marketPriceId);

  // ── Investor Types ─────────────────────────────────────────────────
  Task<InvestorTypeLookup?> SaveInvestorTypeAsync(InvestorType investorType);
  Task DeleteInvestorTypeAsync(int investorTypeId);

  // ── Investor Statuses ──────────────────────────────────────────────
  Task<InvestorStatusLookup?> SaveInvestorStatusAsync(InvestorStatus investorStatus);
  Task DeleteInvestorStatusAsync(int investorStatusId);

  // ── Investor Sources ───────────────────────────────────────────────
  Task<InvestorSourceLookup?> SaveInvestorSourceAsync(InvestorSource investorSource);
  Task DeleteInvestorSourceAsync(int investorSourceId);

  // ── Investor FICA Statuses ─────────────────────────────────────────
  Task<InvestorFicaStatusLookup?> SaveInvestorFicaStatusAsync(InvestorFicaStatus investorFicaStatus);
  Task DeleteInvestorFicaStatusAsync(int investorFicaStatusId);

  // ── Investor History Statuses ──────────────────────────────────────
  Task<InvestorHistoryStatusLookup?> SaveInvestorHistoryStatusAsync(InvestorHistoryStatus investorHistoryStatus);
  Task DeleteInvestorHistoryStatusAsync(int investorHistoryStatusId);

  // ── Investable Types ───────────────────────────────────────────────
  Task<InvestableTypeLookup?> SaveInvestableTypeAsync(InvestableType investableType);
  Task DeleteInvestableTypeAsync(int investableTypeId);

  // ── Portfolio Types ────────────────────────────────────────────────
  Task<PortfolioTypeLookup?> SavePortfolioTypeAsync(PortfolioType portfolioType);
  Task DeletePortfolioTypeAsync(int portfolioTypeId);

  // ── Trade Types ────────────────────────────────────────────────────
  Task<TradeTypeLookup?> SaveTradeTypeAsync(TradeType tradeType);
  Task DeleteTradeTypeAsync(int tradeTypeId);

  // ── Payment Methods ────────────────────────────────────────────────
  Task<PaymentMethodLookup?> SavePaymentMethodAsync(PaymentMethod paymentMethod);
  Task DeletePaymentMethodAsync(int paymentMethodId);

  // ── Source of Funds ────────────────────────────────────────────────
  Task<SourceOfFundsLookup?> SaveSourceOfFundsAsync(SourceOfFunds sourceOfFunds);
  Task DeleteSourceOfFundsAsync(int sourceOfFundsId);

  // ── Income Treatments ──────────────────────────────────────────────
  Task<IncomeTreatmentLookup?> SaveIncomeTreatmentAsync(IncomeTreatment incomeTreatment);
  Task DeleteIncomeTreatmentAsync(int incomeTreatmentId);

  // ── Countries ──────────────────────────────────────────────────────
  Task<CountryLookup?> SaveCountryAsync(Country country);
  Task DeleteCountryAsync(int countryId);

  // ── Provinces ──────────────────────────────────────────────────────
  Task<ProvinceLookup?> SaveProvinceAsync(Province province);
  Task DeleteProvinceAsync(int provinceId);

  // ── Regions ────────────────────────────────────────────────────────
  Task<RegionLookup?> SaveRegionAsync(Region region);
  Task DeleteRegionAsync(int regionId);

  // ── Languages ──────────────────────────────────────────────────────
  Task<LanguageLookup?> SaveLanguageAsync(Language language);
  Task DeleteLanguageAsync(int languageId);

  // ── Strategies ─────────────────────────────────────────────────────
  Task<StrategyLookup?> SaveStrategyAsync(Strategy strategy);
  Task DeleteStrategyAsync(int strategyId);

  // ── Communication Types ────────────────────────────────────────────
  Task<CommunicationTypeLookup?> SaveCommunicationTypeAsync(CommunicationType communicationType);
  Task DeleteCommunicationTypeAsync(int communicationTypeId);

  // ── Communication Preference Types ─────────────────────────────────
  Task<CommunicationPreferenceTypeLookup?> SaveCommunicationPreferenceTypeAsync(CommunicationPreferenceType communicationPreferenceType);
  Task DeleteCommunicationPreferenceTypeAsync(int communicationPreferenceTypeId);

  // ── Allowed Communication Preference Types ─────────────────────────
  Task<AllowedCommunicationPreferenceTypeLookup?> SaveAllowedCommunicationPreferenceTypeAsync(AllowedCommunicationPreferenceType entity);
  Task DeleteAllowedCommunicationPreferenceTypeAsync(int allowedCommunicationPreferenceTypeId);

  // ── Document Types ─────────────────────────────────────────────────
  Task<DocumentTypeLookup?> SaveDocumentTypeAsync(DocumentType documentType);
  Task DeleteDocumentTypeAsync(int documentTypeId);

  // ── Document Rejection Reasons ─────────────────────────────────────
  Task<DocumentRejectionReasonLookup?> SaveDocumentRejectionReasonAsync(DocumentRejectionReason reason);
  Task DeleteDocumentRejectionReasonAsync(int documentRejectionReasonId);

  // ── Documents ──────────────────────────────────────────────────────
  Task<DocumentLookup?> SaveDocumentAsync(Document document);
  Task DeleteDocumentAsync(int documentId);

  // ── Document Locks ─────────────────────────────────────────────────
  Task<DocumentLockLookup?> SaveDocumentLockAsync(DocumentLock documentLock);
  Task DeleteDocumentLockAsync(int documentLockId);

  // ── Maintenance Doc Types ──────────────────────────────────────────
  Task<MaintenanceDocTypeLookup?> SaveMaintenanceDocTypeAsync(MaintenanceDocType docType);
  Task DeleteMaintenanceDocTypeAsync(int maintenanceDocTypeId);

  // ── Maintenance Documents ──────────────────────────────────────────
  Task<MaintenanceDocumentLookup?> SaveMaintenanceDocumentAsync(MaintenanceDocument document);
  Task DeleteMaintenanceDocumentAsync(int maintenanceDocumentId);

  // ── FAQs ───────────────────────────────────────────────────────────
  Task<FaqLookup?> SaveFaqAsync(FAQ faq);
  Task DeleteFaqAsync(int faqId);

  // ── Call Types ─────────────────────────────────────────────────────
  Task<CallTypeLookup?> SaveCallTypeAsync(CallType callType);
  Task DeleteCallTypeAsync(int callTypeId);

  // ── Debit Order Frequencies ────────────────────────────────────────
  Task<DebitOrderFrequencyLookup?> SaveDebitOrderFrequencyAsync(DebitOrderFrequency debitOrderFrequency);
  Task DeleteDebitOrderFrequencyAsync(int debitOrderFrequencyId);
}
