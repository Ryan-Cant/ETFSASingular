namespace EtfSA.Trades.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models;
using EtfSA.Trades.Models.Models;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Service implementation for trade query operations.
/// </summary>
/// <param name="tradesDbContext">The trades database context.</param>
public class TradesQueryService(
  TradesDbContext tradesDbContext
) : ITradesQueryService
{
  private readonly TradesDbContext tradesDbContext = tradesDbContext;

  /// <inheritdoc/>
  public async Task<TradeBatch?> GetTradeBatchAsync(int tradeBatchId)
  {
    return await this.tradesDbContext.TradeBatches
      .AsNoTracking()
      .FirstOrDefaultAsync(b => b.TradeBatchId == tradeBatchId)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public Task<PageResult<TradeBatchLookup>> GetTradeBatchesPagedAsync(
    TradeBatchCriteria criteria,
    PageRequest pageRequest)
  {
    var query = this.tradesDbContext.TradeBatches
      .AsNoTracking()
      .Include(tradeBatch => tradeBatch.TradeType)
      .Include(tradeBatch => tradeBatch.PaymentMethod)
      .Include(tradeBatch => tradeBatch.TradeRequests)
      .Where(criteria.MatchesCriteria())
      .OrderByDescending(tradeBatch => tradeBatch.CreatedDate)
      .Select(tradeBatch => new TradeBatchLookup(tradeBatch));

    return query.ToPageAsync(pageRequest);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<TradeRequestLookup>>
    GetTradeRequestsForBatchAsync(int tradeBatchId)
  {
    return await this.tradesDbContext.TradeRequests
      .AsNoTracking()
      .Include(tradeRequest => tradeRequest.Instrument)
      .Where(tradeRequest => tradeRequest.TradeBatchId == tradeBatchId)
      .OrderBy(tradeRequest => tradeRequest.RequestDateTime)
      .Select(tradeRequest => new TradeRequestLookup(tradeRequest))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<RecurringTradeRequestLookup>>
    GetRecurringTradeRequestsForPortfolioAsync(int portfolioId)
  {
    return await this.tradesDbContext.RecurringTradeRequests
      .AsNoTracking()
      .Include(recurringRequest => recurringRequest.DebitOrderFrequency)
      .Include(recurringRequest
        => recurringRequest.RecurringTradeRequestDetails)
      .Where(recurringRequest
        => recurringRequest.PortfolioId == portfolioId)
      .OrderByDescending(recurringRequest
        => recurringRequest.StartDate)
      .Select(recurringRequest
        => new RecurringTradeRequestLookup(recurringRequest))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<RecurringTradeRequestDetailLookup>>
    GetRecurringTradeRequestDetailsAsync(int recurringTradeRequestId)
  {
    return await this.tradesDbContext.RecurringTradeRequestDetails
      .AsNoTracking()
      .Include(detail => detail.Instrument)
      .Where(detail
        => detail.RecurringTradeRequestId == recurringTradeRequestId)
      .OrderBy(detail => detail.Instrument!.InstrumentName)
      .Select(detail => new RecurringTradeRequestDetailLookup(detail))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<RecurringTradeRequest?>
    GetRecurringTradeRequestEntityAsync(int recurringTradeRequestId)
  {
    return await this.tradesDbContext.RecurringTradeRequests
      .Include(r => r.RecurringTradeRequestDetails)
      .FirstOrDefaultAsync(r => r.RecurringTradeRequestId == recurringTradeRequestId)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<CartLookup>>
    GetCartsForPortfolioAsync(int portfolioId)
  {
    return await this.tradesDbContext.Carts
      .AsNoTracking()
      .Include(cart => cart.SourceOfFunds)
      .Include(cart => cart.CartDetails)
      .Where(cart => cart.PortfolioId == portfolioId)
      .OrderByDescending(cart => cart.CartId)
      .Select(cart => new CartLookup(cart))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<CartDetailLookup>>
    GetCartDetailsAsync(int cartId)
  {
    return await this.tradesDbContext.CartDetails
      .AsNoTracking()
      .Include(detail => detail.Instrument)
      .Where(detail => detail.CartId == cartId)
      .OrderBy(detail => detail.Instrument!.InstrumentName)
      .Select(detail => new CartDetailLookup(detail))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<IReadOnlyList<TradeRequestLookup>>
    GetPendingTradeRequestsForPortfolioAsync(int portfolioId)
  {
    return await this.tradesDbContext.TradeRequests
      .AsNoTracking()
      .Include(tr => tr.Instrument)
      .Include(tr => tr.TradeBatch)
      .Where(tr =>
        tr.TradeBatch!.PortfolioId == portfolioId
        && tr.CancelledDateTime == null
        && (tr.SelfLink != null || tr.SubmittedDateTime == null))
      .OrderBy(tr => tr.RequestDateTime)
      .Select(tr => new TradeRequestLookup(tr))
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<Cart?> GetCartWithDetailsByPortfolioIdAsync(int portfolioId)
  {
    return await this.tradesDbContext.Carts
      .Include(c => c.CartDetails)
      .Where(c => c.PortfolioId == portfolioId)
      .OrderByDescending(c => c.CartId)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);
  }
}
