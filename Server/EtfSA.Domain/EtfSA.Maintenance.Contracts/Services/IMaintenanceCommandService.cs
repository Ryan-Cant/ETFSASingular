namespace EtfSA.Maintenance.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Service interface for maintenance command operations.
/// </summary>
public interface IMaintenanceCommandService
{
  /// <summary>Saves a bank (insert or update).</summary>
  /// <param name="bank">The bank entity to save.</param>
  /// <returns>The saved bank lookup, or <c>null</c> if deleted.</returns>
  Task<BankLookup?> SaveBankAsync(Bank bank);

  /// <summary>Deletes a bank by ID.</summary>
  /// <param name="bankId">The bank ID.</param>
  Task DeleteBankAsync(int bankId);

  /// <summary>Saves a bank account type (insert or update).</summary>
  /// <param name="bankAccountType">The bank account type entity to save.</param>
  /// <returns>The saved bank account type lookup, or <c>null</c> if deleted.</returns>
  Task<BankAccountTypeLookup?> SaveBankAccountTypeAsync(BankAccountType bankAccountType);

  /// <summary>Deletes a bank account type by ID.</summary>
  /// <param name="bankAccountTypeId">The bank account type ID.</param>
  Task DeleteBankAccountTypeAsync(int bankAccountTypeId);

  /// <summary>Saves a bank branch (insert or update).</summary>
  /// <param name="bankBranch">The bank branch entity to save.</param>
  /// <returns>The saved bank branch lookup, or <c>null</c> if deleted.</returns>
  Task<BankBranchLookup?> SaveBankBranchAsync(BankBranch bankBranch);

  /// <summary>Deletes a bank branch by ID.</summary>
  /// <param name="bankBranchId">The bank branch ID.</param>
  Task DeleteBankBranchAsync(int bankBranchId);

  /// <summary>Saves an instrument (insert or update).</summary>
  /// <param name="instrument">The instrument entity to save.</param>
  /// <returns>The saved instrument lookup, or <c>null</c> if deleted.</returns>
  Task<InstrumentLookup?> SaveInstrumentAsync(Instrument instrument);

  /// <summary>Deletes an instrument by ID.</summary>
  /// <param name="instrumentId">The instrument ID.</param>
  Task DeleteInstrumentAsync(int instrumentId);

  /// <summary>Saves an asset class (insert or update).</summary>
  /// <param name="assetClass">The asset class entity to save.</param>
  /// <returns>The saved asset class lookup, or <c>null</c> if deleted.</returns>
  Task<AssetClassLookup?> SaveAssetClassAsync(AssetClass assetClass);

  /// <summary>Deletes an asset class by ID.</summary>
  /// <param name="assetClassId">The asset class ID.</param>
  Task DeleteAssetClassAsync(int assetClassId);

  /// <summary>Saves an instrument type (insert or update).</summary>
  /// <param name="instrumentType">The instrument type entity to save.</param>
  /// <returns>The saved instrument type lookup, or <c>null</c> if deleted.</returns>
  Task<InstrumentTypeLookup?> SaveInstrumentTypeAsync(InstrumentType instrumentType);

  /// <summary>Deletes an instrument type by ID.</summary>
  /// <param name="instrumentTypeId">The instrument type ID.</param>
  Task DeleteInstrumentTypeAsync(int instrumentTypeId);

  /// <summary>Saves an instrument provider (insert or update).</summary>
  /// <param name="provider">The instrument provider entity to save.</param>
  /// <returns>The saved instrument provider lookup, or <c>null</c> if deleted.</returns>
  Task<InstrumentProviderLookup?> SaveInstrumentProviderAsync(InstrumentProvider provider);

  /// <summary>Deletes an instrument provider by ID.</summary>
  /// <param name="instrumentProviderId">The instrument provider ID.</param>
  Task DeleteInstrumentProviderAsync(int instrumentProviderId);

  /// <summary>Saves an instrument risk rating (insert or update).</summary>
  /// <param name="riskRating">The instrument risk rating entity to save.</param>
  /// <returns>The saved instrument risk rating lookup, or <c>null</c> if deleted.</returns>
  Task<InstrumentRiskRatingLookup?> SaveInstrumentRiskRatingAsync(InstrumentRiskRating riskRating);

