namespace EtfSA.Trades.Contracts.Services;

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Trades.Contracts.Dtos;

/// <summary>
/// Orchestrates debit order (recurring trade request) operations
/// including TAU contribution queries and local record management.
/// </summary>
public interface IDebitOrderOrchestrationService
{
  /// <summary>
  /// Gets current debit order details for a portfolio — from local unsent records or TAU active contribution.
  /// </summary>
  Task<RecurringTradeRequestResponse?> GetDebitOrderDetailsAsync(
    int investorId, int portfolioTypeId, CancellationToken cancellationToken);

  /// <summary>
  /// Creates or updates a recurring trade request with the given instruments.
  /// Handles three-tier logic: reuse unsent → terminate active → create new.
  /// </summary>
  Task<ApiResponse> CreateDebitOrderAsync(RecurringTradeRequestPostRequest request, CancellationToken cancellationToken);

  /// <summary>
  /// Cancels (removes) an instrument from a recurring trade request.
  /// </summary>
  Task<ApiResponse> CancelDebitOrderInstrumentAsync(RecurringTradeRequestCancelRequest request, CancellationToken cancellationToken);

  /// <summary>
  /// Gets the list of allowed debit order collection days.
  /// </summary>
  List<DebitOrderDayResponse> GetAllowedDays();

  /// <summary>
  /// Gets historical debit orders from TAU (recurring + lump-sum contributions).
  /// </summary>
  Task<List<TauDebitOrderResponse>> GetHistoricalDebitOrdersAsync(
    int investorId, int portfolioTypeId, CancellationToken cancellationToken);
}
