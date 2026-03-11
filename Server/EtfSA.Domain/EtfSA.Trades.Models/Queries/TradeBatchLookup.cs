namespace EtfSA.Trades.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Lookup DTO for TradeBatch entity.
/// </summary>
public class TradeBatchLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="TradeBatchLookup"/> class.
  /// </summary>
  public TradeBatchLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="TradeBatchLookup"/> class from a TradeBatch entity.
  /// </summary>
  /// <param name="tradeBatch">The trade batch entity.</param>
  public TradeBatchLookup(TradeBatch tradeBatch)
  {
    TradeBatchId = tradeBatch.TradeBatchId;
    PortfolioId = tradeBatch.PortfolioId;
    TradeTypeName = tradeBatch.TradeType?.TradeTypeName ?? string.Empty;
    PaymentMethodName = tradeBatch.PaymentMethod?.PaymentMethodName;
    SubmittedDateTime = tradeBatch.SubmittedDateTime;
    CreatedDate = tradeBatch.CreatedDate;
    CancelledDateTime = tradeBatch.CancelledDateTime;
    IsSubmitted = tradeBatch.IsSubmitted;
    IsCancelled = tradeBatch.IsCancelled;
    TradeRequestCount = tradeBatch.TradeRequests.Count;
  }

  /// <summary>
  /// Gets or sets the trade batch ID.
  /// </summary>
  public int TradeBatchId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio ID.
  /// </summary>
  public int PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets the trade type name.
  /// </summary>
  [Display(Name = "Trade Type")]
  public string TradeTypeName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the payment method name.
  /// </summary>
  [Display(Name = "Payment Method")]
  public string? PaymentMethodName { get; set; }

  /// <summary>
  /// Gets or sets when the batch was submitted.
  /// </summary>
  [Display(Name = "Submitted")]
  public DateTime? SubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets when the batch was created.
  /// </summary>
  [Display(Name = "Created")]
  public DateTime CreatedDate { get; set; }

  /// <summary>
  /// Gets or sets when the batch was cancelled.
  /// </summary>
  [Display(Name = "Cancelled")]
  public DateTime? CancelledDateTime { get; set; }

  /// <summary>
  /// Gets or sets whether this batch has been submitted.
  /// </summary>
  public bool IsSubmitted { get; set; }

  /// <summary>
  /// Gets or sets whether this batch has been cancelled.
  /// </summary>
  public bool IsCancelled { get; set; }

  /// <summary>
  /// Gets or sets the number of trade requests in the batch.
  /// </summary>
  [Display(Name = "Requests")]
  public int TradeRequestCount { get; set; }
}
