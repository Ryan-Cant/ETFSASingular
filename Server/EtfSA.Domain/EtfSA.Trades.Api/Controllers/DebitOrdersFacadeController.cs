namespace EtfSA.Trades.Api.Controllers;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Dtos;
using EtfSA.Trades.Contracts.Dtos;
using EtfSA.Trades.Contracts.Services;

/// <summary>
/// Investor-facing debit order endpoints matching the React RecurringTradeRequestApiClient routes.
/// </summary>
[Route("api/debit-orders")]
[ApiController]
[Authorize]
public class DebitOrdersFacadeController(
  IDebitOrderOrchestrationService debitOrderOrchestrationService) : ControllerBase
{
  /// <summary>
  /// Gets current debit order details for a portfolio.
  /// </summary>
  [HttpGet]
  public async Task<ActionResult<RecurringTradeRequestResponse>> GetRecurringTradeRequestDetails(
    [FromQuery] int portfolioTypeID,
    [FromQuery] int investorID,
    [FromServices] CancellationToken cancellationToken)
  {
    var result = await debitOrderOrchestrationService
      .GetDebitOrderDetailsAsync(investorID, portfolioTypeID, cancellationToken)
      .ConfigureAwait(false);

    if (result == null)
    {
      return NotFound();
    }

    return Ok(result);
  }

  /// <summary>
  /// Creates or updates a recurring trade request.
  /// </summary>
  [HttpPost("create")]
  public async Task<ActionResult<ApiResponse>> PostRecurringTradeRequest(
    [FromBody] RecurringTradeRequestPostRequest model,
    CancellationToken cancellationToken)
  {
    var result = await debitOrderOrchestrationService
      .CreateDebitOrderAsync(model, cancellationToken)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Cancels (removes) an instrument from a recurring trade request.
  /// </summary>
  [HttpPost("cancel")]
  public async Task<ActionResult<ApiResponse>> CancelRecurringTradeRequest(
    [FromBody] RecurringTradeRequestCancelRequest model,
    CancellationToken cancellationToken)
  {
    var result = await debitOrderOrchestrationService
      .CancelDebitOrderInstrumentAsync(model, cancellationToken)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Gets the list of allowed debit order collection days.
  /// </summary>
  [HttpGet("allowed-days")]
  public ActionResult<List<DebitOrderDayResponse>> GetDebitOrderDaysList()
  {
    var result = debitOrderOrchestrationService.GetAllowedDays();
    return Ok(result);
  }

  /// <summary>
  /// Gets historical debit orders from TAU.
  /// </summary>
  [HttpGet("historical-debit-orders")]
  public async Task<ActionResult<List<TauDebitOrderResponse>>> GetHistoricalDebitOrderList(
    [FromQuery] int PortfolioTypeID,
    [FromQuery] int investorID,
    [FromServices] CancellationToken cancellationToken)
  {
    var result = await debitOrderOrchestrationService
      .GetHistoricalDebitOrdersAsync(investorID, PortfolioTypeID, cancellationToken)
      .ConfigureAwait(false);
    return Ok(result);
  }
}
