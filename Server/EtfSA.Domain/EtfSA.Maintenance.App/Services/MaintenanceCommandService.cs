namespace EtfSA.Maintenance.App.Services;

using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrackableEntities.Common.Core;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Service for maintenance command operations.
/// </summary>
public class MaintenanceCommandService(
  MaintenanceDbContext maintenanceDbContext
) : IMaintenanceCommandService
{
  private readonly MaintenanceDbContext maintenanceDbContext = maintenanceDbContext;

  // ── Generic helpers ────────────────────────────────────────────────

  private async Task InsertOrUpdateAsync<T>(T entity, DbSet<T> dbSet) where T : class, ITrackable
  {
    if (entity.TrackingState == TrackingState.Added)
    {
      dbSet.Add(entity);
    }
    else
    {
      this.maintenanceDbContext.ApplyChanges(entity);
    }

    await this.maintenanceDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.maintenanceDbContext.AcceptChanges(entity);
  }

  private async Task DeleteByIdAsync<T>(DbSet<T> dbSet, int id, string entityName) where T : class
  {
    var entity = await dbSet.FindAsync(id).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException($"{entityName} with ID {id} not found.");

    dbSet.Remove(entity);
    await this.maintenanceDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  private async Task<TLookup?> SaveSimpleEntityAsync<T, TLookup>(
    T entity,
    DbSet<T> dbSet,
    int entityId,
    string entityName,
    Func<int, Task> deleteAsync,
    Func<T, TLookup> toLookup)
    where T : class, ITrackable
  {
    if (entity.TrackingState == TrackingState.Deleted)
    {
      await deleteAsync(entityId).ConfigureAwait(false);
      return default;
    }

    await this.InsertOrUpdateAsync(entity, dbSet).ConfigureAwait(false);
    return toLookup(entity);
  }

  // ── Banks ──────────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<BankLookup?> SaveBankAsync(Bank bank)
  {
    if (bank.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteBankAsync(bank.BankId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(bank, this.maintenanceDbContext.Banks).ConfigureAwait(false);
    return new BankLookup(bank);
  }

  /// <inheritdoc/>
  public Task DeleteBankAsync(int bankId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Banks, bankId, "Bank");
  }

  // ── Bank Account Types ─────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<BankAccountTypeLookup?> SaveBankAccountTypeAsync(BankAccountType bankAccountType)
  {
    return this.SaveSimpleEntityAsync(
      bankAccountType,
      this.maintenanceDbContext.BankAccountTypes,
      bankAccountType.BankAccountTypeId,
      "Bank account type",
      this.DeleteBankAccountTypeAsync,
      savedEntity => new BankAccountTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteBankAccountTypeAsync(int bankAccountTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.BankAccountTypes, bankAccountTypeId, "Bank account type");
  }

  // ── Bank Branches ──────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<BankBranchLookup?> SaveBankBranchAsync(BankBranch bankBranch)
  {
    if (bankBranch.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteBankBranchAsync(bankBranch.BankBranchId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(bankBranch, this.maintenanceDbContext.BankBranches).ConfigureAwait(false);

    var saved = await this.maintenanceDbContext.BankBranches
      .Include(branch => branch.Bank)
      .FirstAsync(branch => branch.BankBranchId == bankBranch.BankBranchId)
      .ConfigureAwait(false);

    return new BankBranchLookup(saved);
  }

  /// <inheritdoc/>
  public Task DeleteBankBranchAsync(int bankBranchId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.BankBranches, bankBranchId, "Bank branch");
  }

  // ── Instruments ────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<InstrumentLookup?> SaveInstrumentAsync(Instrument instrument)
  {
    if (instrument.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteInstrumentAsync(instrument.InstrumentId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(instrument, this.maintenanceDbContext.Instruments).ConfigureAwait(false);

    var saved = await this.maintenanceDbContext.Instruments
      .Include(inst => inst.AssetClass)
      .FirstAsync(inst => inst.InstrumentId == instrument.InstrumentId)
      .ConfigureAwait(false);

    return new InstrumentLookup(saved);
  }

  /// <inheritdoc/>
  public Task DeleteInstrumentAsync(int instrumentId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Instruments, instrumentId, "Instrument");
  }

  // ── Asset Classes ──────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<AssetClassLookup?> SaveAssetClassAsync(AssetClass assetClass)
  {
    if (assetClass.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteAssetClassAsync(assetClass.AssetClassId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(assetClass, this.maintenanceDbContext.AssetClasses).ConfigureAwait(false);
    return new AssetClassLookup(assetClass);
  }

  /// <inheritdoc/>
  public Task DeleteAssetClassAsync(int assetClassId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.AssetClasses, assetClassId, "Asset class");
  }

  // ── Instrument Types ───────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InstrumentTypeLookup?> SaveInstrumentTypeAsync(InstrumentType instrumentType)
  {
    return this.SaveSimpleEntityAsync(
      instrumentType,
      this.maintenanceDbContext.InstrumentTypes,
      instrumentType.InstrumentTypeId,
      "Instrument type",
      this.DeleteInstrumentTypeAsync,
      savedEntity => new InstrumentTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInstrumentTypeAsync(int instrumentTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InstrumentTypes, instrumentTypeId, "Instrument type");
  }

  // ── Instrument Providers ───────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InstrumentProviderLookup?> SaveInstrumentProviderAsync(InstrumentProvider provider)
  {
    return this.SaveSimpleEntityAsync(
      provider,
      this.maintenanceDbContext.InstrumentProviders,
      provider.InstrumentProviderId,
      "Instrument provider",
      this.DeleteInstrumentProviderAsync,
      savedEntity => new InstrumentProviderLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInstrumentProviderAsync(int instrumentProviderId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InstrumentProviders, instrumentProviderId, "Instrument provider");
  }

  // ── Instrument Risk Ratings ────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InstrumentRiskRatingLookup?> SaveInstrumentRiskRatingAsync(InstrumentRiskRating riskRating)
  {
    return this.SaveSimpleEntityAsync(
      riskRating,
      this.maintenanceDbContext.InstrumentRiskRatings,
      riskRating.InstrumentRiskRatingId,
      "Instrument risk rating",
      this.DeleteInstrumentRiskRatingAsync,
      savedEntity => new InstrumentRiskRatingLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInstrumentRiskRatingAsync(int instrumentRiskRatingId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InstrumentRiskRatings, instrumentRiskRatingId, "Instrument risk rating");
  }

  // ── Instrument Portfolio Types ─────────────────────────────────────

  /// <inheritdoc/>
  public async Task<InstrumentPortfolioTypeLookup?> SaveInstrumentPortfolioTypeAsync(
    InstrumentPortfolioType instrumentPortfolioType)
  {
    if (instrumentPortfolioType.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteInstrumentPortfolioTypeAsync(instrumentPortfolioType.InstrumentPortfolioTypeId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(instrumentPortfolioType, this.maintenanceDbContext.InstrumentPortfolioTypes).ConfigureAwait(false);

    var saved = await this.maintenanceDbContext.InstrumentPortfolioTypes
      .Include(portfolioType => portfolioType.Instrument)
      .Include(portfolioType => portfolioType.PortfolioType)
      .FirstAsync(portfolioType => portfolioType.InstrumentPortfolioTypeId == instrumentPortfolioType.InstrumentPortfolioTypeId)
      .ConfigureAwait(false);

    return new InstrumentPortfolioTypeLookup(saved);
  }

  /// <inheritdoc/>
  public Task DeleteInstrumentPortfolioTypeAsync(int instrumentPortfolioTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InstrumentPortfolioTypes, instrumentPortfolioTypeId, "Instrument portfolio type");
  }

  // ── Model Portfolio Instruments ────────────────────────────────────

  /// <inheritdoc/>
  public async Task<ModelPortfolioInstrumentLookup?> SaveModelPortfolioInstrumentAsync(
    ModelPortfolioInstrument modelPortfolioInstrument)
  {
    if (modelPortfolioInstrument.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteModelPortfolioInstrumentAsync(modelPortfolioInstrument.ModelPortfolioInstrumentId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(modelPortfolioInstrument, this.maintenanceDbContext.ModelPortfolioInstruments).ConfigureAwait(false);
    return new ModelPortfolioInstrumentLookup(modelPortfolioInstrument);
  }

  /// <inheritdoc/>
  public Task DeleteModelPortfolioInstrumentAsync(int modelPortfolioInstrumentId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.ModelPortfolioInstruments, modelPortfolioInstrumentId, "Model portfolio instrument");
  }

  // ── Market Prices ──────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<MarketPriceLookup?> SaveMarketPriceAsync(MarketPrice marketPrice)
  {
    if (marketPrice.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteMarketPriceAsync(marketPrice.MarketPriceId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(marketPrice, this.maintenanceDbContext.MarketPrices).ConfigureAwait(false);

    var saved = await this.maintenanceDbContext.MarketPrices
      .Include(price => price.Instrument)
      .FirstAsync(price => price.MarketPriceId == marketPrice.MarketPriceId)
      .ConfigureAwait(false);

    return new MarketPriceLookup(saved);
  }

  /// <inheritdoc/>
  public Task DeleteMarketPriceAsync(int marketPriceId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.MarketPrices, marketPriceId, "Market price");
  }

  // ── Investor Types ─────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InvestorTypeLookup?> SaveInvestorTypeAsync(InvestorType investorType)
  {
    return this.SaveSimpleEntityAsync(
      investorType,
      this.maintenanceDbContext.InvestorTypes,
      investorType.InvestorTypeId,
      "Investor type",
      this.DeleteInvestorTypeAsync,
      savedEntity => new InvestorTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInvestorTypeAsync(int investorTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InvestorTypes, investorTypeId, "Investor type");
  }

  // ── Investor Statuses ──────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InvestorStatusLookup?> SaveInvestorStatusAsync(InvestorStatus investorStatus)
  {
    return this.SaveSimpleEntityAsync(
      investorStatus,
      this.maintenanceDbContext.InvestorStatuses,
      investorStatus.InvestorStatusId,
      "Investor status",
      this.DeleteInvestorStatusAsync,
      savedEntity => new InvestorStatusLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInvestorStatusAsync(int investorStatusId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InvestorStatuses, investorStatusId, "Investor status");
  }

  // ── Investor Sources ───────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InvestorSourceLookup?> SaveInvestorSourceAsync(InvestorSource investorSource)
  {
    return this.SaveSimpleEntityAsync(
      investorSource,
      this.maintenanceDbContext.InvestorSources,
      investorSource.InvestorSourceId,
      "Investor source",
      this.DeleteInvestorSourceAsync,
      savedEntity => new InvestorSourceLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInvestorSourceAsync(int investorSourceId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InvestorSources, investorSourceId, "Investor source");
  }

  // ── Investor FICA Statuses ─────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InvestorFicaStatusLookup?> SaveInvestorFicaStatusAsync(InvestorFicaStatus investorFicaStatus)
  {
    return this.SaveSimpleEntityAsync(
      investorFicaStatus,
      this.maintenanceDbContext.InvestorFicaStatuses,
      investorFicaStatus.InvestorFicaStatusId,
      "Investor FICA status",
      this.DeleteInvestorFicaStatusAsync,
      savedEntity => new InvestorFicaStatusLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInvestorFicaStatusAsync(int investorFicaStatusId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InvestorFicaStatuses, investorFicaStatusId, "Investor FICA status");
  }

  // ── Investor History Statuses ──────────────────────────────────────

  /// <inheritdoc/>
  public Task<InvestorHistoryStatusLookup?> SaveInvestorHistoryStatusAsync(InvestorHistoryStatus investorHistoryStatus) =>
    this.SaveSimpleEntityAsync(
      investorHistoryStatus,
      this.maintenanceDbContext.InvestorHistoryStatuses,
      investorHistoryStatus.InvestorHistoryStatusId,
      "Investor history status",
      this.DeleteInvestorHistoryStatusAsync,
      savedEntity => new InvestorHistoryStatusLookup(savedEntity));

  /// <inheritdoc/>
  public Task DeleteInvestorHistoryStatusAsync(int investorHistoryStatusId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InvestorHistoryStatuses, investorHistoryStatusId, "Investor history status");
  }

  // ── Investable Types ───────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<InvestableTypeLookup?> SaveInvestableTypeAsync(InvestableType investableType)
  {
    return this.SaveSimpleEntityAsync(
      investableType,
      this.maintenanceDbContext.InvestableTypes,
      investableType.InvestableTypeId,
      "Investable type",
      this.DeleteInvestableTypeAsync,
      savedEntity => new InvestableTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteInvestableTypeAsync(int investableTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.InvestableTypes, investableTypeId, "Investable type");
  }

  // ── Portfolio Types ────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<PortfolioTypeLookup?> SavePortfolioTypeAsync(PortfolioType portfolioType)
  {
    return this.SaveSimpleEntityAsync(
      portfolioType,
      this.maintenanceDbContext.PortfolioTypes,
      portfolioType.PortfolioTypeId,
      "Portfolio type",
      this.DeletePortfolioTypeAsync,
      savedEntity => new PortfolioTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeletePortfolioTypeAsync(int portfolioTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.PortfolioTypes, portfolioTypeId, "Portfolio type");
  }

  // ── Trade Types ────────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<TradeTypeLookup?> SaveTradeTypeAsync(TradeType tradeType)
  {
    return this.SaveSimpleEntityAsync(
      tradeType,
      this.maintenanceDbContext.TradeTypes,
      tradeType.TradeTypeId,
      "Trade type",
      this.DeleteTradeTypeAsync,
      savedEntity => new TradeTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteTradeTypeAsync(int tradeTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.TradeTypes, tradeTypeId, "Trade type");
  }

  // ── Payment Methods ────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<PaymentMethodLookup?> SavePaymentMethodAsync(PaymentMethod paymentMethod)
  {
    return this.SaveSimpleEntityAsync(
      paymentMethod,
      this.maintenanceDbContext.PaymentMethods,
      paymentMethod.PaymentMethodId,
      "Payment method",
      this.DeletePaymentMethodAsync,
      savedEntity => new PaymentMethodLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeletePaymentMethodAsync(int paymentMethodId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.PaymentMethods, paymentMethodId, "Payment method");
  }

  // ── Source of Funds ────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<SourceOfFundsLookup?> SaveSourceOfFundsAsync(SourceOfFunds sourceOfFunds)
  {
    return this.SaveSimpleEntityAsync(
      sourceOfFunds,
      this.maintenanceDbContext.SourceOfFunds,
      sourceOfFunds.SourceOfFundsId,
      "Source of funds",
      this.DeleteSourceOfFundsAsync,
      savedEntity => new SourceOfFundsLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteSourceOfFundsAsync(int sourceOfFundsId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.SourceOfFunds, sourceOfFundsId, "Source of funds");
  }

  // ── Income Treatments ──────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<IncomeTreatmentLookup?> SaveIncomeTreatmentAsync(IncomeTreatment incomeTreatment)
  {
    return this.SaveSimpleEntityAsync(
      incomeTreatment,
      this.maintenanceDbContext.IncomeTreatments,
      incomeTreatment.IncomeTreatmentId,
      "Income treatment",
      this.DeleteIncomeTreatmentAsync,
      savedEntity => new IncomeTreatmentLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteIncomeTreatmentAsync(int incomeTreatmentId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.IncomeTreatments, incomeTreatmentId, "Income treatment");
  }

  // ── Countries ──────────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<CountryLookup?> SaveCountryAsync(Country country)
  {
    return this.SaveSimpleEntityAsync(
      country,
      this.maintenanceDbContext.Countries,
      country.CountryId,
      "Country",
      this.DeleteCountryAsync,
      savedEntity => new CountryLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteCountryAsync(int countryId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Countries, countryId, "Country");
  }

  // ── Provinces ──────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<ProvinceLookup?> SaveProvinceAsync(Province province)
  {
    if (province.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteProvinceAsync(province.ProvinceId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(province, this.maintenanceDbContext.Provinces).ConfigureAwait(false);

    var saved = await this.maintenanceDbContext.Provinces
      .Include(prov => prov.Country)
      .FirstAsync(prov => prov.ProvinceId == province.ProvinceId)
      .ConfigureAwait(false);

    return new ProvinceLookup(saved);
  }

  /// <inheritdoc/>
  public Task DeleteProvinceAsync(int provinceId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Provinces, provinceId, "Province");
  }

  // ── Regions ────────────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<RegionLookup?> SaveRegionAsync(Region region)
  {
    return this.SaveSimpleEntityAsync(
      region,
      this.maintenanceDbContext.Regions,
      region.RegionId,
      "Region",
      this.DeleteRegionAsync,
      savedEntity => new RegionLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteRegionAsync(int regionId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Regions, regionId, "Region");
  }

  // ── Languages ──────────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<LanguageLookup?> SaveLanguageAsync(Language language)
  {
    return this.SaveSimpleEntityAsync(
      language,
      this.maintenanceDbContext.Languages,
      language.LanguageId,
      "Language",
      this.DeleteLanguageAsync,
      savedEntity => new LanguageLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteLanguageAsync(int languageId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Languages, languageId, "Language");
  }

  // ── Strategies ─────────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<StrategyLookup?> SaveStrategyAsync(Strategy strategy)
  {
    return this.SaveSimpleEntityAsync(
      strategy,
      this.maintenanceDbContext.Strategies,
      strategy.StrategyId,
      "Strategy",
      this.DeleteStrategyAsync,
      savedEntity => new StrategyLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteStrategyAsync(int strategyId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Strategies, strategyId, "Strategy");
  }

  // ── Communication Types ────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<CommunicationTypeLookup?> SaveCommunicationTypeAsync(CommunicationType communicationType)
  {
    return this.SaveSimpleEntityAsync(
      communicationType,
      this.maintenanceDbContext.CommunicationTypes,
      communicationType.CommunicationTypeId,
      "Communication type",
      this.DeleteCommunicationTypeAsync,
      savedEntity => new CommunicationTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteCommunicationTypeAsync(int communicationTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.CommunicationTypes, communicationTypeId, "Communication type");
  }

  // ── Communication Preference Types ─────────────────────────────────

  /// <inheritdoc/>
  public Task<CommunicationPreferenceTypeLookup?> SaveCommunicationPreferenceTypeAsync(
    CommunicationPreferenceType communicationPreferenceType)
  {
    return this.SaveSimpleEntityAsync(
      communicationPreferenceType,
      this.maintenanceDbContext.CommunicationPreferenceTypes,
      communicationPreferenceType.CommunicationPreferenceTypeId,
      "Communication preference type",
      this.DeleteCommunicationPreferenceTypeAsync,
      savedEntity => new CommunicationPreferenceTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteCommunicationPreferenceTypeAsync(int communicationPreferenceTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.CommunicationPreferenceTypes, communicationPreferenceTypeId, "Communication preference type");
  }

  // ── Allowed Communication Preference Types ─────────────────────────

  /// <inheritdoc/>
  public async Task<AllowedCommunicationPreferenceTypeLookup?> SaveAllowedCommunicationPreferenceTypeAsync(AllowedCommunicationPreferenceType entity)
  {
    if (entity.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteAllowedCommunicationPreferenceTypeAsync(entity.AllowedCommunicationPreferenceTypeId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(entity, this.maintenanceDbContext.AllowedCommunicationPreferenceTypes).ConfigureAwait(false);

    var saved = await this.maintenanceDbContext.AllowedCommunicationPreferenceTypes
      .Include(allowedCommPref => allowedCommPref.CommunicationType)
      .Include(allowedCommPref => allowedCommPref.CommunicationPreferenceType)
      .FirstAsync(allowedCommPref => allowedCommPref.AllowedCommunicationPreferenceTypeId == entity.AllowedCommunicationPreferenceTypeId)
      .ConfigureAwait(false);

    return new AllowedCommunicationPreferenceTypeLookup(saved);
  }

  /// <inheritdoc/>
  public Task DeleteAllowedCommunicationPreferenceTypeAsync(int allowedCommunicationPreferenceTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.AllowedCommunicationPreferenceTypes, allowedCommunicationPreferenceTypeId, "Allowed communication preference type");
  }

  // ── Document Types ─────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<DocumentTypeLookup?> SaveDocumentTypeAsync(DocumentType documentType)
  {
    return this.SaveSimpleEntityAsync(
      documentType,
      this.maintenanceDbContext.DocumentTypes,
      documentType.DocumentTypeId,
      "Document type",
      this.DeleteDocumentTypeAsync,
      savedEntity => new DocumentTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteDocumentTypeAsync(int documentTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.DocumentTypes, documentTypeId, "Document type");
  }

  // ── Document Rejection Reasons ─────────────────────────────────────

  /// <inheritdoc/>
  public Task<DocumentRejectionReasonLookup?> SaveDocumentRejectionReasonAsync(DocumentRejectionReason reason)
  {
    return this.SaveSimpleEntityAsync(
      reason,
      this.maintenanceDbContext.DocumentRejectionReasons,
      reason.DocumentRejectionReasonId,
      "Document rejection reason",
      this.DeleteDocumentRejectionReasonAsync,
      savedEntity => new DocumentRejectionReasonLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteDocumentRejectionReasonAsync(int documentRejectionReasonId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.DocumentRejectionReasons, documentRejectionReasonId, "Document rejection reason");
  }

  // ── Documents ──────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<DocumentLookup?> SaveDocumentAsync(Document document)
  {
    if (document.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteDocumentAsync(document.DocumentId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(document, this.maintenanceDbContext.Documents).ConfigureAwait(false);
    return new DocumentLookup(document);
  }

  /// <inheritdoc/>
  public Task DeleteDocumentAsync(int documentId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.Documents, documentId, "Document");
  }

  // ── Document Locks ─────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<DocumentLockLookup?> SaveDocumentLockAsync(DocumentLock documentLock)
  {
    if (documentLock.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteDocumentLockAsync(documentLock.DocumentLockId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(documentLock, this.maintenanceDbContext.DocumentLocks).ConfigureAwait(false);
    return new DocumentLockLookup(documentLock);
  }

  /// <inheritdoc/>
  public Task DeleteDocumentLockAsync(int documentLockId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.DocumentLocks, documentLockId, "Document lock");
  }

  // ── Maintenance Doc Types ──────────────────────────────────────────

  /// <inheritdoc/>
  public Task<MaintenanceDocTypeLookup?> SaveMaintenanceDocTypeAsync(MaintenanceDocType docType)
  {
    return this.SaveSimpleEntityAsync(
      docType,
      this.maintenanceDbContext.MaintenanceDocTypes,
      docType.MaintenanceDocTypeId,
      "Maintenance doc type",
      this.DeleteMaintenanceDocTypeAsync,
      savedEntity => new MaintenanceDocTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteMaintenanceDocTypeAsync(int maintenanceDocTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.MaintenanceDocTypes, maintenanceDocTypeId, "Maintenance doc type");
  }

  // ── Maintenance Documents ──────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<MaintenanceDocumentLookup?> SaveMaintenanceDocumentAsync(MaintenanceDocument document)
  {
    if (document.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteMaintenanceDocumentAsync(document.MaintenanceDocumentId).ConfigureAwait(false);
      return null;
    }

    await this.InsertOrUpdateAsync(document, this.maintenanceDbContext.MaintenanceDocuments).ConfigureAwait(false);

    var saved = await this.maintenanceDbContext.MaintenanceDocuments
      .Include(maintenanceDoc => maintenanceDoc.MaintenanceDocType)
      .FirstAsync(maintenanceDoc => maintenanceDoc.MaintenanceDocumentId == document.MaintenanceDocumentId)
      .ConfigureAwait(false);

    return new MaintenanceDocumentLookup(saved);
  }

  /// <inheritdoc/>
  public Task DeleteMaintenanceDocumentAsync(int maintenanceDocumentId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.MaintenanceDocuments, maintenanceDocumentId, "Maintenance document");
  }

  // ── FAQs ───────────────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<FaqLookup?> SaveFaqAsync(FAQ faq)
  {
    return this.SaveSimpleEntityAsync(
      faq,
      this.maintenanceDbContext.FAQs,
      faq.FaqId,
      "FAQ",
      this.DeleteFaqAsync,
      savedEntity => new FaqLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteFaqAsync(int faqId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.FAQs, faqId, "FAQ");
  }

  // ── Call Types ─────────────────────────────────────────────────────

  /// <inheritdoc/>
  public Task<CallTypeLookup?> SaveCallTypeAsync(CallType callType)
  {
    return this.SaveSimpleEntityAsync(
      callType,
      this.maintenanceDbContext.CallTypes,
      callType.CallTypeId,
      "Call type",
      this.DeleteCallTypeAsync,
      savedEntity => new CallTypeLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteCallTypeAsync(int callTypeId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.CallTypes, callTypeId, "Call type");
  }

  // ── Debit Order Frequencies ────────────────────────────────────────

  /// <inheritdoc/>
  public Task<DebitOrderFrequencyLookup?> SaveDebitOrderFrequencyAsync(DebitOrderFrequency debitOrderFrequency)
  {
    return this.SaveSimpleEntityAsync(
      debitOrderFrequency,
      this.maintenanceDbContext.DebitOrderFrequencies,
      debitOrderFrequency.DebitOrderFrequencyId,
      "Debit order frequency",
      this.DeleteDebitOrderFrequencyAsync,
      savedEntity => new DebitOrderFrequencyLookup(savedEntity));
  }

  /// <inheritdoc/>
  public Task DeleteDebitOrderFrequencyAsync(int debitOrderFrequencyId)
  {
    return this.DeleteByIdAsync(this.maintenanceDbContext.DebitOrderFrequencies, debitOrderFrequencyId, "Debit order frequency");
  }
}
