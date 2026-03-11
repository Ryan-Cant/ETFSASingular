namespace EtfSA.Maintenance.Api.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Maintenance.App;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Controller for maintenance command operations.
/// </summary>
[Route("api/maintenance")]
[ApiController]
public class MaintenanceCommandController(
  IMaintenanceCommandService maintenanceCommandService
) : ControllerBase
{
  private readonly IMaintenanceCommandService maintenanceCommandService = maintenanceCommandService;

  // ── Banks ──────────────────────────────────────────────────────────

  /// <summary>
  /// Saves a bank (insert or update).
  /// </summary>
  /// <param name="bank">The bank to save.</param>
  /// <returns>The saved bank lookup.</returns>
  [HttpPost("bank")]
  [RequireRole(MaintenanceRoles.Banks.Edit)]
  public Task<BankLookup?> SaveBank([FromBody] Bank bank)
  {
    return this.maintenanceCommandService.SaveBankAsync(bank);
  }

  /// <summary>
  /// Deletes a bank.
  /// </summary>
  /// <param name="bankId">The bank ID.</param>
  [HttpDelete("bank/{bankId}")]
  [RequireRole(MaintenanceRoles.Banks.Delete)]
  public Task DeleteBank([FromRoute] int bankId)
  {
    return this.maintenanceCommandService.DeleteBankAsync(bankId);
  }

  // ── Bank Account Types ─────────────────────────────────────────────

  /// <summary>
  /// Saves a bank account type (insert or update).
  /// </summary>
  /// <param name="bankAccountType">The bank account type to save.</param>
  /// <returns>The saved bank account type lookup.</returns>
  [HttpPost("bank-account-type")]
  [RequireRole(MaintenanceRoles.BankAccountTypes.Edit)]
  public Task<BankAccountTypeLookup?> SaveBankAccountType([FromBody] BankAccountType bankAccountType)
  {
    return this.maintenanceCommandService.SaveBankAccountTypeAsync(bankAccountType);
  }

  /// <summary>
  /// Deletes a bank account type.
  /// </summary>
  /// <param name="bankAccountTypeId">The bank account type ID.</param>
  [HttpDelete("bank-account-type/{bankAccountTypeId}")]
  [RequireRole(MaintenanceRoles.BankAccountTypes.Delete)]
  public Task DeleteBankAccountType([FromRoute] int bankAccountTypeId)
  {
    return this.maintenanceCommandService.DeleteBankAccountTypeAsync(bankAccountTypeId);
  }

  // ── Bank Branches ──────────────────────────────────────────────────

  /// <summary>
  /// Saves a bank branch (insert or update).
  /// </summary>
  /// <param name="bankBranch">The bank branch to save.</param>
  /// <returns>The saved bank branch lookup.</returns>
  [HttpPost("bank-branch")]
  [RequireRole(MaintenanceRoles.BankBranches.Edit)]
  public Task<BankBranchLookup?> SaveBankBranch([FromBody] BankBranch bankBranch)
  {
    return this.maintenanceCommandService.SaveBankBranchAsync(bankBranch);
  }

  /// <summary>
  /// Deletes a bank branch.
  /// </summary>
  /// <param name="bankBranchId">The bank branch ID.</param>
  [HttpDelete("bank-branch/{bankBranchId}")]
  [RequireRole(MaintenanceRoles.BankBranches.Delete)]
  public Task DeleteBankBranch([FromRoute] int bankBranchId)
  {
    return this.maintenanceCommandService.DeleteBankBranchAsync(bankBranchId);
  }

  // ── Instruments ────────────────────────────────────────────────────

  /// <summary>
  /// Saves an instrument (insert or update).
  /// </summary>
  /// <param name="instrument">The instrument to save.</param>
  /// <returns>The saved instrument lookup.</returns>
  [HttpPost("instrument")]
  [RequireRole(MaintenanceRoles.Instruments.Edit)]
  public Task<InstrumentLookup?> SaveInstrument([FromBody] Instrument instrument)
  {
    return this.maintenanceCommandService.SaveInstrumentAsync(instrument);
  }

  /// <summary>
  /// Deletes an instrument.
  /// </summary>
  /// <param name="instrumentId">The instrument ID.</param>
  [HttpDelete("instrument/{instrumentId}")]
  [RequireRole(MaintenanceRoles.Instruments.Delete)]
  public Task DeleteInstrument([FromRoute] int instrumentId)
  {
    return this.maintenanceCommandService.DeleteInstrumentAsync(instrumentId);
  }

  // ── Asset Classes ──────────────────────────────────────────────────

  /// <summary>
  /// Saves an asset class (insert or update).
  /// </summary>
  /// <param name="assetClass">The asset class to save.</param>
  /// <returns>The saved asset class.</returns>
  [HttpPost("asset-class")]
  [RequireRole(MaintenanceRoles.AssetClasses.Edit)]
  public Task<AssetClassLookup?> SaveAssetClass([FromBody] AssetClass assetClass)
  {
    return this.maintenanceCommandService.SaveAssetClassAsync(assetClass);
  }

  /// <summary>
  /// Deletes an asset class.
  /// </summary>
  /// <param name="assetClassId">The asset class ID.</param>
  [HttpDelete("asset-class/{assetClassId}")]
  [RequireRole(MaintenanceRoles.AssetClasses.Delete)]
  public Task DeleteAssetClass([FromRoute] int assetClassId)
  {
    return this.maintenanceCommandService.DeleteAssetClassAsync(assetClassId);
  }

  // ── Instrument Types ───────────────────────────────────────────────

  /// <summary>
  /// Saves an instrument type (insert or update).
  /// </summary>
  /// <param name="instrumentType">The instrument type to save.</param>
  /// <returns>The saved instrument type lookup.</returns>
  [HttpPost("instrument-type")]
  [RequireRole(MaintenanceRoles.InstrumentTypes.Edit)]
  public Task<InstrumentTypeLookup?> SaveInstrumentType([FromBody] InstrumentType instrumentType)
  {
    return this.maintenanceCommandService.SaveInstrumentTypeAsync(instrumentType);
  }

  /// <summary>
  /// Deletes an instrument type.
  /// </summary>
  /// <param name="instrumentTypeId">The instrument type ID.</param>
  [HttpDelete("instrument-type/{instrumentTypeId}")]
  [RequireRole(MaintenanceRoles.InstrumentTypes.Delete)]
  public Task DeleteInstrumentType([FromRoute] int instrumentTypeId)
  {
    return this.maintenanceCommandService.DeleteInstrumentTypeAsync(instrumentTypeId);
  }

  // ── Instrument Providers ───────────────────────────────────────────

  /// <summary>
  /// Saves an instrument provider (insert or update).
  /// </summary>
  /// <param name="provider">The instrument provider to save.</param>
  /// <returns>The saved instrument provider lookup.</returns>
  [HttpPost("instrument-provider")]
  [RequireRole(MaintenanceRoles.InstrumentProviders.Edit)]
  public Task<InstrumentProviderLookup?> SaveInstrumentProvider([FromBody] InstrumentProvider provider)
  {
    return this.maintenanceCommandService.SaveInstrumentProviderAsync(provider);
  }

  /// <summary>
  /// Deletes an instrument provider.
  /// </summary>
  /// <param name="instrumentProviderId">The instrument provider ID.</param>
  [HttpDelete("instrument-provider/{instrumentProviderId}")]
  [RequireRole(MaintenanceRoles.InstrumentProviders.Delete)]
  public Task DeleteInstrumentProvider([FromRoute] int instrumentProviderId)
  {
    return this.maintenanceCommandService.DeleteInstrumentProviderAsync(instrumentProviderId);
  }

  // ── Instrument Risk Ratings ────────────────────────────────────────

  /// <summary>
  /// Saves an instrument risk rating (insert or update).
  /// </summary>
  /// <param name="riskRating">The instrument risk rating to save.</param>
  /// <returns>The saved instrument risk rating lookup.</returns>
  [HttpPost("instrument-risk-rating")]
  [RequireRole(MaintenanceRoles.InstrumentRiskRatings.Edit)]
  public Task<InstrumentRiskRatingLookup?> SaveInstrumentRiskRating([FromBody] InstrumentRiskRating riskRating)
  {
    return this.maintenanceCommandService.SaveInstrumentRiskRatingAsync(riskRating);
  }

  /// <summary>
  /// Deletes an instrument risk rating.
  /// </summary>
  /// <param name="instrumentRiskRatingId">The instrument risk rating ID.</param>
  [HttpDelete("instrument-risk-rating/{instrumentRiskRatingId}")]
  [RequireRole(MaintenanceRoles.InstrumentRiskRatings.Delete)]
  public Task DeleteInstrumentRiskRating([FromRoute] int instrumentRiskRatingId)
  {
    return this.maintenanceCommandService.DeleteInstrumentRiskRatingAsync(instrumentRiskRatingId);
  }

  // ── Instrument Portfolio Types ─────────────────────────────────────

  /// <summary>
  /// Saves an instrument portfolio type (insert or update).
  /// </summary>
  /// <param name="instrumentPortfolioType">The instrument portfolio type to save.</param>
  /// <returns>The saved instrument portfolio type.</returns>
  [HttpPost("instrument-portfolio-type")]
  [RequireRole(MaintenanceRoles.InstrumentPortfolioTypes.Edit)]
  public Task<InstrumentPortfolioTypeLookup?> SaveInstrumentPortfolioType(
      [FromBody] InstrumentPortfolioType instrumentPortfolioType)
  {
    return this.maintenanceCommandService.SaveInstrumentPortfolioTypeAsync(instrumentPortfolioType);
  }

  /// <summary>
  /// Deletes an instrument portfolio type.
  /// </summary>
  /// <param name="instrumentPortfolioTypeId">The instrument portfolio type ID.</param>
  [HttpDelete("instrument-portfolio-type/{instrumentPortfolioTypeId}")]
  [RequireRole(MaintenanceRoles.InstrumentPortfolioTypes.Delete)]
  public Task DeleteInstrumentPortfolioType([FromRoute] int instrumentPortfolioTypeId)
  {
    return this.maintenanceCommandService.DeleteInstrumentPortfolioTypeAsync(instrumentPortfolioTypeId);
  }

  // ── Model Portfolio Instruments ────────────────────────────────────

  /// <summary>
  /// Saves a model portfolio instrument (insert or update).
  /// </summary>
  /// <param name="modelPortfolioInstrument">The model portfolio instrument to save.</param>
  /// <returns>The saved model portfolio instrument.</returns>
  [HttpPost("model-portfolio-instrument")]
  [RequireRole(MaintenanceRoles.ModelPortfolioInstruments.Edit)]
  public Task<ModelPortfolioInstrumentLookup?> SaveModelPortfolioInstrument(
      [FromBody] ModelPortfolioInstrument modelPortfolioInstrument)
  {
    return this.maintenanceCommandService.SaveModelPortfolioInstrumentAsync(modelPortfolioInstrument);
  }

  /// <summary>
  /// Deletes a model portfolio instrument.
  /// </summary>
  /// <param name="modelPortfolioInstrumentId">The model portfolio instrument ID.</param>
  [HttpDelete("model-portfolio-instrument/{modelPortfolioInstrumentId}")]
  [RequireRole(MaintenanceRoles.ModelPortfolioInstruments.Delete)]
  public Task DeleteModelPortfolioInstrument([FromRoute] int modelPortfolioInstrumentId)
  {
    return this.maintenanceCommandService.DeleteModelPortfolioInstrumentAsync(modelPortfolioInstrumentId);
  }

  // ── Market Prices ──────────────────────────────────────────────────

  /// <summary>
  /// Saves a market price (insert or update).
  /// </summary>
  /// <param name="marketPrice">The market price to save.</param>
  /// <returns>The saved market price lookup.</returns>
  [HttpPost("market-price")]
  [RequireRole(MaintenanceRoles.MarketPrices.Edit)]
  public Task<MarketPriceLookup?> SaveMarketPrice([FromBody] MarketPrice marketPrice)
  {
    return this.maintenanceCommandService.SaveMarketPriceAsync(marketPrice);
  }

  /// <summary>
  /// Deletes a market price.
  /// </summary>
  /// <param name="marketPriceId">The market price ID.</param>
  [HttpDelete("market-price/{marketPriceId}")]
  [RequireRole(MaintenanceRoles.MarketPrices.Delete)]
  public Task DeleteMarketPrice([FromRoute] int marketPriceId)
  {
    return this.maintenanceCommandService.DeleteMarketPriceAsync(marketPriceId);
  }

  // ── Investor Types ─────────────────────────────────────────────────

  /// <summary>
  /// Saves an investor type (insert or update).
  /// </summary>
  /// <param name="investorType">The investor type to save.</param>
  /// <returns>The saved investor type lookup.</returns>
  [HttpPost("investor-type")]
  [RequireRole(MaintenanceRoles.InvestorTypes.Edit)]
  public Task<InvestorTypeLookup?> SaveInvestorType([FromBody] InvestorType investorType)
  {
    return this.maintenanceCommandService.SaveInvestorTypeAsync(investorType);
  }

  /// <summary>
  /// Deletes an investor type.
  /// </summary>
  /// <param name="investorTypeId">The investor type ID.</param>
  [HttpDelete("investor-type/{investorTypeId}")]
  [RequireRole(MaintenanceRoles.InvestorTypes.Delete)]
  public Task DeleteInvestorType([FromRoute] int investorTypeId)
  {
    return this.maintenanceCommandService.DeleteInvestorTypeAsync(investorTypeId);
  }

  // ── Investor Statuses ──────────────────────────────────────────────

  /// <summary>
  /// Saves an investor status (insert or update).
  /// </summary>
  /// <param name="investorStatus">The investor status to save.</param>
  /// <returns>The saved investor status lookup.</returns>
  [HttpPost("investor-status")]
  [RequireRole(MaintenanceRoles.InvestorStatuses.Edit)]
  public Task<InvestorStatusLookup?> SaveInvestorStatus([FromBody] InvestorStatus investorStatus)
  {
    return this.maintenanceCommandService.SaveInvestorStatusAsync(investorStatus);
  }

  /// <summary>
  /// Deletes an investor status.
  /// </summary>
  /// <param name="investorStatusId">The investor status ID.</param>
  [HttpDelete("investor-status/{investorStatusId}")]
  [RequireRole(MaintenanceRoles.InvestorStatuses.Delete)]
  public Task DeleteInvestorStatus([FromRoute] int investorStatusId)
  {
    return this.maintenanceCommandService.DeleteInvestorStatusAsync(investorStatusId);
  }

  // ── Investor Sources ───────────────────────────────────────────────

  /// <summary>
  /// Saves an investor source (insert or update).
  /// </summary>
  /// <param name="investorSource">The investor source to save.</param>
  /// <returns>The saved investor source lookup.</returns>
  [HttpPost("investor-source")]
  [RequireRole(MaintenanceRoles.InvestorSources.Edit)]
  public Task<InvestorSourceLookup?> SaveInvestorSource([FromBody] InvestorSource investorSource)
  {
    return this.maintenanceCommandService.SaveInvestorSourceAsync(investorSource);
  }

  /// <summary>
  /// Deletes an investor source.
  /// </summary>
  /// <param name="investorSourceId">The investor source ID.</param>
  [HttpDelete("investor-source/{investorSourceId}")]
  [RequireRole(MaintenanceRoles.InvestorSources.Delete)]
  public Task DeleteInvestorSource([FromRoute] int investorSourceId)
  {
    return this.maintenanceCommandService.DeleteInvestorSourceAsync(investorSourceId);
  }

  // ── Investor FICA Statuses ─────────────────────────────────────────

  /// <summary>
  /// Saves an investor FICA status (insert or update).
  /// </summary>
  /// <param name="investorFicaStatus">The investor FICA status to save.</param>
  /// <returns>The saved investor FICA status lookup.</returns>
  [HttpPost("investor-fica-status")]
  [RequireRole(MaintenanceRoles.InvestorFicaStatuses.Edit)]
  public Task<InvestorFicaStatusLookup?> SaveInvestorFicaStatus([FromBody] InvestorFicaStatus investorFicaStatus)
  {
    return this.maintenanceCommandService.SaveInvestorFicaStatusAsync(investorFicaStatus);
  }

  /// <summary>
  /// Deletes an investor FICA status.
  /// </summary>
  /// <param name="investorFicaStatusId">The investor FICA status ID.</param>
  [HttpDelete("investor-fica-status/{investorFicaStatusId}")]
  [RequireRole(MaintenanceRoles.InvestorFicaStatuses.Delete)]
  public Task DeleteInvestorFicaStatus([FromRoute] int investorFicaStatusId)
  {
    return this.maintenanceCommandService.DeleteInvestorFicaStatusAsync(investorFicaStatusId);
  }

  // ── Investor History Statuses ──────────────────────────────────────

  /// <summary>
  /// Saves an investor history status (insert or update).
  /// </summary>
  /// <param name="investorHistoryStatus">The investor history status to save.</param>
  /// <returns>The saved investor history status lookup.</returns>
  [HttpPost("investor-history-status")]
  [RequireRole(MaintenanceRoles.InvestorHistoryStatuses.Edit)]
  public Task<InvestorHistoryStatusLookup?> SaveInvestorHistoryStatus([FromBody] InvestorHistoryStatus investorHistoryStatus)
  {
    return this.maintenanceCommandService.SaveInvestorHistoryStatusAsync(investorHistoryStatus);
  }

  /// <summary>
  /// Deletes an investor history status.
  /// </summary>
  /// <param name="investorHistoryStatusId">The investor history status ID.</param>
  [HttpDelete("investor-history-status/{investorHistoryStatusId}")]
  [RequireRole(MaintenanceRoles.InvestorHistoryStatuses.Delete)]
  public Task DeleteInvestorHistoryStatus([FromRoute] int investorHistoryStatusId)
  {
    return this.maintenanceCommandService.DeleteInvestorHistoryStatusAsync(investorHistoryStatusId);
  }

  // ── Investable Types ───────────────────────────────────────────────

  /// <summary>
  /// Saves an investable type (insert or update).
  /// </summary>
  /// <param name="investableType">The investable type to save.</param>
  /// <returns>The saved investable type lookup.</returns>
  [HttpPost("investable-type")]
  [RequireRole(MaintenanceRoles.InvestableTypes.Edit)]
  public Task<InvestableTypeLookup?> SaveInvestableType([FromBody] InvestableType investableType)
  {
    return this.maintenanceCommandService.SaveInvestableTypeAsync(investableType);
  }

  /// <summary>
  /// Deletes an investable type.
  /// </summary>
  /// <param name="investableTypeId">The investable type ID.</param>
  [HttpDelete("investable-type/{investableTypeId}")]
  [RequireRole(MaintenanceRoles.InvestableTypes.Delete)]
  public Task DeleteInvestableType([FromRoute] int investableTypeId)
  {
    return this.maintenanceCommandService.DeleteInvestableTypeAsync(investableTypeId);
  }

  // ── Portfolio Types ────────────────────────────────────────────────

  /// <summary>
  /// Saves a portfolio type (insert or update).
  /// </summary>
  /// <param name="portfolioType">The portfolio type to save.</param>
  /// <returns>The saved portfolio type lookup.</returns>
  [HttpPost("portfolio-type")]
  [RequireRole(MaintenanceRoles.PortfolioTypes.Edit)]
  public Task<PortfolioTypeLookup?> SavePortfolioType([FromBody] PortfolioType portfolioType)
  {
    return this.maintenanceCommandService.SavePortfolioTypeAsync(portfolioType);
  }

  /// <summary>
  /// Deletes a portfolio type.
  /// </summary>
  /// <param name="portfolioTypeId">The portfolio type ID.</param>
  [HttpDelete("portfolio-type/{portfolioTypeId}")]
  [RequireRole(MaintenanceRoles.PortfolioTypes.Delete)]
  public Task DeletePortfolioType([FromRoute] int portfolioTypeId)
  {
    return this.maintenanceCommandService.DeletePortfolioTypeAsync(portfolioTypeId);
  }

  // ── Trade Types ────────────────────────────────────────────────────

  /// <summary>
  /// Saves a trade type (insert or update).
  /// </summary>
  /// <param name="tradeType">The trade type to save.</param>
  /// <returns>The saved trade type lookup.</returns>
  [HttpPost("trade-type")]
  [RequireRole(MaintenanceRoles.TradeTypes.Edit)]
  public Task<TradeTypeLookup?> SaveTradeType([FromBody] TradeType tradeType)
  {
    return this.maintenanceCommandService.SaveTradeTypeAsync(tradeType);
  }

  /// <summary>
  /// Deletes a trade type.
  /// </summary>
  /// <param name="tradeTypeId">The trade type ID.</param>
  [HttpDelete("trade-type/{tradeTypeId}")]
  [RequireRole(MaintenanceRoles.TradeTypes.Delete)]
  public Task DeleteTradeType([FromRoute] int tradeTypeId)
  {
    return this.maintenanceCommandService.DeleteTradeTypeAsync(tradeTypeId);
  }

  // ── Payment Methods ────────────────────────────────────────────────

  /// <summary>
  /// Saves a payment method (insert or update).
  /// </summary>
  /// <param name="paymentMethod">The payment method to save.</param>
  /// <returns>The saved payment method lookup.</returns>
  [HttpPost("payment-method")]
  [RequireRole(MaintenanceRoles.PaymentMethods.Edit)]
  public Task<PaymentMethodLookup?> SavePaymentMethod([FromBody] PaymentMethod paymentMethod)
  {
    return this.maintenanceCommandService.SavePaymentMethodAsync(paymentMethod);
  }

  /// <summary>
  /// Deletes a payment method.
  /// </summary>
  /// <param name="paymentMethodId">The payment method ID.</param>
  [HttpDelete("payment-method/{paymentMethodId}")]
  [RequireRole(MaintenanceRoles.PaymentMethods.Delete)]
  public Task DeletePaymentMethod([FromRoute] int paymentMethodId)
  {
    return this.maintenanceCommandService.DeletePaymentMethodAsync(paymentMethodId);
  }

  // ── Source of Funds ────────────────────────────────────────────────

  /// <summary>
  /// Saves a source of funds (insert or update).
  /// </summary>
  /// <param name="sourceOfFunds">The source of funds to save.</param>
  /// <returns>The saved source of funds lookup.</returns>
  [HttpPost("source-of-funds")]
  [RequireRole(MaintenanceRoles.SourceOfFunds.Edit)]
  public Task<SourceOfFundsLookup?> SaveSourceOfFunds([FromBody] SourceOfFunds sourceOfFunds)
  {
    return this.maintenanceCommandService.SaveSourceOfFundsAsync(sourceOfFunds);
  }

  /// <summary>
  /// Deletes a source of funds.
  /// </summary>
  /// <param name="sourceOfFundsId">The source of funds ID.</param>
  [HttpDelete("source-of-funds/{sourceOfFundsId}")]
  [RequireRole(MaintenanceRoles.SourceOfFunds.Delete)]
  public Task DeleteSourceOfFunds([FromRoute] int sourceOfFundsId)
  {
    return this.maintenanceCommandService.DeleteSourceOfFundsAsync(sourceOfFundsId);
  }

  // ── Income Treatments ──────────────────────────────────────────────

  /// <summary>
  /// Saves an income treatment (insert or update).
  /// </summary>
  /// <param name="incomeTreatment">The income treatment to save.</param>
  /// <returns>The saved income treatment lookup.</returns>
  [HttpPost("income-treatment")]
  [RequireRole(MaintenanceRoles.IncomeTreatments.Edit)]
  public Task<IncomeTreatmentLookup?> SaveIncomeTreatment([FromBody] IncomeTreatment incomeTreatment)
  {
    return this.maintenanceCommandService.SaveIncomeTreatmentAsync(incomeTreatment);
  }

  /// <summary>
  /// Deletes an income treatment.
  /// </summary>
  /// <param name="incomeTreatmentId">The income treatment ID.</param>
  [HttpDelete("income-treatment/{incomeTreatmentId}")]
  [RequireRole(MaintenanceRoles.IncomeTreatments.Delete)]
  public Task DeleteIncomeTreatment([FromRoute] int incomeTreatmentId)
  {
    return this.maintenanceCommandService.DeleteIncomeTreatmentAsync(incomeTreatmentId);
  }

  // ── Countries ──────────────────────────────────────────────────────

  /// <summary>
  /// Saves a country (insert or update).
  /// </summary>
  /// <param name="country">The country to save.</param>
  /// <returns>The saved country lookup.</returns>
  [HttpPost("country")]
  [RequireRole(MaintenanceRoles.Countries.Edit)]
  public Task<CountryLookup?> SaveCountry([FromBody] Country country)
  {
    return this.maintenanceCommandService.SaveCountryAsync(country);
  }

  /// <summary>
  /// Deletes a country.
  /// </summary>
  /// <param name="countryId">The country ID.</param>
  [HttpDelete("country/{countryId}")]
  [RequireRole(MaintenanceRoles.Countries.Delete)]
  public Task DeleteCountry([FromRoute] int countryId)
  {
    return this.maintenanceCommandService.DeleteCountryAsync(countryId);
  }

  // ── Provinces ──────────────────────────────────────────────────────

  /// <summary>
  /// Saves a province (insert or update).
  /// </summary>
  /// <param name="province">The province to save.</param>
  /// <returns>The saved province lookup.</returns>
  [HttpPost("province")]
  [RequireRole(MaintenanceRoles.Provinces.Edit)]
  public Task<ProvinceLookup?> SaveProvince([FromBody] Province province)
  {
    return this.maintenanceCommandService.SaveProvinceAsync(province);
  }

  /// <summary>
  /// Deletes a province.
  /// </summary>
  /// <param name="provinceId">The province ID.</param>
  [HttpDelete("province/{provinceId}")]
  [RequireRole(MaintenanceRoles.Provinces.Delete)]
  public Task DeleteProvince([FromRoute] int provinceId)
  {
    return this.maintenanceCommandService.DeleteProvinceAsync(provinceId);
  }

  // ── Regions ────────────────────────────────────────────────────────

  /// <summary>
  /// Saves a region (insert or update).
  /// </summary>
  /// <param name="region">The region to save.</param>
  /// <returns>The saved region lookup.</returns>
  [HttpPost("region")]
  [RequireRole(MaintenanceRoles.Regions.Edit)]
  public Task<RegionLookup?> SaveRegion([FromBody] Region region)
  {
    return this.maintenanceCommandService.SaveRegionAsync(region);
  }

  /// <summary>
  /// Deletes a region.
  /// </summary>
  /// <param name="regionId">The region ID.</param>
  [HttpDelete("region/{regionId}")]
  [RequireRole(MaintenanceRoles.Regions.Delete)]
  public Task DeleteRegion([FromRoute] int regionId)
  {
    return this.maintenanceCommandService.DeleteRegionAsync(regionId);
  }

  // ── Languages ──────────────────────────────────────────────────────

  /// <summary>
  /// Saves a language (insert or update).
  /// </summary>
  /// <param name="language">The language to save.</param>
  /// <returns>The saved language lookup.</returns>
  [HttpPost("language")]
  [RequireRole(MaintenanceRoles.Languages.Edit)]
  public Task<LanguageLookup?> SaveLanguage([FromBody] Language language)
  {
    return this.maintenanceCommandService.SaveLanguageAsync(language);
  }

  /// <summary>
  /// Deletes a language.
  /// </summary>
  /// <param name="languageId">The language ID.</param>
  [HttpDelete("language/{languageId}")]
  [RequireRole(MaintenanceRoles.Languages.Delete)]
  public Task DeleteLanguage([FromRoute] int languageId)
  {
    return this.maintenanceCommandService.DeleteLanguageAsync(languageId);
  }

  // ── Strategies ─────────────────────────────────────────────────────

  /// <summary>
  /// Saves a strategy (insert or update).
  /// </summary>
  /// <param name="strategy">The strategy to save.</param>
  /// <returns>The saved strategy lookup.</returns>
  [HttpPost("strategy")]
  [RequireRole(MaintenanceRoles.Strategies.Edit)]
  public Task<StrategyLookup?> SaveStrategy([FromBody] Strategy strategy)
  {
    return this.maintenanceCommandService.SaveStrategyAsync(strategy);
  }

  /// <summary>
  /// Deletes a strategy.
  /// </summary>
  /// <param name="strategyId">The strategy ID.</param>
  [HttpDelete("strategy/{strategyId}")]
  [RequireRole(MaintenanceRoles.Strategies.Delete)]
  public Task DeleteStrategy([FromRoute] int strategyId)
  {
    return this.maintenanceCommandService.DeleteStrategyAsync(strategyId);
  }

  // ── Communication Types ────────────────────────────────────────────

  /// <summary>
  /// Saves a communication type (insert or update).
  /// </summary>
  /// <param name="communicationType">The communication type to save.</param>
  /// <returns>The saved communication type lookup.</returns>
  [HttpPost("communication-type")]
  [RequireRole(MaintenanceRoles.CommunicationTypes.Edit)]
  public Task<CommunicationTypeLookup?> SaveCommunicationType([FromBody] CommunicationType communicationType)
  {
    return this.maintenanceCommandService.SaveCommunicationTypeAsync(communicationType);
  }

  /// <summary>
  /// Deletes a communication type.
  /// </summary>
  /// <param name="communicationTypeId">The communication type ID.</param>
  [HttpDelete("communication-type/{communicationTypeId}")]
  [RequireRole(MaintenanceRoles.CommunicationTypes.Delete)]
  public Task DeleteCommunicationType([FromRoute] int communicationTypeId)
  {
    return this.maintenanceCommandService.DeleteCommunicationTypeAsync(communicationTypeId);
  }

  // ── Communication Preference Types ─────────────────────────────────

  /// <summary>
  /// Saves a communication preference type (insert or update).
  /// </summary>
  /// <param name="communicationPreferenceType">The communication preference type to save.</param>
  /// <returns>The saved communication preference type lookup.</returns>
  [HttpPost("communication-preference-type")]
  [RequireRole(MaintenanceRoles.CommunicationPreferenceTypes.Edit)]
  public Task<CommunicationPreferenceTypeLookup?> SaveCommunicationPreferenceType([FromBody] CommunicationPreferenceType communicationPreferenceType)
  {
    return this.maintenanceCommandService.SaveCommunicationPreferenceTypeAsync(communicationPreferenceType);
  }

  /// <summary>
  /// Deletes a communication preference type.
  /// </summary>
  /// <param name="communicationPreferenceTypeId">The communication preference type ID.</param>
  [HttpDelete("communication-preference-type/{communicationPreferenceTypeId}")]
  [RequireRole(MaintenanceRoles.CommunicationPreferenceTypes.Delete)]
  public Task DeleteCommunicationPreferenceType([FromRoute] int communicationPreferenceTypeId)
  {
    return this.maintenanceCommandService.DeleteCommunicationPreferenceTypeAsync(communicationPreferenceTypeId);
  }

  // ── Allowed Communication Preference Types ─────────────────────────

  /// <summary>
  /// Saves an allowed communication preference type (insert or update).
  /// </summary>
  /// <param name="entity">The allowed communication preference type to save.</param>
  /// <returns>The saved allowed communication preference type lookup.</returns>
  [HttpPost("allowed-communication-preference-type")]
  [RequireRole(MaintenanceRoles.AllowedCommunicationPreferenceTypes.Edit)]
  public Task<AllowedCommunicationPreferenceTypeLookup?> SaveAllowedCommunicationPreferenceType([FromBody] AllowedCommunicationPreferenceType entity)
  {
    return this.maintenanceCommandService.SaveAllowedCommunicationPreferenceTypeAsync(entity);
  }

  /// <summary>
  /// Deletes an allowed communication preference type.
  /// </summary>
  /// <param name="allowedCommunicationPreferenceTypeId">The allowed communication preference type ID.</param>
  [HttpDelete("allowed-communication-preference-type/{allowedCommunicationPreferenceTypeId}")]
  [RequireRole(MaintenanceRoles.AllowedCommunicationPreferenceTypes.Delete)]
  public Task DeleteAllowedCommunicationPreferenceType([FromRoute] int allowedCommunicationPreferenceTypeId)
  {
    return this.maintenanceCommandService.DeleteAllowedCommunicationPreferenceTypeAsync(allowedCommunicationPreferenceTypeId);
  }

  // ── Document Types ─────────────────────────────────────────────────

  /// <summary>
  /// Saves a document type (insert or update).
  /// </summary>
  /// <param name="documentType">The document type to save.</param>
  /// <returns>The saved document type lookup.</returns>
  [HttpPost("document-type")]
  [RequireRole(MaintenanceRoles.DocumentTypes.Edit)]
  public Task<DocumentTypeLookup?> SaveDocumentType([FromBody] DocumentType documentType)
  {
    return this.maintenanceCommandService.SaveDocumentTypeAsync(documentType);
  }

  /// <summary>
  /// Deletes a document type.
  /// </summary>
  /// <param name="documentTypeId">The document type ID.</param>
  [HttpDelete("document-type/{documentTypeId}")]
  [RequireRole(MaintenanceRoles.DocumentTypes.Delete)]
  public Task DeleteDocumentType([FromRoute] int documentTypeId)
  {
    return this.maintenanceCommandService.DeleteDocumentTypeAsync(documentTypeId);
  }

  // ── Document Rejection Reasons ─────────────────────────────────────

  /// <summary>
  /// Saves a document rejection reason (insert or update).
  /// </summary>
  /// <param name="reason">The document rejection reason to save.</param>
  /// <returns>The saved document rejection reason lookup.</returns>
  [HttpPost("document-rejection-reason")]
  [RequireRole(MaintenanceRoles.DocumentRejectionReasons.Edit)]
  public Task<DocumentRejectionReasonLookup?> SaveDocumentRejectionReason([FromBody] DocumentRejectionReason reason)
  {
    return this.maintenanceCommandService.SaveDocumentRejectionReasonAsync(reason);
  }

  /// <summary>
  /// Deletes a document rejection reason.
  /// </summary>
  /// <param name="documentRejectionReasonId">The document rejection reason ID.</param>
  [HttpDelete("document-rejection-reason/{documentRejectionReasonId}")]
  [RequireRole(MaintenanceRoles.DocumentRejectionReasons.Delete)]
  public Task DeleteDocumentRejectionReason([FromRoute] int documentRejectionReasonId)
  {
    return this.maintenanceCommandService.DeleteDocumentRejectionReasonAsync(documentRejectionReasonId);
  }

  // ── Documents ──────────────────────────────────────────────────────

  /// <summary>
  /// Saves a document (insert or update).
  /// </summary>
  /// <param name="document">The document to save.</param>
  /// <returns>The saved document.</returns>
  [HttpPost("document")]
  [RequireRole(MaintenanceRoles.Documents.Edit)]
  public Task<DocumentLookup?> SaveDocument([FromBody] Document document)
  {
    return this.maintenanceCommandService.SaveDocumentAsync(document);
  }

  /// <summary>
  /// Deletes a document.
  /// </summary>
  /// <param name="documentId">The document ID.</param>
  [HttpDelete("document/{documentId}")]
  [RequireRole(MaintenanceRoles.Documents.Delete)]
  public Task DeleteDocument([FromRoute] int documentId)
  {
    return this.maintenanceCommandService.DeleteDocumentAsync(documentId);
  }

  // ── Document Locks ─────────────────────────────────────────────────

  /// <summary>
  /// Saves a document lock (insert or update).
  /// </summary>
  /// <param name="documentLock">The document lock to save.</param>
  /// <returns>The saved document lock.</returns>
  [HttpPost("document-lock")]
  [RequireRole(MaintenanceRoles.DocumentLocks.Edit)]
  public Task<DocumentLockLookup?> SaveDocumentLock([FromBody] DocumentLock documentLock)
  {
    return this.maintenanceCommandService.SaveDocumentLockAsync(documentLock);
  }

  /// <summary>
  /// Deletes a document lock.
  /// </summary>
  /// <param name="documentLockId">The document lock ID.</param>
  [HttpDelete("document-lock/{documentLockId}")]
  [RequireRole(MaintenanceRoles.DocumentLocks.Delete)]
  public Task DeleteDocumentLock([FromRoute] int documentLockId)
  {
    return this.maintenanceCommandService.DeleteDocumentLockAsync(documentLockId);
  }

  // ── Maintenance Doc Types ──────────────────────────────────────────

  /// <summary>
  /// Saves a maintenance doc type (insert or update).
  /// </summary>
  /// <param name="docType">The maintenance doc type to save.</param>
  /// <returns>The saved maintenance doc type lookup.</returns>
  [HttpPost("maintenance-doc-type")]
  [RequireRole(MaintenanceRoles.MaintenanceDocTypes.Edit)]
  public Task<MaintenanceDocTypeLookup?> SaveMaintenanceDocType([FromBody] MaintenanceDocType docType)
  {
    return this.maintenanceCommandService.SaveMaintenanceDocTypeAsync(docType);
  }

  /// <summary>
  /// Deletes a maintenance doc type.
  /// </summary>
  /// <param name="maintenanceDocTypeId">The maintenance doc type ID.</param>
  [HttpDelete("maintenance-doc-type/{maintenanceDocTypeId}")]
  [RequireRole(MaintenanceRoles.MaintenanceDocTypes.Delete)]
  public Task DeleteMaintenanceDocType([FromRoute] int maintenanceDocTypeId)
  {
    return this.maintenanceCommandService.DeleteMaintenanceDocTypeAsync(maintenanceDocTypeId);
  }

  // ── Maintenance Documents ──────────────────────────────────────────

  /// <summary>
  /// Saves a maintenance document (insert or update).
  /// </summary>
  /// <param name="document">The maintenance document to save.</param>
  /// <returns>The saved maintenance document lookup.</returns>
  [HttpPost("maintenance-document")]
  [RequireRole(MaintenanceRoles.MaintenanceDocuments.Edit)]
  public Task<MaintenanceDocumentLookup?> SaveMaintenanceDocument([FromBody] MaintenanceDocument document)
  {
    return this.maintenanceCommandService.SaveMaintenanceDocumentAsync(document);
  }

  /// <summary>
  /// Deletes a maintenance document.
  /// </summary>
  /// <param name="maintenanceDocumentId">The maintenance document ID.</param>
  [HttpDelete("maintenance-document/{maintenanceDocumentId}")]
  [RequireRole(MaintenanceRoles.MaintenanceDocuments.Delete)]
  public Task DeleteMaintenanceDocument([FromRoute] int maintenanceDocumentId)
  {
    return this.maintenanceCommandService.DeleteMaintenanceDocumentAsync(maintenanceDocumentId);
  }

  // ── FAQs ───────────────────────────────────────────────────────────

  /// <summary>
  /// Saves a FAQ (insert or update).
  /// </summary>
  /// <param name="faq">The FAQ to save.</param>
  /// <returns>The saved FAQ lookup.</returns>
  [HttpPost("faq")]
  [RequireRole(MaintenanceRoles.FAQs.Edit)]
  public Task<FaqLookup?> SaveFaq([FromBody] FAQ faq)
  {
    return this.maintenanceCommandService.SaveFaqAsync(faq);
  }

  /// <summary>
  /// Deletes a FAQ.
  /// </summary>
  /// <param name="faqId">The FAQ ID.</param>
  [HttpDelete("faq/{faqId}")]
  [RequireRole(MaintenanceRoles.FAQs.Delete)]
  public Task DeleteFaq([FromRoute] int faqId)
  {
    return this.maintenanceCommandService.DeleteFaqAsync(faqId);
  }

  // ── Call Types ─────────────────────────────────────────────────────

  /// <summary>
  /// Saves a call type (insert or update).
  /// </summary>
  /// <param name="callType">The call type to save.</param>
  /// <returns>The saved call type lookup.</returns>
  [HttpPost("call-type")]
  [RequireRole(MaintenanceRoles.CallTypes.Edit)]
  public Task<CallTypeLookup?> SaveCallType([FromBody] CallType callType)
  {
    return this.maintenanceCommandService.SaveCallTypeAsync(callType);
  }

  /// <summary>
  /// Deletes a call type.
  /// </summary>
  /// <param name="callTypeId">The call type ID.</param>
  [HttpDelete("call-type/{callTypeId}")]
  [RequireRole(MaintenanceRoles.CallTypes.Delete)]
  public Task DeleteCallType([FromRoute] int callTypeId)
  {
    return this.maintenanceCommandService.DeleteCallTypeAsync(callTypeId);
  }

  // ── Debit Order Frequencies ────────────────────────────────────────

  /// <summary>
  /// Saves a debit order frequency (insert or update).
  /// </summary>
  /// <param name="debitOrderFrequency">The debit order frequency to save.</param>
  /// <returns>The saved debit order frequency lookup.</returns>
  [HttpPost("debit-order-frequency")]
  [RequireRole(MaintenanceRoles.DebitOrderFrequencies.Edit)]
  public Task<DebitOrderFrequencyLookup?> SaveDebitOrderFrequency([FromBody] DebitOrderFrequency debitOrderFrequency)
  {
    return this.maintenanceCommandService.SaveDebitOrderFrequencyAsync(debitOrderFrequency);
  }

  /// <summary>
  /// Deletes a debit order frequency.
  /// </summary>
  /// <param name="debitOrderFrequencyId">The debit order frequency ID.</param>
  [HttpDelete("debit-order-frequency/{debitOrderFrequencyId}")]
  [RequireRole(MaintenanceRoles.DebitOrderFrequencies.Delete)]
  public Task DeleteDebitOrderFrequency([FromRoute] int debitOrderFrequencyId)
  {
    return this.maintenanceCommandService.DeleteDebitOrderFrequencyAsync(debitOrderFrequencyId);
  }
}
