namespace EtfSA.Trades.Api.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Trades.App;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models.Models;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Controller for trade command operations.
/// </summary>
/// <param name="tradesCommandService">The trades command service.</param>
[Route("api/trades")]
[ApiController]
public class TradesCommandController(
  ITradesCommandService tradesCommandService
) : ControllerBase
{
  private readonly ITradesCommandService tradesCommandService = tradesCommandService;

  /// <summary>
  /// Saves a trade batch (insert or update).
  /// </summary>
  /// <param name="tradeBatch">The trade batch to save.</param>
  /// <returns>The saved trade batch lookup.</returns>
  [HttpPost("trade-batch")]
  [RequireRole(TradesRoles.TradeBatches.Edit)]
  public Task<TradeBatchLookup?> SaveTradeBatch([FromBody] TradeBatch tradeBatch)
  {
    return this.tradesCommandService.SaveTradeBatchAsync(tradeBatch);
  }

  /// <summary>
  /// Deletes a trade batch.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  [HttpDelete("trade-batch/{tradeBatchId}")]
  [RequireRole(TradesRoles.TradeBatches.Delete)]
  public Task DeleteTradeBatch(int tradeBatchId)
  {
    return this.tradesCommandService.DeleteTradeBatchAsync(tradeBatchId);
  }

  /// <summary>
  /// Cancels a trade batch and all its child requests.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  /// <param name="reason">The reason for cancellation.</param>
  [HttpPost("trade-batch/{tradeBatchId}/cancel")]
  [RequireRole(TradesRoles.TradeBatches.Edit)]
  public Task CancelTradeBatch(int tradeBatchId, [FromQuery] string reason)
  {
    return this.tradesCommandService.CancelTradeBatchAsync(tradeBatchId, reason);
  }

  /// <summary>
  /// Saves a trade request (insert or update).
  /// </summary>
  /// <param name="tradeRequest">The trade request to save.</param>
  /// <returns>The saved trade request lookup.</returns>
  [HttpPost("trade-request")]
  [RequireRole(TradesRoles.TradeRequests.Edit)]
  public Task<TradeRequestLookup?> SaveTradeRequest([FromBody] TradeRequest tradeRequest)
  {
    return this.tradesCommandService.SaveTradeRequestAsync(tradeRequest);
  }

  /// <summary>
  /// Deletes a trade request.
  /// </summary>
  /// <param name="tradeRequestId">The trade request ID.</param>
  [HttpDelete("trade-request/{tradeRequestId}")]
  [RequireRole(TradesRoles.TradeRequests.Delete)]
  public Task DeleteTradeRequest(int tradeRequestId)
  {
    return this.tradesCommandService.DeleteTradeRequestAsync(tradeRequestId);
  }

  /// <summary>
  /// Saves a recurring trade request (insert or update).
  /// </summary>
  /// <param name="recurringTradeRequest">The recurring trade request to save.</param>
  /// <returns>The saved recurring trade request lookup.</returns>
  [HttpPost("recurring-trade-request")]
  [RequireRole(TradesRoles.RecurringTradeRequests.Edit)]
  public Task<RecurringTradeRequestLookup?> SaveRecurringTradeRequest(
    [FromBody] RecurringTradeRequest recurringTradeRequest)
  {
    return this.tradesCommandService.SaveRecurringTradeRequestAsync(recurringTradeRequest);
  }

  /// <summary>
  /// Deletes a recurring trade request.
  /// </summary>
  /// <param name="recurringTradeRequestId">The recurring trade request ID.</param>
  [HttpDelete("recurring-trade-request/{recurringTradeRequestId}")]
  [RequireRole(TradesRoles.RecurringTradeRequests.Delete)]
  public Task DeleteRecurringTradeRequest(int recurringTradeRequestId)
  {
    return this.tradesCommandService.DeleteRecurringTradeRequestAsync(recurringTradeRequestId);
  }

  /// <summary>
  /// Saves a cart (insert or update).
  /// </summary>
  /// <param name="cart">The cart to save.</param>
  /// <returns>The saved cart lookup.</returns>
  [HttpPost("cart")]
  [RequireRole(TradesRoles.Carts.Edit)]
  public Task<CartLookup?> SaveCart([FromBody] Cart cart)
  {
    return this.tradesCommandService.SaveCartAsync(cart);
  }

  /// <summary>
  /// Deletes a cart.
  /// </summary>
  /// <param name="cartId">The cart ID.</param>
  [HttpDelete("cart/{cartId}")]
  [RequireRole(TradesRoles.Carts.Delete)]
  public Task DeleteCart(int cartId)
  {
    return this.tradesCommandService.DeleteCartAsync(cartId);
  }

  /// <summary>
  /// Saves a cart detail (insert or update).
  /// </summary>
  /// <param name="cartDetail">The cart detail to save.</param>
  /// <returns>The saved cart detail lookup.</returns>
  [HttpPost("cart-detail")]
  [RequireRole(TradesRoles.Carts.Edit)]
  public Task<CartDetailLookup?> SaveCartDetail([FromBody] CartDetail cartDetail)
  {
    return this.tradesCommandService.SaveCartDetailAsync(cartDetail);
  }

  /// <summary>
  /// Deletes a cart detail.
  /// </summary>
  /// <param name="cartDetailId">The cart detail ID.</param>
  [HttpDelete("cart-detail/{cartDetailId}")]
  [RequireRole(TradesRoles.Carts.Delete)]
  public Task DeleteCartDetail(int cartDetailId)
  {
    return this.tradesCommandService.DeleteCartDetailAsync(cartDetailId);
  }
}
