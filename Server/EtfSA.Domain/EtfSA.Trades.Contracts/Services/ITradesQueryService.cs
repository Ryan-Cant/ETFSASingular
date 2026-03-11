namespace EtfSA.Trades.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Trades.Models.Models;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Service interface for trade query operations.
/// </summary>
public interface ITradesQueryService
{
  /// <summary>
  /// Gets a trade batch by ID.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  /// <returns>The trade batch, or null if not found.</returns>
  Task<TradeBatch?> GetTradeBatchAsync(int tradeBatchId);

  /// <summary>
  /// Gets a paged list of trade batches matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <param name="pageRequest">The page request.</param>
  /// <returns>The paged result of trade batch lookups.</returns>
  Task<PageResult<TradeBatchLookup>> GetTradeBatchesPagedAsync(
    TradeBatchCriteria criteria,
    PageRequest pageRequest);

  /// <summary>
  /// Gets trade requests for a batch.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  /// <returns>The trade request lookups.</returns>
  Task<IReadOnlyList<TradeRequestLookup>> GetTradeRequestsForBatchAsync(int tradeBatchId);

  /// <summary>
  /// Gets recurring trade requests for a portfolio.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The recurring trade request lookups.</returns>
  Task<IReadOnlyList<RecurringTradeRequestLookup>> GetRecurringTradeRequestsForPortfolioAsync(int portfolioId);

  /// <summary>
  /// Gets the instrument allocations for a recurring trade request.
  /// </summary>
  /// <param name="recurringTradeRequestId">The recurring trade request ID.</param>
  /// <returns>The recurring trade request detail lookups.</returns>
  Task<IReadOnlyList<RecurringTradeRequestDetailLookup>> GetRecurringTradeRequestDetailsAsync(
    int recurringTradeRequestId);

  /// <summary>
  /// Gets a recurring trade request entity by ID with details loaded.
  /// </summary>
  /// <param name="recurringTradeRequestId">The recurring trade request ID.</param>
  /// <returns>The recurring trade request entity, or null if not found.</returns>
  Task<RecurringTradeRequest?> GetRecurringTradeRequestEntityAsync(int recurringTradeRequestId);

  /// <summary>
  /// Gets carts for a portfolio.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The cart lookups.</returns>
  Task<IReadOnlyList<CartLookup>> GetCartsForPortfolioAsync(int portfolioId);

  /// <summary>
  /// Gets the line items for a cart.
  /// </summary>
  /// <param name="cartId">The cart ID.</param>
  /// <returns>The cart detail lookups.</returns>
  Task<IReadOnlyList<CartDetailLookup>> GetCartDetailsAsync(int cartId);

  /// <summary>
  /// Gets pending (unsubmitted or externally linked) trade requests for a portfolio.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The pending trade request lookups.</returns>
  Task<IReadOnlyList<TradeRequestLookup>> GetPendingTradeRequestsForPortfolioAsync(int portfolioId);

  /// <summary>
  /// Gets a cart entity with details for a portfolio.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The cart with details, or null if none exists.</returns>
  Task<Cart?> GetCartWithDetailsByPortfolioIdAsync(int portfolioId);
}
