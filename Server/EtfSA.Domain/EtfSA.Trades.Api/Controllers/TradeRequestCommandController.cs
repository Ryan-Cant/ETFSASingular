namespace EtfSA.Trades.Api.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Dtos;
using EtfSA.Trades.Contracts.Dtos;
using EtfSA.Trades.Contracts.Services;

/// <summary>
/// Investor-facing trade request endpoints matching the React TradeRequestApiClient routes.
/// </summary>
[Route("api/trade-request")]
[ApiController]
[Authorize]
public class TradeRequestCommandController(
  ITradeOrchestrationService tradeOrchestrationService) : ControllerBase
{
  /// <summary>
  /// Creates a purchase trade batch.
  /// </summary>
  [HttpPost("purchase")]
  public async Task<ActionResult<ApiResponse>> Purchase(
    [FromBody] PurchaseRequest model)
  {
    var result = await tradeOrchestrationService
      .CreatePurchaseAsync(model)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Creates a sale (withdrawal) trade batch.
  /// </summary>
  [HttpPost("sale")]
  public async Task<ActionResult<ApiResponse>> Sale(
    [FromBody] SaleRequest model)
  {
    var result = await tradeOrchestrationService
      .CreateSaleAsync(model)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Creates a switch trade batch.
  /// </summary>
  [HttpPost("switch")]
  public async Task<ActionResult<ApiResponse>> Switch(
    [FromBody] SwitchRequest model)
  {
    var result = await tradeOrchestrationService
      .CreateSwitchAsync(model)
      .ConfigureAwait(false);
    return Ok(result);
  }
}
