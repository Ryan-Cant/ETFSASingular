namespace EtfSA.Trades.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TrackableEntities.Common.Core;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models;
using EtfSA.Trades.Models.Models;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Service implementation for trade command operations.
/// </summary>
/// <param name="tradesDbContext">The trades database context.</param>
public class TradesCommandService(
  TradesDbContext tradesDbContext
) : ITradesCommandService
{
  private readonly TradesDbContext tradesDbContext = tradesDbContext;

  /// <inheritdoc/>
  public async Task<TradeBatchLookup?> SaveTradeBatchAsync(TradeBatch tradeBatch)
  {
    if (tradeBatch.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteTradeBatchAsync(tradeBatch.TradeBatchId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateTradeBatchAsync(tradeBatch).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteTradeBatchAsync(int tradeBatchId)
  {
    TradeBatch tradeBatch = await this.tradesDbContext.TradeBatches
      .FirstOrDefaultAsync(batch => batch.TradeBatchId == tradeBatchId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"TradeBatch with ID {tradeBatchId} not found.");

    this.tradesDbContext.TradeBatches.Remove(tradeBatch);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task CancelTradeBatchAsync(int tradeBatchId, string reason)
  {
    TradeBatch tradeBatch = await this.tradesDbContext.TradeBatches
      .Include(batch => batch.TradeRequests)
      .FirstOrDefaultAsync(batch => batch.TradeBatchId == tradeBatchId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"TradeBatch with ID {tradeBatchId} not found.");

    DateTime cancelledAt = DateTime.UtcNow;

    tradeBatch.CancelledDateTime = cancelledAt;
    tradeBatch.CancelledReason = reason;

    foreach (TradeRequest request in tradeBatch.TradeRequests)
    {
      request.CancelledDateTime = cancelledAt;
      request.CancelledReason = reason;
    }

    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<TradeRequestLookup?> SaveTradeRequestAsync(TradeRequest tradeRequest)
  {
    if (tradeRequest.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteTradeRequestAsync(tradeRequest.TradeRequestId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateTradeRequestAsync(tradeRequest).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteTradeRequestAsync(int tradeRequestId)
  {
    TradeRequest tradeRequest = await this.tradesDbContext.TradeRequests
      .FirstOrDefaultAsync(request => request.TradeRequestId == tradeRequestId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"TradeRequest with ID {tradeRequestId} not found.");

    this.tradesDbContext.TradeRequests.Remove(tradeRequest);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<RecurringTradeRequestLookup?> SaveRecurringTradeRequestAsync(
    RecurringTradeRequest recurringTradeRequest)
  {
    if (recurringTradeRequest.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteRecurringTradeRequestAsync(recurringTradeRequest.RecurringTradeRequestId)
        .ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateRecurringTradeRequestAsync(recurringTradeRequest)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteRecurringTradeRequestAsync(int recurringTradeRequestId)
  {
    RecurringTradeRequest recurringTradeRequest = await this.tradesDbContext.RecurringTradeRequests
      .FirstOrDefaultAsync(request => request.RecurringTradeRequestId == recurringTradeRequestId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"RecurringTradeRequest with ID {recurringTradeRequestId} not found.");

    this.tradesDbContext.RecurringTradeRequests.Remove(recurringTradeRequest);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteRecurringTradeRequestDetailAsync(int recurringTradeRequestDetailId)
  {
    RecurringTradeRequestDetail detail = await this.tradesDbContext.RecurringTradeRequestDetails
      .FirstOrDefaultAsync(detail => detail.RecurringTradeRequestDetailId == recurringTradeRequestDetailId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"RecurringTradeRequestDetail with ID {recurringTradeRequestDetailId} not found.");

    this.tradesDbContext.RecurringTradeRequestDetails.Remove(detail);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<CartLookup?> SaveCartAsync(Cart cart)
  {
    if (cart.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteCartAsync(cart.CartId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateCartAsync(cart).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteCartAsync(int cartId)
  {
    Cart cart = await this.tradesDbContext.Carts
      .FirstOrDefaultAsync(cart => cart.CartId == cartId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"Cart with ID {cartId} not found.");

    this.tradesDbContext.Carts.Remove(cart);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<CartDetailLookup?> SaveCartDetailAsync(CartDetail cartDetail)
  {
    if (cartDetail.TrackingState == TrackingState.Deleted)
    {
      await this.DeleteCartDetailAsync(cartDetail.CartDetailId).ConfigureAwait(false);
      return null;
    }

    return await this.InsertOrUpdateCartDetailAsync(cartDetail).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteCartDetailAsync(int cartDetailId)
  {
    CartDetail cartDetail = await this.tradesDbContext.CartDetails
      .FirstOrDefaultAsync(detail => detail.CartDetailId == cartDetailId)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException(
        $"CartDetail with ID {cartDetailId} not found.");

    this.tradesDbContext.CartDetails.Remove(cartDetail);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task UpsertCartAsync(
    int portfolioId,
    int? sourceOfFundsId,
    string? sourceOfFundsDescription,
    int investmentType,
    int paymentMethodId,
    int? debitOrderDay,
    IReadOnlyList<(int InstrumentId, decimal Amount)> details)
  {
    var cart = await this.tradesDbContext.Carts
      .Include(cartEntity => cartEntity.CartDetails)
      .Where(cartEntity => cartEntity.PortfolioId == portfolioId)
      .OrderByDescending(cartEntity => cartEntity.CartId)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);

    if (cart == null)
    {
      cart = new Cart
      {
        PortfolioId = portfolioId,
        SourceOfFundsId = sourceOfFundsId,
        SourceOfFundsDescription = sourceOfFundsDescription,
        InvestmentType = investmentType,
        PaymentMethodId = paymentMethodId,
        DebitOrderDay = debitOrderDay,
        CartDetails = details.Select(detail => new CartDetail
        {
          InstrumentId = detail.InstrumentId,
          Amount = detail.Amount,
        }).ToList(),
      };

      this.tradesDbContext.Carts.Add(cart);
    }
    else
    {
      cart.SourceOfFundsId = sourceOfFundsId;
      cart.SourceOfFundsDescription = sourceOfFundsDescription;
      cart.InvestmentType = investmentType;
      cart.PaymentMethodId = paymentMethodId;
      cart.DebitOrderDay = debitOrderDay;

      // Merge details by InstrumentId (matching VB upsert behaviour — does not remove missing).
      foreach (var incoming in details)
      {
        var existing = cart.CartDetails
          .FirstOrDefault(detail => detail.InstrumentId == incoming.InstrumentId);

        if (existing != null)
        {
          existing.Amount = incoming.Amount;
        }
        else
        {
          cart.CartDetails.Add(new CartDetail
          {
            InstrumentId = incoming.InstrumentId,
            Amount = incoming.Amount,
          });
        }
      }
    }

    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteCartDetailByInstrumentAsync(int portfolioId, int? instrumentId)
  {
    var cart = await this.tradesDbContext.Carts
      .Include(cartEntity => cartEntity.CartDetails)
      .Where(cartEntity => cartEntity.PortfolioId == portfolioId)
      .OrderByDescending(cartEntity => cartEntity.CartId)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);

    if (cart == null)
    {
      return;
    }

    if (instrumentId != null)
    {
      var detail = cart.CartDetails
        .FirstOrDefault(cartDetail => cartDetail.InstrumentId == instrumentId.Value);

      if (detail != null)
      {
        this.tradesDbContext.CartDetails.Remove(detail);
      }
    }
    else
    {
      this.tradesDbContext.CartDetails.RemoveRange(cart.CartDetails);
    }

    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  private async Task<TradeBatchLookup> InsertOrUpdateTradeBatchAsync(TradeBatch tradeBatch)
  {
    this.tradesDbContext.ApplyChanges(tradeBatch);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.tradesDbContext.AcceptChanges(tradeBatch);

    TradeBatch saved = await this.tradesDbContext.TradeBatches
      .Include(batch => batch.TradeType)
      .Include(batch => batch.PaymentMethod)
      .Include(batch => batch.TradeRequests)
      .FirstAsync(batch => batch.TradeBatchId == tradeBatch.TradeBatchId)
      .ConfigureAwait(false);

    return new TradeBatchLookup(saved);
  }

  private async Task<TradeRequestLookup> InsertOrUpdateTradeRequestAsync(TradeRequest tradeRequest)
  {
    this.tradesDbContext.ApplyChanges(tradeRequest);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.tradesDbContext.AcceptChanges(tradeRequest);

    TradeRequest saved = await this.tradesDbContext.TradeRequests
      .Include(request => request.Instrument)
      .FirstAsync(request => request.TradeRequestId == tradeRequest.TradeRequestId)
      .ConfigureAwait(false);

    return new TradeRequestLookup(saved);
  }

  private async Task<RecurringTradeRequestLookup> InsertOrUpdateRecurringTradeRequestAsync(
    RecurringTradeRequest recurringTradeRequest)
  {
    this.tradesDbContext.ApplyChanges(recurringTradeRequest);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.tradesDbContext.AcceptChanges(recurringTradeRequest);

    RecurringTradeRequest saved = await this.tradesDbContext.RecurringTradeRequests
      .Include(request => request.DebitOrderFrequency)
      .Include(request => request.RecurringTradeRequestDetails)
      .FirstAsync(request => request.RecurringTradeRequestId == recurringTradeRequest.RecurringTradeRequestId)
      .ConfigureAwait(false);

    return new RecurringTradeRequestLookup(saved);
  }

  private async Task<CartLookup> InsertOrUpdateCartAsync(Cart cart)
  {
    this.tradesDbContext.ApplyChanges(cart);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.tradesDbContext.AcceptChanges(cart);

    Cart saved = await this.tradesDbContext.Carts
      .Include(cartEntity => cartEntity.SourceOfFunds)
      .Include(cartEntity => cartEntity.CartDetails)
      .FirstAsync(cartEntity => cartEntity.CartId == cart.CartId)
      .ConfigureAwait(false);

    return new CartLookup(saved);
  }

  private async Task<CartDetailLookup> InsertOrUpdateCartDetailAsync(CartDetail cartDetail)
  {
    this.tradesDbContext.ApplyChanges(cartDetail);
    await this.tradesDbContext.SaveChangesAsync().ConfigureAwait(false);
    this.tradesDbContext.AcceptChanges(cartDetail);

    CartDetail saved = await this.tradesDbContext.CartDetails
      .Include(detail => detail.Instrument)
      .FirstAsync(detail => detail.CartDetailId == cartDetail.CartDetailId)
      .ConfigureAwait(false);

    return new CartDetailLookup(saved);
  }
}