  /// <summary>Deletes an instrument risk rating by ID.</summary>
  /// <param name="instrumentRiskRatingId">The instrument risk rating ID.</param>
  Task DeleteInstrumentRiskRatingAsync(int instrumentRiskRatingId);

  /// <summary>Saves an instrument portfolio type (insert or update).</summary>
  /// <param name="instrumentPortfolioType">The instrument portfolio type entity to save.</param>
  /// <returns>The saved instrument portfolio type lookup, or <c>null</c> if deleted.</returns>
  Task<InstrumentPortfolioTypeLookup?> SaveInstrumentPortfolioTypeAsync(InstrumentPortfolioType instrumentPortfolioType);

  /// <summary>Deletes an instrument portfolio type by ID.</summary>
  /// <param name="instrumentPortfolioTypeId">The instrument portfolio type ID.</param>
  Task DeleteInstrumentPortfolioTypeAsync(int instrumentPortfolioTypeId);

  /// <summary>Saves a model portfolio instrument (insert or update).</summary>
  /// <param name="modelPortfolioInstrument">The model portfolio instrument entity to save.</param>
  /// <returns>The saved model portfolio instrument lookup, or <c>null</c> if deleted.</returns>
  Task<ModelPortfolioInstrumentLookup?> SaveModelPortfolioInstrumentAsync(ModelPortfolioInstrument modelPortfolioInstrument);

  /// <summary>Deletes a model portfolio instrument by ID.</summary>
  /// <param name="modelPortfolioInstrumentId">The model portfolio instrument ID.</param>
  Task DeleteModelPortfolioInstrumentAsync(int modelPortfolioInstrumentId);

  /// <summary>Saves a market price (insert or update).</summary>
  /// <param name="marketPrice">The market price entity to save.</param>
  /// <returns>The saved market price lookup, or <c>null</c> if deleted.</returns>
  Task<MarketPriceLookup?> SaveMarketPriceAsync(MarketPrice marketPrice);

  /// <summary>Deletes a market price by ID.</summary>
  /// <param name="marketPriceId">The market price ID.</param>
  Task DeleteMarketPriceAsync(int marketPriceId);

  /// <summary>Saves an investor type (insert or update).</summary>
  /// <param name="investorType">The investor type entity to save.</param>
  /// <returns>The saved investor type lookup, or <c>null</c> if deleted.</returns>
  Task<InvestorTypeLookup?> SaveInvestorTypeAsync(InvestorType investorType);

  /// <summary>Deletes an investor type by ID.</summary>
  /// <param name="investorTypeId">The investor type ID.</param>
  Task DeleteInvestorTypeAsync(int investorTypeId);

  /// <summary>Saves an investor status (insert or update).</summary>
  /// <param name="investorStatus">The investor status entity to save.</param>
  /// <returns>The saved investor status lookup, or <c>null</c> if deleted.</returns>
  Task<InvestorStatusLookup?> SaveInvestorStatusAsync(InvestorStatus investorStatus);

  /// <summary>Deletes an investor status by ID.</summary>
  /// <param name="investorStatusId">The investor status ID.</param>
  Task DeleteInvestorStatusAsync(int investorStatusId);

  /// <summary>Saves an investor source (insert or update).</summary>
  /// <param name="investorSource">The investor source entity to save.</param>
  /// <returns>The saved investor source lookup, or <c>null</c> if deleted.</returns>
  Task<InvestorSourceLookup?> SaveInvestorSourceAsync(InvestorSource investorSource);

  /// <summary>Deletes an investor source by ID.</summary>
  /// <param name="investorSourceId">The investor source ID.</param>
  Task DeleteInvestorSourceAsync(int investorSourceId);

  /// <summary>Saves an investor FICA status (insert or update).</summary>
  /// <param name="investorFicaStatus">The investor FICA status entity to save.</param>
  /// <returns>The saved investor FICA status lookup, or <c>null</c> if deleted.</returns>
  Task<InvestorFicaStatusLookup?> SaveInvestorFicaStatusAsync(InvestorFicaStatus investorFicaStatus);

  /// <summary>Deletes an investor FICA status by ID.</summary>
  /// <param name="investorFicaStatusId">The investor FICA status ID.</param>
  Task DeleteInvestorFicaStatusAsync(int investorFicaStatusId);

