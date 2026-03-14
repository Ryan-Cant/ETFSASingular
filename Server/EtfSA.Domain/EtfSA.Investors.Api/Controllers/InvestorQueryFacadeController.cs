namespace EtfSA.Investors.Api.Controllers;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;

/// <summary>
/// Investor-facing endpoint for investor lookups and FICA status.
/// </summary>
[Route("api/investor-query")]
[ApiController]
[Authorize]
public class InvestorQueryFacadeController(
  IInvestorQueryService investorQueryService
) : ControllerBase
{
  private readonly IInvestorQueryService investorQueryService = investorQueryService;

  /// <summary>
  /// Gets a composite investor lookup including portfolios and linked investors.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor lookup.</returns>
  [HttpGet("lookup/{investorId}")]
  public async Task<ActionResult<InvestorLookupResponse>> GetInvestorLookup([FromRoute] int investorId)
  {
    var investor = await this.investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false);
    if (investor is null)
    {
      return NotFound();
    }

    var portfolios = await this.investorQueryService.GetPortfoliosForInvestorAsync(investorId).ConfigureAwait(false);
    var links = await this.investorQueryService.GetLinksForInvestorAsync(investorId).ConfigureAwait(false);

    return Ok(new InvestorLookupResponse
    {
      InvestorID = investor.InvestorId,
      InvestorStatusID = investor.InvestorStatusId,
      InvestorTypeID = investor.InvestorTypeId,
      FirstName = investor.FirstNames,
      LastName = investor.Surname,
      FicaVerified = investor.FicaVerified,
      PortfolioList = portfolios.Select(portfolio => new PortfolioListItemResponse
      {
        PortfolioID = portfolio.PortfolioId,
        PortfolioTypeID = portfolio.PortfolioTypeId,
        PortfolioType = portfolio.PortfolioTypeName,
        IsPrimary = portfolio.PrimaryInd,
        ReinvestDividends = portfolio.ReinvestDividends,
      }).ToList(),
      LinkedInvestorList = links.Select(link => new LinkedInvestorResponse
      {
        InvestorID = link.LinkedInvestorId,
        FirstName = link.LinkedFirstName,
        Surname = link.LinkedSurname,
      }).ToList(),
    });
  }

  /// <summary>
  /// Gets the FICA verification status for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor FICA status.</returns>
  [HttpGet("fica-status/{investorId}")]
  public async Task<ActionResult<InvestorFicaStatusResponse>> GetFicaStatus([FromRoute] int investorId)
  {
    var statusHistory = await this.investorQueryService.GetStatusHistoryForInvestorAsync(investorId).ConfigureAwait(false);
    var latestStatus = statusHistory.Count > 0 ? statusHistory[0] : null;

    return Ok(new InvestorFicaStatusResponse
    {
      InvestorId = investorId,
      FicaVerified = latestStatus is not null,
    });
  }
}

/// <summary>
/// Composite response for the investor lookup endpoint.
/// Property names match the frontend InvestorLookup model (camelCase serialisation).
/// </summary>
public class InvestorLookupResponse
{
  /// <summary>Gets or sets the investor ID.</summary>
  public int InvestorID { get; set; }

  /// <summary>Gets or sets the investor status ID.</summary>
  public int InvestorStatusID { get; set; }

  /// <summary>Gets or sets the investor type ID.</summary>
  public int InvestorTypeID { get; set; }

  /// <summary>Gets or sets the first name.</summary>
  public string FirstName { get; set; } = string.Empty;

  /// <summary>Gets or sets the last name.</summary>
  public string LastName { get; set; } = string.Empty;

  /// <summary>Gets or sets whether the investor has a recurring trade request.</summary>
  // TODO: Populate from TradeRequests once cross-domain query is available.
  public bool HasRecurringTradeRequest { get; set; }

  /// <summary>Gets or sets whether the investor's FICA is verified.</summary>
  public bool FicaVerified { get; set; }

  /// <summary>Gets or sets the external registration step ID.</summary>
  public int ExternalRegistrationStepID { get; set; }

  /// <summary>Gets or sets whether this is an authorised person.</summary>
  public bool IsAuthorisedPerson { get; set; }

  /// <summary>Gets or sets the linked portfolio list.</summary>
  public IReadOnlyList<PortfolioListItemResponse> PortfolioList { get; set; } = [];

  /// <summary>Gets or sets the linked investor list.</summary>
  public IReadOnlyList<LinkedInvestorResponse> LinkedInvestorList { get; set; } = [];
}

/// <summary>
/// Portfolio list item matching the frontend InvestorLinkedPortfolioLookup model.
/// </summary>
public class PortfolioListItemResponse
{
  /// <summary>Gets or sets the portfolio ID.</summary>
  public int PortfolioID { get; set; }

  /// <summary>Gets or sets the portfolio type ID.</summary>
  public int PortfolioTypeID { get; set; }

  /// <summary>Gets or sets the portfolio type display name.</summary>
  public string PortfolioType { get; set; } = string.Empty;

  /// <summary>Gets or sets whether this is the primary portfolio.</summary>
  public bool IsPrimary { get; set; }

  /// <summary>Gets or sets whether dividends are reinvested.</summary>
  public bool ReinvestDividends { get; set; }
}

/// <summary>
/// Linked investor item matching the frontend LinkedInvestorLookup model.
/// </summary>
public class LinkedInvestorResponse
{
  /// <summary>Gets or sets the linked investor's ID.</summary>
  public int InvestorID { get; set; }

  /// <summary>Gets or sets the investor type ID.</summary>
  public int InvestorTypeID { get; set; }

  /// <summary>Gets or sets the first name.</summary>
  public string FirstName { get; set; } = string.Empty;

  /// <summary>Gets or sets the surname.</summary>
  public string Surname { get; set; } = string.Empty;
}

/// <summary>
/// Response for the FICA status endpoint.
/// </summary>
public class InvestorFicaStatusResponse
{
  /// <summary>Gets or sets the investor ID.</summary>
  public int InvestorId { get; set; }

  /// <summary>Gets or sets a value indicating whether the investor's FICA is verified.</summary>
  public bool FicaVerified { get; set; }
}
