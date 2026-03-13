namespace EtfSA.Investors.App.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Core.Contracts.Services;
using Neo.Model.Exceptions;
using TrackableEntities.Common.Core;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Service implementation for investor command operations.
/// </summary>
/// <param name="investorsDbContext">The investors database context.</param>
/// <param name="authorisationService">The authorisation service.</param>
public class InvestorCommandService(
  InvestorsDbContext investorsDbContext,
  IAuthorisationService authorisationService
) : IInvestorCommandService
{
  private readonly InvestorsDbContext investorsDbContext = investorsDbContext;
  private readonly IAuthorisationService authorisationService = authorisationService;

  /// <inheritdoc/>
  public async Task<InvestorLookup?> SaveInvestorAsync(Investor investor)
  {
    if (investor.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteInvestorAsync(investor.InvestorId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateInvestorAsync(investor).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteInvestorAsync(int investorId)
  {
    var investor = await this.investorsDbContext.Investors
      .FirstOrDefaultAsync(i => i.InvestorId == investorId)
      .ConfigureAwait(false);

    if (investor != null)
    {
      this.investorsDbContext.Investors.Remove(investor);
      await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    }
  }

  /// <inheritdoc/>
  public async Task<PortfolioLookup?> SavePortfolioAsync(Portfolio portfolio)
  {
    if (portfolio.TrackingState == TrackingState.Deleted)
    {
      await this.DeletePortfolioAsync(portfolio.PortfolioId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdatePortfolioAsync(portfolio).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeletePortfolioAsync(int portfolioId)
  {
    var portfolio = await this.investorsDbContext.Portfolios
      .FirstOrDefaultAsync(p => p.PortfolioId == portfolioId)
      .ConfigureAwait(false);

    if (portfolio != null)
    {
      this.investorsDbContext.Portfolios.Remove(portfolio);
      await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    }
  }

  /// <inheritdoc/>
  public async Task<InvestorBankDetail> SaveBankDetailAsync(InvestorBankDetail bankDetail)
  {
    if (bankDetail.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteBankDetailAsync(bankDetail.InvestorBankDetailId).ConfigureAwait(false);
      return bankDetail;
    }

    return await this.InsertOrUpdateBankDetailAsync(bankDetail).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteBankDetailAsync(int bankDetailId)
  {
    var bankDetail = await this.investorsDbContext.InvestorBankDetails
      .FirstOrDefaultAsync(bd => bd.InvestorBankDetailId == bankDetailId)
      .ConfigureAwait(false);

    if (bankDetail != null)
    {
      this.investorsDbContext.InvestorBankDetails.Remove(bankDetail);
      await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    }
  }

  /// <inheritdoc/>
  public async Task<InvestorDocument> SaveDocumentAsync(InvestorDocument document)
  {
    if (document.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteDocumentAsync(document.InvestorDocumentId).ConfigureAwait(false);
      return document;
    }

    return await this.InsertOrUpdateDocumentAsync(document).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteDocumentAsync(int documentId)
  {
    var document = await this.investorsDbContext.InvestorDocuments
      .FirstOrDefaultAsync(investorDocument => investorDocument.InvestorDocumentId == documentId)
      .ConfigureAwait(false);

    if (document != null)
    {
      this.investorsDbContext.InvestorDocuments.Remove(document);
      await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    }
  }

  private async Task<InvestorLookup> InsertOrUpdateInvestorAsync(Investor investor)
  {
    this.investorsDbContext.ApplyChanges(investor);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.investorsDbContext.AcceptChanges(investor);

    var savedInvestor = await this.investorsDbContext.Investors
      .Include(i => i.InvestorType)
      .Include(i => i.InvestorStatus)
      .FirstAsync(i => i.InvestorId == investor.InvestorId)
      .ConfigureAwait(false);

    return new InvestorLookup(savedInvestor);
  }

  private async Task<PortfolioLookup> InsertOrUpdatePortfolioAsync(Portfolio portfolio)
  {
    this.investorsDbContext.ApplyChanges(portfolio);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.investorsDbContext.AcceptChanges(portfolio);

    var savedPortfolio = await this.investorsDbContext.Portfolios
      .Include(p => p.PortfolioType)
      .FirstAsync(p => p.PortfolioId == portfolio.PortfolioId)
      .ConfigureAwait(false);

    return new PortfolioLookup(savedPortfolio);
  }

  private async Task<InvestorBankDetail> InsertOrUpdateBankDetailAsync(InvestorBankDetail bankDetail)
  {
    this.investorsDbContext.ApplyChanges(bankDetail);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.investorsDbContext.AcceptChanges(bankDetail);

    return await this.investorsDbContext.InvestorBankDetails
      .Include(bd => bd.Bank)
      .Include(bd => bd.BankAccountType)
      .FirstAsync(bd => bd.InvestorBankDetailId == bankDetail.InvestorBankDetailId)
      .ConfigureAwait(false);
  }

  private async Task<InvestorDocument> InsertOrUpdateDocumentAsync(InvestorDocument document)
  {
    this.investorsDbContext.ApplyChanges(document);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.investorsDbContext.AcceptChanges(document);

    return await this.investorsDbContext.InvestorDocuments
      .Include(investorDocument => investorDocument.DocumentType)
      .FirstAsync(investorDocument => investorDocument.InvestorDocumentId == document.InvestorDocumentId)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<InvestorForeignTaxLookup?> SaveForeignTaxAsync(InvestorForeignTax foreignTax)
  {
    if (foreignTax.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteForeignTaxAsync(foreignTax.InvestorForeignTaxId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateForeignTaxAsync(foreignTax).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteForeignTaxAsync(int foreignTaxId)
  {
    InvestorForeignTax foreignTax = await this.investorsDbContext.InvestorForeignTaxes
      .FirstOrDefaultAsync(ft => ft.InvestorForeignTaxId == foreignTaxId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"InvestorForeignTax with ID {foreignTaxId} not found.");

    this.investorsDbContext.InvestorForeignTaxes.Remove(foreignTax);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<InvestorLinkLookup?> SaveLinkAsync(InvestorLink link)
  {
    if (link.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteLinkAsync(link.InvestorLinkId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateLinkAsync(link).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteLinkAsync(int linkId)
  {
    InvestorLink link = await this.investorsDbContext.InvestorLinks
      .FirstOrDefaultAsync(il => il.InvestorLinkId == linkId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"InvestorLink with ID {linkId} not found.");

    this.investorsDbContext.InvestorLinks.Remove(link);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  private async Task<InvestorForeignTaxLookup> InsertOrUpdateForeignTaxAsync(InvestorForeignTax foreignTax)
  {
    this.investorsDbContext.ApplyChanges(foreignTax);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.investorsDbContext.AcceptChanges(foreignTax);

    InvestorForeignTax saved = await this.investorsDbContext.InvestorForeignTaxes
      .Include(ft => ft.Country)
      .FirstAsync(ft => ft.InvestorForeignTaxId == foreignTax.InvestorForeignTaxId)
      .ConfigureAwait(false);

    return new InvestorForeignTaxLookup(saved);
  }

  private async Task<InvestorLinkLookup> InsertOrUpdateLinkAsync(InvestorLink link)
  {
    this.investorsDbContext.ApplyChanges(link);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.investorsDbContext.AcceptChanges(link);

    InvestorLink saved = await this.investorsDbContext.InvestorLinks
      .Include(il => il.LinkedInvestor)
      .FirstAsync(il => il.InvestorLinkId == link.InvestorLinkId)
      .ConfigureAwait(false);

    return new InvestorLinkLookup(saved);
  }

  /// <inheritdoc/>
  public async Task MoveInvestorUserAsync(int fromInvestorId, int toInvestorId)
  {
    using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
      await this.investorsDbContext.Database.BeginTransactionAsync().ConfigureAwait(false);

    try
    {
      Investor fromInvestor = await this.investorsDbContext.Investors
        .FirstOrDefaultAsync(i => i.InvestorId == fromInvestorId)
        .ConfigureAwait(false)
        ?? throw new InvalidDomainOperationException(
          $"Source investor with ID {fromInvestorId} not found.");

      Investor toInvestor = await this.investorsDbContext.Investors
        .FirstOrDefaultAsync(i => i.InvestorId == toInvestorId)
        .ConfigureAwait(false)
        ?? throw new InvalidDomainOperationException(
          $"Target investor with ID {toInvestorId} not found.");

      // Transfer user ID
      int? userIdToTransfer = fromInvestor.UserID;
      fromInvestor.UserID = null;
      toInvestor.UserID = userIdToTransfer;

      await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
      await transaction.CommitAsync().ConfigureAwait(false);
    }
    catch
    {
      await transaction.RollbackAsync().ConfigureAwait(false);
      throw;
    }
  }

  /// <inheritdoc/>
  public async Task<PoliticalSensitivityLookup?> SavePoliticalSensitivityAsync(
    PoliticalSensitivity politicalSensitivity)
  {
    if (politicalSensitivity.TrackingState == TrackingState.Deleted)
    {
      await this.DeletePoliticalSensitivityAsync(politicalSensitivity.PoliticalSensitivityId)
        .ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdatePoliticalSensitivityAsync(politicalSensitivity)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeletePoliticalSensitivityAsync(int politicalSensitivityId)
  {
    PoliticalSensitivity politicalSensitivity =
      await this.investorsDbContext.PoliticalSensitivities
        .FirstOrDefaultAsync(ps => ps.PoliticalSensitivityId == politicalSensitivityId)
        .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"PoliticalSensitivity with ID {politicalSensitivityId} not found.");

    this.investorsDbContext.PoliticalSensitivities.Remove(politicalSensitivity);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  private async Task<PoliticalSensitivityLookup> InsertOrUpdatePoliticalSensitivityAsync(
    PoliticalSensitivity politicalSensitivity)
  {
    this.investorsDbContext.ApplyChanges(politicalSensitivity);
    await this.investorsDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.investorsDbContext.AcceptChanges(politicalSensitivity);

    PoliticalSensitivity saved = await this.investorsDbContext.PoliticalSensitivities
      .FirstAsync(ps => ps.PoliticalSensitivityId == politicalSensitivity.PoliticalSensitivityId)
      .ConfigureAwait(false);

    return new PoliticalSensitivityLookup
    {
      PoliticalSensitivityId = saved.PoliticalSensitivityId,
      InvestorId = saved.InvestorId,
      AssociatedInd = saved.AssociatedInd,
      Jurisdiction = saved.Jurisdiction,
      Duration = saved.Duration,
      Year = saved.Year,
      Position = saved.Position,
    };
  }
}
