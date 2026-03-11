namespace EtfSA.Investors.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Service implementation for investor query operations.
/// </summary>
/// <param name="investorsDbContext">The investors database context.</param>
public class InvestorQueryService(
  InvestorsDbContext investorsDbContext
) : IInvestorQueryService
{
  private readonly InvestorsDbContext investorsDbContext = investorsDbContext;

  /// <inheritdoc/>
  public Task<Investor?> GetInvestorAsync(int investorId)
  {
    return this.investorsDbContext.Investors
      .Include(i => i.InvestorType)
      .Include(i => i.InvestorStatus)
      .Include(i => i.InvestorSource)
      .Include(i => i.Province)
      .Include(i => i.Country)
      .Include(i => i.Portfolios)
        .ThenInclude(p => p.PortfolioType)
      .Include(i => i.BankDetails)
        .ThenInclude(ibd => ibd.Bank)
      .Include(i => i.BankDetails)
        .ThenInclude(ibd => ibd.BankAccountType)
      .Include(i => i.Documents)
        .ThenInclude(id => id.DocumentType)
      .FirstOrDefaultAsync(i => i.InvestorId == investorId);
  }

  /// <inheritdoc/>
  public Task<Investor?> GetInvestorByIdNumberAsync(string idNumber)
  {
    return this.investorsDbContext.Investors
      .Include(i => i.InvestorType)
      .Include(i => i.InvestorStatus)
      .FirstOrDefaultAsync(i => i.IDNumber == idNumber);
  }

  /// <inheritdoc/>
  public Task<Investor?> GetInvestorByExternalRegistrationIdAsync(string externalRegistrationId)
  {
    return this.investorsDbContext.Investors
      .Include(i => i.Portfolios)
      .Include(i => i.BankDetails)
      .Include(i => i.Documents)
      .FirstOrDefaultAsync(i => i.ExternalRegistrationId == externalRegistrationId);
  }

  /// <inheritdoc/>
  public Task<List<InvestorLookup>> GetInvestorsAsync(InvestorCriteria criteria)
  {
    return this.investorsDbContext.Investors
      .AsNoTracking()
      .Include(i => i.InvestorType)
      .Include(i => i.InvestorStatus)
      .Where(criteria.MatchesCriteria())
      .OrderBy(i => i.Surname)
      .ThenBy(i => i.FirstNames)
      .Select(i => new InvestorLookup(i))
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<PageResult<InvestorLookup>> GetInvestorsPagedAsync(
    InvestorCriteria criteria,
    PageRequest pageRequest)
  {
    var query = this.investorsDbContext.Investors
      .AsNoTracking()
      .Include(i => i.InvestorType)
      .Include(i => i.InvestorStatus)
      .Where(criteria.MatchesCriteria())
      .OrderBy(i => i.Surname)
      .ThenBy(i => i.FirstNames)
      .Select(i => new InvestorLookup(i));

    return query.ToPageAsync(pageRequest);
  }

  /// <inheritdoc/>
  public Task<Portfolio?> GetPortfolioAsync(int portfolioId)
  {
    return this.investorsDbContext.Portfolios
      .Include(p => p.PortfolioType)
      .Include(p => p.Investor)
      .FirstOrDefaultAsync(p => p.PortfolioId == portfolioId);
  }

  /// <inheritdoc/>
  public Task<List<PortfolioLookup>> GetPortfoliosForInvestorAsync(int investorId)
  {
    return this.investorsDbContext.Portfolios
      .AsNoTracking()
      .Include(p => p.PortfolioType)
      .Where(p => p.InvestorId == investorId)
      .OrderByDescending(p => p.PrimaryInd)
      .ThenBy(p => p.PortfolioType!.PortfolioTypeName)
      .Select(p => new PortfolioLookup(p))
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<List<PortfolioLookup>> GetPortfoliosAsync(PortfolioCriteria criteria)
  {
    return this.investorsDbContext.Portfolios
      .AsNoTracking()
      .Include(p => p.PortfolioType)
      .Where(criteria.MatchesCriteria())
      .OrderBy(p => p.InvestorId)
      .ThenByDescending(p => p.PrimaryInd)
      .Select(p => new PortfolioLookup(p))
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<List<InvestorBankDetail>> GetBankDetailsForInvestorAsync(int investorId)
  {
    return this.investorsDbContext.InvestorBankDetails
      .AsNoTracking()
      .Include(ibd => ibd.Bank)
      .Include(ibd => ibd.BankAccountType)
      .Include(ibd => ibd.Documents)
        .ThenInclude(id => id.DocumentType)
      .Where(ibd => ibd.InvestorId == investorId)
      .OrderByDescending(ibd => !ibd.OldInd)
      .ThenBy(ibd => ibd.Bank!.BankName)
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<List<InvestorDocument>> GetDocumentsForInvestorAsync(int investorId)
  {
    return this.investorsDbContext.InvestorDocuments
      .AsNoTracking()
      .Include(id => id.DocumentType)
      .Where(id => id.InvestorId == investorId)
      .OrderBy(id => id.DocumentType!.DocumentTypeName)
      .ToListAsync();
  }

  /// <inheritdoc/>
  public async Task<InvestorDocument?> GetLatestInvestorDocumentByTypeAsync(
    int investorId, int documentTypeId)
  {
    return await this.investorsDbContext.InvestorDocuments
      .Where(id => id.InvestorId == investorId && id.DocumentTypeId == documentTypeId)
      .OrderByDescending(id => id.InvestorDocumentId)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<InvestorDocument?> GetInvestorDocumentByDocumentIdAsync(
    int investorId, int documentId)
  {
    return await this.investorsDbContext.InvestorDocuments
      .Where(id => id.InvestorId == investorId && id.DocumentId == documentId)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public Task<List<InvestorForeignTaxLookup>> GetForeignTaxesForInvestorAsync(int investorId)
  {
    return this.investorsDbContext.InvestorForeignTaxes
      .AsNoTracking()
      .Include(ift => ift.Country)
      .Where(ift => ift.InvestorId == investorId)
      .OrderBy(ift => ift.Country!.CountryName)
      .Select(ift => new InvestorForeignTaxLookup(ift))
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<List<InvestorHistoryLookup>> GetHistoryForInvestorAsync(int investorId)
  {
    return this.investorsDbContext.InvestorHistories
      .AsNoTracking()
      .Include(ih => ih.ChangedByUser)
      .Include(ih => ih.AuthorisedByUser)
      .Where(ih => ih.InvestorId == investorId)
      .OrderByDescending(ih => ih.CreateDateTime)
      .Select(ih => new InvestorHistoryLookup(ih))
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<PageResult<InvestorHistoryLookup>> GetHistoryPagedAsync(
    InvestorHistoryCriteria criteria,
    PageRequest pageRequest)
  {
    return this.investorsDbContext.InvestorHistories
      .AsNoTracking()
      .Include(ih => ih.ChangedByUser)
      .Include(ih => ih.AuthorisedByUser)
      .Where(criteria.MatchesCriteria())
      .OrderByDescending(ih => ih.CreateDateTime)
      .Select(ih => new InvestorHistoryLookup(ih))
      .ToPageAsync(pageRequest);
  }

  /// <inheritdoc/>
  public Task<List<InvestorLinkLookup>> GetLinksForInvestorAsync(int investorId)
  {
    return this.investorsDbContext.InvestorLinks
      .AsNoTracking()
      .Include(il => il.LinkedInvestor)
      .Where(il => il.InvestorId == investorId)
      .OrderBy(il => il.LinkedInvestor!.Surname)
        .ThenBy(il => il.LinkedInvestor!.FirstNames)
      .Select(il => new InvestorLinkLookup(il))
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<List<InvestorStatusHistoryLookup>> GetStatusHistoryForInvestorAsync(int investorId)
  {
    return this.investorsDbContext.InvestorStatusHistories
      .AsNoTracking()
      .Include(ish => ish.InvestorStatus)
      .Where(ish => ish.InvestorId == investorId)
      .OrderByDescending(ish => ish.CreatedDate)
      .Select(ish => new InvestorStatusHistoryLookup(ish))
      .ToListAsync();
  }

  /// <inheritdoc/>
  public async Task<DuplicateCheckResult> CheckForDuplicatesAsync(
    string? email,
    string? idNo,
    string? userName,
    int? excludeInvestorId = null)
  {
    DuplicateCheckResult result = new();

    // Check for email duplicate
    if (!string.IsNullOrWhiteSpace(email))
    {
      Investor? emailDuplicate = await this.investorsDbContext.Investors
        .AsNoTracking()
        .Where(i => i.EmailAddress != null && i.EmailAddress.ToLower() == email.ToLower())
        .Where(i => excludeInvestorId == null || i.InvestorId != excludeInvestorId)
        .FirstOrDefaultAsync()
        .ConfigureAwait(false);

      if (emailDuplicate != null)
      {
        result.DuplicateFound = true;
        result.DuplicateType = "Email";
        result.DuplicateInvestorId = emailDuplicate.InvestorId;
        result.DuplicateFullName = emailDuplicate.FullName;
        return result;
      }
    }

    // Check for ID number duplicate
    if (!string.IsNullOrWhiteSpace(idNo))
    {
      Investor? idDuplicate = await this.investorsDbContext.Investors
        .AsNoTracking()
        .Where(i => i.IDNumber != null && i.IDNumber == idNo)
        .Where(i => excludeInvestorId == null || i.InvestorId != excludeInvestorId)
        .FirstOrDefaultAsync()
        .ConfigureAwait(false);

      if (idDuplicate != null)
      {
        result.DuplicateFound = true;
        result.DuplicateType = "IDNo";
        result.DuplicateInvestorId = idDuplicate.InvestorId;
        result.DuplicateFullName = idDuplicate.FullName;
        return result;
      }
    }

    return result;
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<PoliticalSensitivityLookup>> GetPoliticalSensitivitiesForInvestorAsync(
    int investorId)
  {
    return await this.investorsDbContext.PoliticalSensitivities
      .AsNoTracking()
      .Where(ps => ps.InvestorId == investorId)
      .OrderBy(ps => ps.PoliticalSensitivityId)
      .Select(ps => new PoliticalSensitivityLookup
      {
        PoliticalSensitivityId = ps.PoliticalSensitivityId,
        InvestorId = ps.InvestorId,
        AssociatedInd = ps.AssociatedInd,
        Jurisdiction = ps.Jurisdiction,
        Duration = ps.Duration,
        Year = ps.Year,
        Position = ps.Position,
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }
}