  /// <summary>Saves an investor history status (insert or update).</summary>
  /// <param name="investorHistoryStatus">The investor history status entity to save.</param>
  /// <returns>The saved investor history status lookup, or <c>null</c> if deleted.</returns>
  Task<InvestorHistoryStatusLookup?> SaveInvestorHistoryStatusAsync(InvestorHistoryStatus investorHistoryStatus);

  /// <summary>Deletes an investor history status by ID.</summary>
  /// <param name="investorHistoryStatusId">The investor history status ID.</param>
  Task DeleteInvestorHistoryStatusAsync(int investorHistoryStatusId);

  /// <summary>Saves an investable type (insert or update).</summary>
  /// <param name="investableType">The investable type entity to save.</param>
  /// <returns>The saved investable type lookup, or <c>null</c> if deleted.</returns>
  Task<InvestableTypeLookup?> SaveInvestableTypeAsync(InvestableType investableType);

  /// <summary>Deletes an investable type by ID.</summary>
  /// <param name="investableTypeId">The investable type ID.</param>
  Task DeleteInvestableTypeAsync(int investableTypeId);

  /// <summary>Saves a portfolio type (insert or update).</summary>
  /// <param name="portfolioType">The portfolio type entity to save.</param>
  /// <returns>The saved portfolio type lookup, or <c>null</c> if deleted.</returns>
  Task<PortfolioTypeLookup?> SavePortfolioTypeAsync(PortfolioType portfolioType);

  /// <summary>Deletes a portfolio type by ID.</summary>
  /// <param name="portfolioTypeId">The portfolio type ID.</param>
  Task DeletePortfolioTypeAsync(int portfolioTypeId);

  /// <summary>Saves a trade type (insert or update).</summary>
  /// <param name="tradeType">The trade type entity to save.</param>
  /// <returns>The saved trade type lookup, or <c>null</c> if deleted.</returns>
  Task<TradeTypeLookup?> SaveTradeTypeAsync(TradeType tradeType);

  /// <summary>Deletes a trade type by ID.</summary>
  /// <param name="tradeTypeId">The trade type ID.</param>
  Task DeleteTradeTypeAsync(int tradeTypeId);

  /// <summary>Saves a payment method (insert or update).</summary>
  /// <param name="paymentMethod">The payment method entity to save.</param>
  /// <returns>The saved payment method lookup, or <c>null</c> if deleted.</returns>
  Task<PaymentMethodLookup?> SavePaymentMethodAsync(PaymentMethod paymentMethod);

  /// <summary>Deletes a payment method by ID.</summary>
  /// <param name="paymentMethodId">The payment method ID.</param>
  Task DeletePaymentMethodAsync(int paymentMethodId);

  /// <summary>Saves a source of funds (insert or update).</summary>
  /// <param name="sourceOfFunds">The source of funds entity to save.</param>
  /// <returns>The saved source of funds lookup, or <c>null</c> if deleted.</returns>
  Task<SourceOfFundsLookup?> SaveSourceOfFundsAsync(SourceOfFunds sourceOfFunds);

  /// <summary>Deletes a source of funds by ID.</summary>
  /// <param name="sourceOfFundsId">The source of funds ID.</param>
  Task DeleteSourceOfFundsAsync(int sourceOfFundsId);

  /// <summary>Saves an income treatment (insert or update).</summary>
  /// <param name="incomeTreatment">The income treatment entity to save.</param>
  /// <returns>The saved income treatment lookup, or <c>null</c> if deleted.</returns>
  Task<IncomeTreatmentLookup?> SaveIncomeTreatmentAsync(IncomeTreatment incomeTreatment);

  /// <summary>Deletes an income treatment by ID.</summary>
  /// <param name="incomeTreatmentId">The income treatment ID.</param>
  Task DeleteIncomeTreatmentAsync(int incomeTreatmentId);

  /// <summary>Saves a country (insert or update).</summary>
  /// <param name="country">The country entity to save.</param>
  /// <returns>The saved country lookup, or <c>null</c> if deleted.</returns>
  Task<CountryLookup?> SaveCountryAsync(Country country);

