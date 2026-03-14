namespace EtfSA.Investors.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.DataAnnotations;
using EtfSA.Investors.App;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Controller for investor query operations.
/// </summary>
[Route("api/investor")]
[ApiController]
public class InvestorQueryController(
  IInvestorQueryService investorQueryService
) : ControllerBase
{
  private readonly IInvestorQueryService investorQueryService = investorQueryService;

  /// <summary>
  /// Gets an investor by ID.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor.</returns>
  [HttpGet("{investorId}")]
  [RequireRole(InvestorsRoles.Investors.View)]
  public Task<Investor?> GetInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetInvestorAsync(investorId);
  }

  /// <summary>
  /// Gets an investor by ID number.
  /// </summary>
  /// <param name="idNumber">The ID number.</param>
  /// <returns>The investor.</returns>
  [HttpGet("by-id-number/{idNumber}")]
  [RequireRole(InvestorsRoles.Investors.View)]
  public Task<Investor?> GetInvestorByIdNumber([FromRoute] string idNumber)
  {
    return this.investorQueryService.GetInvestorByIdNumberAsync(idNumber);
  }

  /// <summary>
  /// Gets investors matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <returns>The matching investor lookups.</returns>
  [HttpPost("search")]
  [RequireRole(InvestorsRoles.Investors.View)]
  public Task<List<InvestorLookup>> GetInvestors([FromBody] InvestorCriteria criteria)
  {
    return this.investorQueryService.GetInvestorsAsync(criteria);
  }

  /// <summary>
  /// Gets a paged list of investors matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <param name="pageRequest">The page request.</param>
  /// <returns>The paged result of investor lookups.</returns>
  [HttpPost("search/paged")]
  [RequireRole(InvestorsRoles.Investors.View)]
  public Task<PageResult<InvestorLookup>> GetInvestorsPaged(
    [FromBody] InvestorCriteria criteria,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20)
  {
    var pageRequest = new PageRequest { PageNumber = pageNumber, PageSize = pageSize };
    return this.investorQueryService.GetInvestorsPagedAsync(criteria, pageRequest);
  }

  /// <summary>
  /// Gets portfolios for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The portfolio lookups.</returns>
  [HttpGet("{investorId}/portfolios")]
  [RequireRole(InvestorsRoles.Portfolios.View)]
  public Task<List<PortfolioLookup>> GetPortfoliosForInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetPortfoliosForInvestorAsync(investorId);
  }

  /// <summary>
  /// Gets a portfolio by ID.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The portfolio.</returns>
  [HttpGet("portfolio/{portfolioId}")]
  [RequireRole(InvestorsRoles.Portfolios.View)]
  public Task<Portfolio?> GetPortfolio([FromRoute] int portfolioId)
  {
    return this.investorQueryService.GetPortfolioAsync(portfolioId);
  }

  /// <summary>
  /// Gets portfolios matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <returns>The matching portfolio lookups.</returns>
  [HttpPost("portfolio/search")]
  [RequireRole(InvestorsRoles.Portfolios.View)]
  public Task<List<PortfolioLookup>> GetPortfolios([FromBody] PortfolioCriteria criteria)
  {
    return this.investorQueryService.GetPortfoliosAsync(criteria);
  }

  /// <summary>
  /// Gets bank details for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The bank details.</returns>
  [HttpGet("{investorId}/bank-details")]
  [RequireRole(InvestorsRoles.BankDetails.View)]
  public Task<List<InvestorBankDetail>> GetBankDetailsForInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetBankDetailsForInvestorAsync(investorId);
  }

  /// <summary>
  /// Gets documents for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The documents.</returns>
  [HttpGet("{investorId}/documents")]
  [RequireRole(InvestorsRoles.Documents.View)]
  public Task<List<InvestorDocument>> GetDocumentsForInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetDocumentsForInvestorAsync(investorId);
  }

  /// <summary>
  /// Gets foreign tax records for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The foreign tax lookups.</returns>
  [HttpGet("{investorId}/foreign-taxes")]
  [RequireRole(InvestorsRoles.ForeignTax.View)]
  public Task<List<InvestorForeignTaxLookup>> GetForeignTaxesForInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetForeignTaxesForInvestorAsync(investorId);
  }

  /// <summary>
  /// Gets history records for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor history lookups.</returns>
  [HttpGet("{investorId}/history")]
  [RequireRole(InvestorsRoles.History.View)]
  public Task<List<InvestorHistoryLookup>> GetHistoryForInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetHistoryForInvestorAsync(investorId);
  }

  /// <summary>
  /// Gets a paged list of investor history records matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <param name="pageNumber">The page number.</param>
  /// <param name="pageSize">The page size.</param>
  /// <returns>The paged result of investor history lookups.</returns>
  [HttpPost("history/search/paged")]
  [RequireRole(InvestorsRoles.History.View)]
  public Task<PageResult<InvestorHistoryLookup>> GetHistoryPaged(
    [FromBody] InvestorHistoryCriteria criteria,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20)
  {
    PageRequest pageRequest = new() { PageNumber = pageNumber, PageSize = pageSize };
    return this.investorQueryService.GetHistoryPagedAsync(criteria, pageRequest);
  }

  /// <summary>
  /// Gets links for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor link lookups.</returns>
  [HttpGet("{investorId}/links")]
  [RequireRole(InvestorsRoles.Links.View)]
  public Task<List<InvestorLinkLookup>> GetLinksForInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetLinksForInvestorAsync(investorId);
  }

  /// <summary>
  /// Gets status history for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor status history lookups.</returns>
  [HttpGet("{investorId}/status-history")]
  [RequireRole(InvestorsRoles.StatusHistory.View)]
  public Task<List<InvestorStatusHistoryLookup>> GetStatusHistoryForInvestor([FromRoute] int investorId)
  {
    return this.investorQueryService.GetStatusHistoryForInvestorAsync(investorId);
  }

  /// <summary>
  /// Checks for duplicate investors by email, ID number, or username.
  /// </summary>
  /// <param name="email">The email address to check.</param>
  /// <param name="idNo">The ID number to check.</param>
  /// <param name="userName">The username to check.</param>
  /// <param name="excludeInvestorId">Optional investor ID to exclude.</param>
  /// <returns>The duplicate check result.</returns>
  [HttpGet("check-duplicates")]
  [RequireRole(InvestorsRoles.Investors.View)]
  public Task<DuplicateCheckResult> CheckForDuplicates(
    [FromQuery] string? email = null,
    [FromQuery] string? idNo = null,
    [FromQuery] string? userName = null,
    [FromQuery] int? excludeInvestorId = null)
  {
    return this.investorQueryService.CheckForDuplicatesAsync(email, idNo, userName, excludeInvestorId);
  }

  /// <summary>
  /// Gets political sensitivity records for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The political sensitivity lookups.</returns>
  [HttpGet("{investorId}/political-sensitivities")]
  [RequireRole(InvestorsRoles.PoliticalSensitivities.View)]
  public Task<List<PoliticalSensitivityLookup>> GetPoliticalSensitivitiesForInvestor(
    [FromRoute] int investorId)
  {
    return this.investorQueryService.GetPoliticalSensitivitiesForInvestorAsync(investorId);
  }
}
