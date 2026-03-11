namespace EtfSA.Trades.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Trades.Models.Models;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Service interface for trade command operations.
/// </summary>
public interface ITradesCommandService
{
  /// <summary>
  /// Saves a trade batch (insert or update).
  /// </summary>
  /// <param name="tradeBatch">The trade batch to save.</param>
  /// <returns>The saved trade batch lookup, or null if deleted.</returns>
  Task<TradeBatchLookup?> SaveTradeBatchAsync(TradeBatch tradeBatch);

  /// <summary>
  /// Deletes a trade batch by ID.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  Task DeleteTradeBatchAsync(int tradeBatchId);

  /// <summary>
  /// Cancels a trade batch and all its child requests.
  /// </summary>
  /// <param name="tradeBatchId">The trade batch ID.</param>
  /// <param name="reason">The reason for cancellation.</param>
  Task CancelTradeBatchAsync(int tradeBatchId, string reason);

  /// <summary>
  /// Saves a trade request (insert or update).
  /// </summary>
  /// <param name="tradeRequest">The trade request to save.</param>
  /// <returns>The saved trade request lookup, or null if deleted.</returns>
  Task<TradeRequestLookup?> SaveTradeRequestAsync(TradeRequest tradeRequest);

  /// <summary>
  /// Deletes a trade request by ID.
  /// </summary>
  /// <param name="tradeRequestId">The trade request ID.</param>
  Task DeleteTradeRequestAsync(int tradeRequestId);

  /// <summary>
  /// Saves a recurring trade request (insert or update).
  /// </summary>
  /// <param name="recurringTradeRequest">The recurring trade request to save.</param>
  /// <returns>The saved recurring trade request lookup, or null if deleted.</returns>
  Task<RecurringTradeRequestLookup?> SaveRecurringTradeRequestAsync(RecurringTradeRequest recurringTradeRequest);

  /// <summary>
  /// Deletes a recurring trade request by ID.
  /// </summary>
  /// <param name="recurringTradeRequestId">The recurring trade request ID.</param>
  Task DeleteRecurringTradeRequestAsync(int recurringTradeRequestId);

  /// <summary>
  /// Deletes a recurring trade request detail by ID.
  /// </summary>
  /// <param name="recurringTradeRequestDetailId">The recurring trade request detail ID.</param>
  Task DeleteRecurringTradeRequestDetailAsync(int recurringTradeRequestDetailId);

  /// <summary>
  /// Saves a cart (insert or update).
  /// </summary>
  /// <param name="cart">The cart to save.</param>
  /// <returns>The saved cart lookup, or null if deleted.</returns>
  Task<CartLookup?> SaveCartAsync(Cart cart);

  /// <summary>
  /// Deletes a cart by ID.
  /// </summary>
  /// <param name="cartId">The cart ID.</param>
  Task DeleteCartAsync(int cartId);

  /// <summary>
  /// Saves a cart detail (insert or update).
  /// </summary>
  /// <param name="cartDetail">The cart detail to save.</param>
  /// <returns>The saved cart detail lookup, or null if deleted.</returns>
  Task<CartDetailLookup?> SaveCartDetailAsync(CartDetail cartDetail);

  /// <summary>
  /// Deletes a cart detail by ID.
  /// </summary>
  /// <param name="cartDetailId">The cart detail ID.</param>
  Task DeleteCartDetailAsync(int cartDetailId);

  /// <summary>
  /// Upserts a cart for a portfolio with the provided details (merge pattern matching VB behaviour).
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <param name="sourceOfFundsId">The source of funds ID.</param>
  /// <param name="sourceOfFundsDescription">Additional source of funds description.</param>
  /// <param name="investmentType">The investment type.</param>
  /// <param name="paymentMethodId">The payment method ID.</param>
  /// <param name="debitOrderDay">The debit order day of month.</param>
  /// <param name="details">The cart detail instrument/amount pairs.</param>
  Task UpsertCartAsync(
    int portfolioId,
    int? sourceOfFundsId,
    string? sourceOfFundsDescription,
    int investmentType,
    int paymentMethodId,
    int? debitOrderDay,
    IReadOnlyList<(int InstrumentId, decimal Amount)> details);

  /// <summary>
  /// Deletes a cart detail by portfolio and instrument ID.
  /// If instrumentId is null, all details for the cart are removed.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <param name="instrumentId">The instrument ID, or null to clear all.</param>
  Task DeleteCartDetailByInstrumentAsync(int portfolioId, int? instrumentId);
}