  /// <summary>Deletes a country by ID.</summary>
  /// <param name="countryId">The country ID.</param>
  Task DeleteCountryAsync(int countryId);

  /// <summary>Saves a province (insert or update).</summary>
  /// <param name="province">The province entity to save.</param>
  /// <returns>The saved province lookup, or <c>null</c> if deleted.</returns>
  Task<ProvinceLookup?> SaveProvinceAsync(Province province);

  /// <summary>Deletes a province by ID.</summary>
  /// <param name="provinceId">The province ID.</param>
  Task DeleteProvinceAsync(int provinceId);

  /// <summary>Saves a region (insert or update).</summary>
  /// <param name="region">The region entity to save.</param>
  /// <returns>The saved region lookup, or <c>null</c> if deleted.</returns>
  Task<RegionLookup?> SaveRegionAsync(Region region);

  /// <summary>Deletes a region by ID.</summary>
  /// <param name="regionId">The region ID.</param>
  Task DeleteRegionAsync(int regionId);

  /// <summary>Saves a language (insert or update).</summary>
  /// <param name="language">The language entity to save.</param>
  /// <returns>The saved language lookup, or <c>null</c> if deleted.</returns>
  Task<LanguageLookup?> SaveLanguageAsync(Language language);

  /// <summary>Deletes a language by ID.</summary>
  /// <param name="languageId">The language ID.</param>
  Task DeleteLanguageAsync(int languageId);

  /// <summary>Saves a strategy (insert or update).</summary>
  /// <param name="strategy">The strategy entity to save.</param>
  /// <returns>The saved strategy lookup, or <c>null</c> if deleted.</returns>
  Task<StrategyLookup?> SaveStrategyAsync(Strategy strategy);

  /// <summary>Deletes a strategy by ID.</summary>
  /// <param name="strategyId">The strategy ID.</param>
  Task DeleteStrategyAsync(int strategyId);

  /// <summary>Saves a communication type (insert or update).</summary>
  /// <param name="communicationType">The communication type entity to save.</param>
  /// <returns>The saved communication type lookup, or <c>null</c> if deleted.</returns>
  Task<CommunicationTypeLookup?> SaveCommunicationTypeAsync(CommunicationType communicationType);

  /// <summary>Deletes a communication type by ID.</summary>
  /// <param name="communicationTypeId">The communication type ID.</param>
  Task DeleteCommunicationTypeAsync(int communicationTypeId);

  /// <summary>Saves a communication preference type (insert or update).</summary>
  /// <param name="communicationPreferenceType">The communication preference type entity to save.</param>
  /// <returns>The saved communication preference type lookup, or <c>null</c> if deleted.</returns>
  Task<CommunicationPreferenceTypeLookup?> SaveCommunicationPreferenceTypeAsync(CommunicationPreferenceType communicationPreferenceType);

  /// <summary>Deletes a communication preference type by ID.</summary>
  /// <param name="communicationPreferenceTypeId">The communication preference type ID.</param>
  Task DeleteCommunicationPreferenceTypeAsync(int communicationPreferenceTypeId);

  /// <summary>Saves an allowed communication preference type (insert or update).</summary>
  /// <param name="entity">The allowed communication preference type entity to save.</param>
  /// <returns>The saved allowed communication preference type lookup, or <c>null</c> if deleted.</returns>
  Task<AllowedCommunicationPreferenceTypeLookup?> SaveAllowedCommunicationPreferenceTypeAsync(AllowedCommunicationPreferenceType entity);

  /// <summary>Deletes an allowed communication preference type by ID.</summary>
  /// <param name="allowedCommunicationPreferenceTypeId">The allowed communication preference type ID.</param>
  Task DeleteAllowedCommunicationPreferenceTypeAsync(int allowedCommunicationPreferenceTypeId);

  /// <summary>Saves a document type (insert or update).</summary>
  /// <param name="documentType">The document type entity to save.</param>
  /// <returns>The saved document type lookup, or <c>null</c> if deleted.</returns>
  Task<DocumentTypeLookup?> SaveDocumentTypeAsync(DocumentType documentType);

  /// <summary>Deletes a document type by ID.</summary>
  /// <param name="documentTypeId">The document type ID.</param>
  Task DeleteDocumentTypeAsync(int documentTypeId);

