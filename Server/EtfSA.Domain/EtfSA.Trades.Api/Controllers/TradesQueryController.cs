namespace EtfSA.Trades.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.DataAnnotations;
using EtfSA.Trades.App;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models.Models;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Controller for trade query operations.
/// </summary>
/// <param name="tradesQueryService">The trades query service.</param>
[Route("api/trades")]
[ApiController]
public class TradesQueryController(
  ITradesQueryService tradesQueryService
) : ControllerBase
{
  private readonly ITradesQueryService tradesQueryService = tradesQueryService;

  /// <summary>
  /// Gets a trade batch by ID.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  /// <returns>The trade batch.</returns>
  [HttpGet("trade-batch/{tradeBatchId}")]
  [RequireRole(TradesRoles.TradeBatches.View)]
  public Task<TradeBatch?> GetTradeBatch([FromRoute] int tradeBatchId)
  {
    return this.tradesQueryService.GetTradeBatchAsync(tradeBatchId);
  }

  /// <summary>
  /// Gets a paged list of trade batches matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <param name="pageNumber">The page number.</param>
  /// <param name="pageSize">The page size.</param>
  /// <returns>The paged result of trade batch lookups.</returns>
  [HttpPost("trade-batch/lookup/paged")]
  [RequireRole(TradesRoles.TradeBatches.View)]
  public Task<PageResult<TradeBatchLookup>> GetTradeBatchesPaged(
    [FromBody] TradeBatchCriteria criteria,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20)
  {
    PageRequest pageRequest = new() { PageNumber = pageNumber, PageSize = pageSize };
    return this.tradesQueryService.GetTradeBatchesPagedAsync(criteria, pageRequest);
  }

  /// <summary>
  /// Gets trade requests for a batch.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  /// <returns>The trade request lookups.</returns>
  [HttpGet("trade-batch/{tradeBatchId}/requests")]
  [RequireRole(TradesRoles.TradeRequests.View)]
  public Task<IReadOnlyList<TradeRequestLookup>> GetTradeRequestsForBatch([FromRoute] int tradeBatchId)
  {
    return this.tradesQueryService.GetTradeRequestsForBatchAsync(tradeBatchId);
  }

  /// <summary>
  /// Gets recurring trade requests for a portfolio.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The recurring trade request lookups.</returns>
  [HttpGet("recurring-trade-request/by-portfolio/{portfolioId}")]
  [RequireRole(TradesRoles.RecurringTradeRequests.View)]
  public Task<IReadOnlyList<RecurringTradeRequestLookup>> GetRecurringTradeRequestsForPortfolio(
    [FromRoute] int portfolioId)
  {
    return this.tradesQueryService.GetRecurringTradeRequestsForPortfolioAsync(portfolioId);
  }

  /// <summary>
  /// Gets the instrument allocations for a recurring trade request.
  /// </summary>
  /// <param name="recurringTradeRequestId">The recurring trade request ID.</param>
  /// <returns>The recurring trade request detail lookups.</returns>
  [HttpGet("recurring-trade-request/{recurringTradeRequestId}/details")]
  [RequireRole(TradesRoles.RecurringTradeRequests.View)]
  public Task<IReadOnlyList<RecurringTradeRequestDetailLookup>> GetRecurringTradeRequestDetails(
    [FromRoute] int recurringTradeRequestId)
  {
    return this.tradesQueryService.GetRecurringTradeRequestDetailsAsync(recurringTradeRequestId);
  }

  /// <summary>
  /// Gets carts for a portfolio.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The cart lookups.</returns>
  [HttpGet("cart/by-portfolio/{portfolioId}")]
  [RequireRole(TradesRoles.Carts.View)]
  public Task<IReadOnlyList<CartLookup>> GetCartsForPortfolio([FromRoute] int portfolioId)
  {
    return this.tradesQueryService.GetCartsForPortfolioAsync(portfolioId);
  }

  /// <summary>
  /// Gets the line items for a cart.
  /// </summary>
  /// <param name="cartId">The cart ID.</param>
  /// <returns>The cart detail lookups.</returns>
  [HttpGet("cart/{cartId}/details")]
  [RequireRole(TradesRoles.Carts.View)]
  public Task<IReadOnlyList<CartDetailLookup>> GetCartDetails([FromRoute] int cartId)
  {
    return this.tradesQueryService.GetCartDetailsAsync(cartId);
  }
}
