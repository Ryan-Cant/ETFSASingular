namespace EtfSA.Investors.Api.Controllers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Dtos;
using EtfSA.Investors.Contracts.Dtos;
using EtfSA.Investors.Contracts.Services;

/// <summary>
/// Investor-facing portfolio endpoints matching the React PortfolioApiClient routes.
/// </summary>
[Route("api/portfolio")]
[ApiController]
[Authorize]
public class PortfolioFacadeController(
  IInvestorQueryService investorQueryService,
  IInvestorCommandService investorCommandService,
  IPortfolioOrchestrationService portfolioOrchestrationService
) : ControllerBase
{
  private readonly IInvestorQueryService investorQueryService = investorQueryService;
  private readonly IInvestorCommandService investorCommandService = investorCommandService;
  private readonly IPortfolioOrchestrationService portfolioOrchestrationService = portfolioOrchestrationService;

  /// <summary>
  /// Gets a portfolio by type and investor.
  /// </summary>
  [HttpGet]
  public async Task<ActionResult<PortfolioResponse>> GetPortfolio(
    [FromQuery] int PortfolioTypeID,
    [FromQuery] int investorId,
    [FromServices] CancellationToken cancellationToken)
  {
    var portfolios = await this.investorQueryService
      .GetPortfoliosForInvestorAsync(investorId)
      .ConfigureAwait(false);

    var match = portfolios.FirstOrDefault(portfolio => portfolio.PortfolioTypeId == PortfolioTypeID);
    if (match == null)
    {
      return NotFound();
    }

    return Ok(new PortfolioResponse
    {
      PortfolioID = match.PortfolioId,
      PortfolioTypeID = match.PortfolioTypeId,
      TermsAcceptedDate = match.TermsAcceptedDate,
      ReinvestDividends = match.ReinvestDividends,
    });
  }

  /// <summary>
  /// Gets all portfolios for an investor.
  /// </summary>
  [HttpGet("list")]
  public async Task<ActionResult<List<PortfolioResponse>>> GetPortfolioList(
    [FromQuery] int investorId)
  {
    var portfolios = await this.investorQueryService
      .GetPortfoliosForInvestorAsync(investorId)
      .ConfigureAwait(false);

    var result = portfolios.Select(portfolio => new PortfolioResponse
    {
      PortfolioID = portfolio.PortfolioId,
      PortfolioTypeID = portfolio.PortfolioTypeId,
      TermsAcceptedDate = portfolio.TermsAcceptedDate,
      ReinvestDividends = portfolio.ReinvestDividends,
    }).ToList();

    return Ok(result);
  }

  /// <summary>
  /// Creates a new portfolio.
  /// </summary>
  [HttpPost]
  public async Task<ActionResult<ApiResponse>> PostPortfolio(
    [FromBody] PostPortfolioRequest model)
  {
    var portfolio = new Models.Models.Portfolio
    {
      PortfolioTypeId = model.PortfolioTypeID,
    };

    var result = await this.investorCommandService
      .SavePortfolioAsync(portfolio)
      .ConfigureAwait(false);

    return Ok(result != null ? ApiResponse.Ok() : ApiResponse.Fail("Failed to save portfolio."));
  }

  /// <summary>
  /// Signs a portfolio (sets TermsAcceptedDate).
  /// </summary>
  [HttpPost("sign")]
  public async Task<IActionResult> PutPortfolioSign(
    [FromBody] PortfolioSignRequest model)
  {
    var portfolios = await this.investorQueryService
      .GetPortfoliosForInvestorAsync(model.InvestorID)
      .ConfigureAwait(false);

    var match = portfolios.FirstOrDefault(portfolio => portfolio.PortfolioTypeId == model.PortfolioTypeID);
    if (match == null)
    {
      return NotFound();
    }

    var portfolio = await this.investorQueryService
      .GetPortfolioAsync(match.PortfolioId)
      .ConfigureAwait(false);

    if (portfolio == null)
    {
      return NotFound();
    }

    portfolio.TermsAcceptedDate = DateTime.UtcNow;
    await this.investorCommandService.SavePortfolioAsync(portfolio).ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Toggles reinvest dividends flag.
  /// </summary>
  [HttpPut("reinvest")]
  public async Task<IActionResult> ReinvestDividends(
    [FromBody] PortfolioReinvestRequest model)
  {
    var portfolios = await this.investorQueryService
      .GetPortfoliosForInvestorAsync(model.InvestorID)
      .ConfigureAwait(false);

    var match = portfolios.FirstOrDefault(portfolio => portfolio.PortfolioTypeId == model.PortfolioTypeID);
    if (match == null)
    {
      return NotFound();
    }

    var portfolio = await this.investorQueryService
      .GetPortfolioAsync(match.PortfolioId)
      .ConfigureAwait(false);

    if (portfolio == null)
    {
      return NotFound();
    }

    portfolio.ReinvestDividends = model.ReinvestDividends;
    await this.investorCommandService.SavePortfolioAsync(portfolio).ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Creates and signs a portfolio via TAU.
  /// </summary>
  [HttpPost("open-signed")]
  public async Task<IActionResult> PortfolioOpenAndSign(
    [FromBody] PortfolioSignRequest model,
    [FromQuery] int investorId,
    CancellationToken cancellationToken)
  {
    await this.portfolioOrchestrationService
      .CreateAndSignPortfolioAsync(
        investorId > 0 ? investorId : model.InvestorID,
        model.PortfolioTypeID,
        cancellationToken)
      .ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Opens a new portfolio without signing.
  /// </summary>
  [HttpPost("open")]
  public async Task<ActionResult<ApiResponse>> PortfolioOpen(
    [FromBody] PortfolioSignRequest model)
  {
    var portfolio = new Models.Models.Portfolio
    {
      InvestorId = model.InvestorID,
      PortfolioTypeId = model.PortfolioTypeID,
    };

    var result = await this.investorCommandService
      .SavePortfolioAsync(portfolio)
      .ConfigureAwait(false);

    return Ok(ApiResponse.Ok());
  }

  /// <summary>
  /// Signs all portfolios for an investor with optional investment advice flag.
  /// </summary>
  [HttpPost("sign-all")]
  public async Task<ActionResult<ApiResponse>> SignPortfolio(
    [FromQuery] bool RequiresInvestmentAdvice,
    [FromQuery] int investorId)
  {
    var portfolios = await this.investorQueryService
      .GetPortfoliosForInvestorAsync(investorId)
      .ConfigureAwait(false);

    foreach (var lookup in portfolios)
    {
      var portfolio = await this.investorQueryService
        .GetPortfolioAsync(lookup.PortfolioId)
        .ConfigureAwait(false);

      if (portfolio != null && portfolio.TermsAcceptedDate == null)
      {
        portfolio.TermsAcceptedDate = DateTime.UtcNow;
        await this.investorCommandService
          .SavePortfolioAsync(portfolio)
          .ConfigureAwait(false);
      }
    }

    // Update investor RequiresInvestmentAdvice flag (stored in InvestorHistory)
    // TODO: If RequiresInvestmentAdvice tracking needed, create InvestorHistory record

    return Ok(ApiResponse.Ok());
  }

  /// <summary>
  /// Gets portfolio balance from TAU with local pending trade adjustments.
  /// </summary>
  [HttpGet("balance/{portfolioTypeId}/{investorId}")]
  public async Task<ActionResult<PortfolioBalanceResponse>> GetPortfolioBalance(
    [FromRoute] int portfolioTypeId,
    [FromRoute] int investorId,
    [FromServices] CancellationToken cancellationToken)
  {
    var balance = await this.portfolioOrchestrationService
      .GetPortfolioBalanceAsync(investorId, portfolioTypeId, cancellationToken)
      .ConfigureAwait(false);

    if (balance == null)
    {
      return NotFound();
    }

    return Ok(balance);
  }

  /// <summary>
  /// Gets historical graph data from TAU.
  /// </summary>
  [HttpGet("graph-data/{portfolioTypeId}")]
  public async Task<ActionResult<GraphDataResponse>> GetGraphData(
    [FromRoute] int portfolioTypeId,
    [FromQuery] GraphDataCriteria criteria,
    [FromServices] CancellationToken cancellationToken)
  {
    var graphData = await this.portfolioOrchestrationService
      .GetGraphDataAsync(
        criteria.InvestorID,
        portfolioTypeId,
        criteria,
        cancellationToken)
      .ConfigureAwait(false);

    if (graphData == null)
    {
      return NotFound();
    }

    return Ok(graphData);
  }
}