  /// <summary>Saves a document rejection reason (insert or update).</summary>
  /// <param name="reason">The document rejection reason entity to save.</param>
  /// <returns>The saved document rejection reason lookup, or <c>null</c> if deleted.</returns>
  Task<DocumentRejectionReasonLookup?> SaveDocumentRejectionReasonAsync(DocumentRejectionReason reason);

  /// <summary>Deletes a document rejection reason by ID.</summary>
  /// <param name="documentRejectionReasonId">The document rejection reason ID.</param>
  Task DeleteDocumentRejectionReasonAsync(int documentRejectionReasonId);

  /// <summary>Saves a document (insert or update).</summary>
  /// <param name="document">The document entity to save.</param>
  /// <returns>The saved document lookup, or <c>null</c> if deleted.</returns>
  Task<DocumentLookup?> SaveDocumentAsync(Document document);

  /// <summary>Deletes a document by ID.</summary>
  /// <param name="documentId">The document ID.</param>
  Task DeleteDocumentAsync(int documentId);

  /// <summary>Saves a document lock (insert or update).</summary>
  /// <param name="documentLock">The document lock entity to save.</param>
  /// <returns>The saved document lock lookup, or <c>null</c> if deleted.</returns>
  Task<DocumentLockLookup?> SaveDocumentLockAsync(DocumentLock documentLock);

  /// <summary>Deletes a document lock by ID.</summary>
  /// <param name="documentLockId">The document lock ID.</param>
  Task DeleteDocumentLockAsync(int documentLockId);

  /// <summary>Saves a maintenance doc type (insert or update).</summary>
  /// <param name="docType">The maintenance doc type entity to save.</param>
  /// <returns>The saved maintenance doc type lookup, or <c>null</c> if deleted.</returns>
  Task<MaintenanceDocTypeLookup?> SaveMaintenanceDocTypeAsync(MaintenanceDocType docType);

  /// <summary>Deletes a maintenance doc type by ID.</summary>
  /// <param name="maintenanceDocTypeId">The maintenance doc type ID.</param>
  Task DeleteMaintenanceDocTypeAsync(int maintenanceDocTypeId);

  /// <summary>Saves a maintenance document (insert or update).</summary>
  /// <param name="document">The maintenance document entity to save.</param>
  /// <returns>The saved maintenance document lookup, or <c>null</c> if deleted.</returns>
  Task<MaintenanceDocumentLookup?> SaveMaintenanceDocumentAsync(MaintenanceDocument document);

  /// <summary>Deletes a maintenance document by ID.</summary>
  /// <param name="maintenanceDocumentId">The maintenance document ID.</param>
  Task DeleteMaintenanceDocumentAsync(int maintenanceDocumentId);

  /// <summary>Saves a FAQ (insert or update).</summary>
  /// <param name="faq">The FAQ entity to save.</param>
  /// <returns>The saved FAQ lookup, or <c>null</c> if deleted.</returns>
  Task<FaqLookup?> SaveFaqAsync(FAQ faq);

  /// <summary>Deletes a FAQ by ID.</summary>
  /// <param name="faqId">The FAQ ID.</param>
  Task DeleteFaqAsync(int faqId);

  /// <summary>Saves a call type (insert or update).</summary>
  /// <param name="callType">The call type entity to save.</param>
  /// <returns>The saved call type lookup, or <c>null</c> if deleted.</returns>
  Task<CallTypeLookup?> SaveCallTypeAsync(CallType callType);

  /// <summary>Deletes a call type by ID.</summary>
  /// <param name="callTypeId">The call type ID.</param>
  Task DeleteCallTypeAsync(int callTypeId);

  /// <summary>Saves a debit order frequency (insert or update).</summary>
  /// <param name="debitOrderFrequency">The debit order frequency entity to save.</param>
  /// <returns>The saved debit order frequency lookup, or <c>null</c> if deleted.</returns>
  Task<DebitOrderFrequencyLookup?> SaveDebitOrderFrequencyAsync(DebitOrderFrequency debitOrderFrequency);

  /// <summary>Deletes a debit order frequency by ID.</summary>
  /// <param name="debitOrderFrequencyId">The debit order frequency ID.</param>
  Task DeleteDebitOrderFrequencyAsync(int debitOrderFrequencyId);
}
