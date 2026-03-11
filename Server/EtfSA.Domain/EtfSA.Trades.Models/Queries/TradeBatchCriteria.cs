namespace EtfSA.Trades.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Criteria for filtering trade batches.
/// </summary>
public class TradeBatchCriteria
{
  /// <summary>
  /// Gets or sets the trade batch ID to filter by.
  /// </summary>
  public int? TradeBatchId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio ID to filter by.
  /// </summary>
  public int? PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets the trade type ID to filter by.
  /// </summary>
  public int? TradeTypeId { get; set; }

  /// <summary>
  /// Gets or sets the payment method ID to filter by.
  /// </summary>
  public int? PaymentMethodId { get; set; }

  /// <summary>
  /// Gets or sets the start date to filter by.
  /// </summary>
  public DateTime? FromDate { get; set; }

  /// <summary>
  /// Gets or sets the end date to filter by.
  /// </summary>
  public DateTime? ToDate { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by submitted status.
  /// </summary>
  public bool? IsSubmitted { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by cancelled status.
  /// </summary>
  public bool? IsCancelled { get; set; }

  /// <summary>
  /// Returns an expression that matches trade batches based on the criteria.
  /// </summary>
  /// <returns>The filter expression.</returns>
  public Expression<Func<TradeBatch, bool>> MatchesCriteria()
  {
    return batch =>
      (this.TradeBatchId == null || batch.TradeBatchId == this.TradeBatchId)
      && (this.PortfolioId == null || batch.PortfolioId == this.PortfolioId)
      && (this.TradeTypeId == null || batch.TradeTypeId == this.TradeTypeId)
      && (this.PaymentMethodId == null || batch.PaymentMethodId == this.PaymentMethodId)
      && (this.FromDate == null || batch.CreatedDate >= this.FromDate)
      && (this.ToDate == null || batch.CreatedDate <= this.ToDate)
      && (this.IsSubmitted == null
        || (this.IsSubmitted.Value && batch.SubmittedDateTime != null)
        || (!this.IsSubmitted.Value && batch.SubmittedDateTime == null))
      && (this.IsCancelled == null
        || (this.IsCancelled.Value && batch.CancelledDateTime != null)
        || (!this.IsCancelled.Value && batch.CancelledDateTime == null));
  }
}
