namespace EtfSA.Maintenance.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Service for maintenance query operations.
/// </summary>
public class MaintenanceQueryService(
  MaintenanceDbContext maintenanceDbContext,
  ISystemSettingsQueryService systemSettingsQueryService
) : IMaintenanceQueryService
{
  private readonly MaintenanceDbContext maintenanceDbContext = maintenanceDbContext;
  private readonly ISystemSettingsQueryService systemSettingsQueryService = systemSettingsQueryService;

  // ── Banks ──────────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<Bank?> GetBankAsync(int bankId)
  {
    return await this.maintenanceDbContext.Banks
      .AsNoTracking()
      .FirstOrDefaultAsync(b => b.BankId == bankId)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<BankLookup>> GetBankLookupsAsync()
  {
    return await this.maintenanceDbContext.Banks
      .AsNoTracking()
      .OrderBy(b => b.BankName)
      .Select(b => new BankLookup(b))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<PageResult<BankLookup>> GetBankLookupsPagedAsync(
    PageRequest<BankCriteria> pageRequest)
  {
    var query = this.maintenanceDbContext.Banks
      .AsNoTracking()
      .Where(pageRequest.Criteria.MatchesCriteria())
      .OrderBy(b => b.BankName)
      .Select(b => new BankLookup(b));

    return await query.ToPageAsync(pageRequest).ConfigureAwait(false);
  }

  // ── Bank Account Types ─────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<BankAccountTypeLookup>> GetBankAccountTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.BankAccountTypes
      .AsNoTracking()
      .OrderBy(b => b.BankAccountTypeName)
      .Select(b => new BankAccountTypeLookup(b))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Bank Branches ──────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<BankBranchLookup>> GetBankBranchLookupsAsync(int? bankId = null)
  {
    var query = this.maintenanceDbContext.BankBranches
      .AsNoTracking()
      .Include(b => b.Bank)
      .AsQueryable();

    if (bankId.HasValue)
    {
      query = query.Where(b => b.BankId == bankId.Value);
    }

    return await query
      .OrderBy(b => b.BranchCode)
      .Select(b => new BankBranchLookup(b))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Instruments ────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<Instrument?> GetInstrumentAsync(int instrumentId)
  {
    return await this.maintenanceDbContext.Instruments
      .AsNoTracking()
      .Include(i => i.AssetClass)
      .FirstOrDefaultAsync(i => i.InstrumentId == instrumentId)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InstrumentLookup>> GetInstrumentLookupsAsync()
  {
    return await this.maintenanceDbContext.Instruments
      .AsNoTracking()
      .Include(i => i.AssetClass)
      .OrderBy(i => i.InstrumentCode)
      .Select(i => new InstrumentLookup(i))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<PageResult<InstrumentLookup>> GetInstrumentLookupsPagedAsync(
    PageRequest<InstrumentCriteria> pageRequest)
  {
    var query = this.maintenanceDbContext.Instruments
      .AsNoTracking()
      .Include(i => i.AssetClass)
      .Where(pageRequest.Criteria.MatchesCriteria())
      .OrderBy(i => i.InstrumentCode)
      .Select(i => new InstrumentLookup(i));

    return await query.ToPageAsync(pageRequest).ConfigureAwait(false);
  }

  // ── Asset Classes ──────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<AssetClass?> GetAssetClassAsync(int assetClassId)
  {
    return await this.maintenanceDbContext.AssetClasses
      .AsNoTracking()
      .FirstOrDefaultAsync(a => a.AssetClassId == assetClassId)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<AssetClassLookup>> GetAssetClassLookupsAsync()
  {
    return await this.maintenanceDbContext.AssetClasses
      .AsNoTracking()
      .Where(a => a.IsActive)
      .OrderBy(a => a.AssetClassName)
      .Select(a => new AssetClassLookup(a))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Instrument Types ───────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InstrumentTypeLookup>> GetInstrumentTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.InstrumentTypes
      .AsNoTracking()
      .OrderBy(t => t.InstrumentTypeName)
      .Select(t => new InstrumentTypeLookup(t))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Instrument Providers ───────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InstrumentProviderLookup>> GetInstrumentProviderLookupsAsync(
    bool activeOnly = true)
  {
    var query = this.maintenanceDbContext.InstrumentProviders.AsNoTracking();

    if (activeOnly)
    {
      query = query.Where(p => p.IsActive);
    }

    return await query
      .OrderBy(p => p.InstrumentProviderName)
      .Select(p => new InstrumentProviderLookup(p))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Instrument Risk Ratings ────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InstrumentRiskRatingLookup>> GetInstrumentRiskRatingLookupsAsync()
  {
    return await this.maintenanceDbContext.InstrumentRiskRatings
      .AsNoTracking()
      .OrderBy(r => r.RiskRating)
      .Select(r => new InstrumentRiskRatingLookup(r))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Instrument Portfolio Types ─────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InstrumentPortfolioTypeLookup>> GetInstrumentPortfolioTypeLookupsAsync(
    int? instrumentId = null)
  {
    var query = this.maintenanceDbContext.InstrumentPortfolioTypes
      .AsNoTracking()
      .Include(ipt => ipt.Instrument)
      .Include(ipt => ipt.PortfolioType)
      .AsQueryable();

    if (instrumentId.HasValue)
    {
      query = query.Where(ipt => ipt.InstrumentId == instrumentId.Value);
    }

    return await query
      .OrderBy(ipt => ipt.InstrumentId)
      .Select(ipt => new InstrumentPortfolioTypeLookup(ipt))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Model Portfolio Instruments ────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<ModelPortfolioInstrumentLookup>> GetModelPortfolioInstrumentLookupsAsync()
  {
    return await this.maintenanceDbContext.ModelPortfolioInstruments
      .AsNoTracking()
      .Include(mpi => mpi.Instrument)
      .OrderBy(mpi => mpi.InstrumentCode)
      .Select(mpi => new ModelPortfolioInstrumentLookup(mpi))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Market Prices ──────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<MarketPriceLookup>> GetMarketPriceLookupsAsync(
    int? instrumentId = null)
  {
    var query = this.maintenanceDbContext.MarketPrices
      .AsNoTracking()
      .Include(mp => mp.Instrument)
      .AsQueryable();

    if (instrumentId.HasValue)
    {
      query = query.Where(mp => mp.InstrumentId == instrumentId.Value);
    }

    return await query
      .OrderByDescending(mp => mp.PriceDate)
      .Select(mp => new MarketPriceLookup(mp))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Investor Types ─────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InvestorTypeLookup>> GetInvestorTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.InvestorTypes
      .AsNoTracking()
      .OrderBy(t => t.InvestorTypeName)
      .Select(t => new InvestorTypeLookup(t))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Investor Statuses ──────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InvestorStatusLookup>> GetInvestorStatusLookupsAsync()
  {
    return await this.maintenanceDbContext.InvestorStatuses
      .AsNoTracking()
      .OrderBy(s => s.InvestorStatusName)
      .Select(s => new InvestorStatusLookup(s))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Investor Sources ───────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InvestorSourceLookup>> GetInvestorSourceLookupsAsync()
  {
    return await this.maintenanceDbContext.InvestorSources
      .AsNoTracking()
      .OrderBy(s => s.InvestorSourceName)
      .Select(s => new InvestorSourceLookup(s))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Investor FICA Statuses ─────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InvestorFicaStatusLookup>> GetInvestorFicaStatusLookupsAsync()
  {
    return await this.maintenanceDbContext.InvestorFicaStatuses
      .AsNoTracking()
      .OrderBy(s => s.InvestorFicaStatusName)
      .Select(s => new InvestorFicaStatusLookup(s))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Investor History Statuses ──────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InvestorHistoryStatusLookup>> GetInvestorHistoryStatusLookupsAsync()
  {
    return await this.maintenanceDbContext.InvestorHistoryStatuses
      .AsNoTracking()
      .OrderBy(s => s.Description)
      .Select(s => new InvestorHistoryStatusLookup(s))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Investable Types ───────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<InvestableTypeLookup>> GetInvestableTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.InvestableTypes
      .AsNoTracking()
      .OrderBy(t => t.InvestableTypeName)
      .Select(t => new InvestableTypeLookup(t))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Portfolio Types ────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<PortfolioTypeLookup>> GetPortfolioTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.PortfolioTypes
      .AsNoTracking()
      .OrderBy(p => p.PortfolioTypeName)
      .Select(p => new PortfolioTypeLookup(p))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Trade Types ────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<TradeTypeLookup>> GetTradeTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.TradeTypes
      .AsNoTracking()
      .OrderBy(t => t.TradeTypeName)
      .Select(t => new TradeTypeLookup(t))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Payment Methods ────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<PaymentMethodLookup>> GetPaymentMethodLookupsAsync()
  {
    return await this.maintenanceDbContext.PaymentMethods
      .AsNoTracking()
      .OrderBy(p => p.PaymentMethodName)
      .Select(p => new PaymentMethodLookup(p))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Source of Funds ────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<SourceOfFundsLookup>> GetSourceOfFundsLookupsAsync()
  {
    return await this.maintenanceDbContext.SourceOfFunds
      .AsNoTracking()
      .OrderBy(s => s.SourceOfFundsName)
      .Select(s => new SourceOfFundsLookup(s))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Income Treatments ──────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<IncomeTreatmentLookup>> GetIncomeTreatmentLookupsAsync()
  {
    return await this.maintenanceDbContext.IncomeTreatments
      .AsNoTracking()
      .OrderBy(i => i.IncomeTreatmentName)
      .Select(i => new IncomeTreatmentLookup(i))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Countries ──────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<CountryLookup>> GetCountryLookupsAsync()
  {
    return await this.maintenanceDbContext.Countries
      .AsNoTracking()
      .OrderBy(c => c.CountryName)
      .Select(c => new CountryLookup(c))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Provinces ──────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<ProvinceLookup>> GetProvinceLookupsAsync(int? countryId = null)
  {
    var query = this.maintenanceDbContext.Provinces
      .AsNoTracking()
      .Include(p => p.Country)
      .AsQueryable();

    if (countryId.HasValue)
    {
      query = query.Where(p => p.CountryId == countryId.Value);
    }

    return await query
      .OrderBy(p => p.ProvinceName)
      .Select(p => new ProvinceLookup(p))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Regions ────────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<RegionLookup>> GetRegionLookupsAsync()
  {
    return await this.maintenanceDbContext.Regions
      .AsNoTracking()
      .OrderBy(r => r.RegionName)
      .Select(r => new RegionLookup(r))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Languages ──────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<LanguageLookup>> GetLanguageLookupsAsync()
  {
    return await this.maintenanceDbContext.Languages
      .AsNoTracking()
      .OrderBy(l => l.LanguageName)
      .Select(l => new LanguageLookup(l))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Strategies ─────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<StrategyLookup>> GetStrategyLookupsAsync()
  {
    return await this.maintenanceDbContext.Strategies
      .AsNoTracking()
      .OrderBy(s => s.StrategyName)
      .Select(s => new StrategyLookup(s))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Communication Types ────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<CommunicationTypeLookup>> GetCommunicationTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.CommunicationTypes
      .AsNoTracking()
      .OrderBy(c => c.CommunicationTypeName)
      .Select(c => new CommunicationTypeLookup(c))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Communication Preference Types ─────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<CommunicationPreferenceTypeLookup>> GetCommunicationPreferenceTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.CommunicationPreferenceTypes
      .AsNoTracking()
      .OrderBy(c => c.CommunicationPreferenceTypeName)
      .Select(c => new CommunicationPreferenceTypeLookup(c))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Allowed Communication Preference Types ─────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<AllowedCommunicationPreferenceTypeLookup>> GetAllowedCommunicationPreferenceTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.AllowedCommunicationPreferenceTypes
      .AsNoTracking()
      .Include(a => a.CommunicationType)
      .Include(a => a.CommunicationPreferenceType)
      .OrderBy(a => a.CommunicationPreferenceTypeId)
      .Select(a => new AllowedCommunicationPreferenceTypeLookup(a))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Document Types ─────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<DocumentTypeLookup>> GetDocumentTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.DocumentTypes
      .AsNoTracking()
      .OrderBy(d => d.DocumentTypeName)
      .Select(d => new DocumentTypeLookup(d))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Document Rejection Reasons ─────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<DocumentRejectionReasonLookup>> GetDocumentRejectionReasonLookupsAsync()
  {
    return await this.maintenanceDbContext.DocumentRejectionReasons
      .AsNoTracking()
      .OrderBy(d => d.Reason)
      .Select(d => new DocumentRejectionReasonLookup(d))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Maintenance Doc Types ──────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<MaintenanceDocTypeLookup>> GetMaintenanceDocTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.MaintenanceDocTypes
      .AsNoTracking()
      .OrderBy(d => d.MaintenanceDocumentTypeName)
      .Select(d => new MaintenanceDocTypeLookup(d))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Maintenance Documents ──────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<MaintenanceDocumentLookup>> GetMaintenanceDocumentLookupsAsync(
    int? maintenanceDocTypeId = null)
  {
    var query = this.maintenanceDbContext.MaintenanceDocuments
      .AsNoTracking()
      .Include(doc => doc.MaintenanceDocType)
      .AsQueryable();

    if (maintenanceDocTypeId.HasValue)
    {
      query = query.Where(doc => doc.MaintenanceDocTypeId == maintenanceDocTypeId.Value);
    }

    return await query
      .OrderBy(doc => doc.DocumentName)
      .Select(doc => new MaintenanceDocumentLookup(doc))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── FAQs ───────────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<FaqLookup>> GetFaqLookupsAsync(bool activeOnly = true)
  {
    var query = this.maintenanceDbContext.FAQs.AsNoTracking();

    if (activeOnly)
    {
      query = query.Where(f => f.IsActive);
    }

    return await query
      .OrderBy(f => f.DisplayOrder)
      .ThenBy(f => f.Question)
      .Select(f => new FaqLookup(f))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Call Types ─────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<CallTypeLookup>> GetCallTypeLookupsAsync()
  {
    return await this.maintenanceDbContext.CallTypes
      .AsNoTracking()
      .OrderBy(c => c.CallTypeName)
      .Select(c => new CallTypeLookup(c))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Debit Order Frequencies ────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<IReadOnlyList<DebitOrderFrequencyLookup>> GetDebitOrderFrequencyLookupsAsync()
  {
    return await this.maintenanceDbContext.DebitOrderFrequencies
      .AsNoTracking()
      .OrderBy(d => d.DebitOrderFrequencyName)
      .Select(d => new DebitOrderFrequencyLookup(d))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  // ── Documents (file blob) ──────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<Document?> GetDocumentByIdAsync(int documentId)
  {
    return await this.maintenanceDbContext.Documents
      .FirstOrDefaultAsync(d => d.DocumentId == documentId)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<MaintenanceDocument?> GetMaintenanceDocumentByTypeIdAsync(int maintenanceDocTypeId)
  {
    return await this.maintenanceDbContext.MaintenanceDocuments
      .AsNoTracking()
      .Where(md => md.MaintenanceDocTypeId == maintenanceDocTypeId)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<bool> IsMaintenanceDocTypePublicAsync(int maintenanceDocTypeId)
  {
    return await this.maintenanceDbContext.MaintenanceDocTypes
      .AsNoTracking()
      .Where(mdt => mdt.MaintenanceDocTypeId == maintenanceDocTypeId && mdt.IsPublic)
      .AnyAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<int?> GetInstrumentProviderImageIdAsync(int instrumentProviderId)
  {
    return await this.maintenanceDbContext.InstrumentProviders
      .AsNoTracking()
      .Where(ip => ip.InstrumentProviderId == instrumentProviderId)
      .Select(ip => ip.ImageId)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);
  }

  // ── Trade Costs ────────────────────────────────────────────────────

  /// <inheritdoc/>
  public async Task<TradeCost> GetTradeCostsAsync()
  {
    var category = await this.systemSettingsQueryService.GetCategoryAsync("TradeCosts").ConfigureAwait(false);

    static decimal GetValue(IEnumerable<EtfSA.Core.Models.Models.SystemSettingValue>? values, string key)
    {
      var raw = values?.FirstOrDefault(v => v.Key == key)?.Value;
      return decimal.TryParse(raw, out var parsed) ? parsed : 0m;
    }

    var vals = category?.SystemSettingValues;
    return new TradeCost
    {
      StrateCostPercentage = GetValue(vals, "StrateCostPercentage"),
      StrateCostMin = GetValue(vals, "StrateCostMin"),
      StrateCostMax = GetValue(vals, "StrateCostMax"),
      InvestorProtectionLevy = GetValue(vals, "InvestorProtectionLevy"),
      Vat = GetValue(vals, "Vat"),
      STT = GetValue(vals, "STT"),
      CSDPCost = GetValue(vals, "CSDPCost"),
      Brokerage = GetValue(vals, "Brokerage"),
      MoneyMarkedRate = GetValue(vals, "MoneyMarketRate"),
      MinLumpSumAmount = GetValue(vals, "MinLumpSumAmount"),
      AnnualContributionLimit = GetValue(vals, "AnnualContributionLimit"),
      MaximumTradeValue = GetValue(vals, "MaximumTradeValue"),
    };
  }

  // ── Lookup by Name/Code (for KYCDD integration) ────────────────────

  /// <inheritdoc/>
  public async Task<Bank?> GetBankByNameAsync(string bankName)
  {
    return await this.maintenanceDbContext.Banks
      .AsNoTracking()
      .FirstOrDefaultAsync(b => b.BankName == bankName)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<BankAccountType?> GetBankAccountTypeByNameAsync(string accountTypeName)
  {
    return await this.maintenanceDbContext.BankAccountTypes
      .AsNoTracking()
      .FirstOrDefaultAsync(bat => bat.BankAccountTypeName == accountTypeName)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<Province?> GetProvinceByNameAsync(string provinceName)
  {
    return await this.maintenanceDbContext.Provinces
      .AsNoTracking()
      .FirstOrDefaultAsync(p => p.ProvinceName == provinceName)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<Country?> GetCountryByCodeAsync(string countryCode)
  {
    return await this.maintenanceDbContext.Countries
      .AsNoTracking()
      .FirstOrDefaultAsync(c => c.CountryCode == countryCode)
      .ConfigureAwait(false);
  }
}
