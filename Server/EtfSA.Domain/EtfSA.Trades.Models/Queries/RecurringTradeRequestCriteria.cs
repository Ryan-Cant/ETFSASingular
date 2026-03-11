namespace EtfSA.Trades.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Criteria for filtering recurring trade requests.
/// </summary>
public class RecurringTradeRequestCriteria
{
  /// <summary>
  /// Gets or sets the portfolio ID to filter by.
  /// </summary>
  public int? PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by submitted status.
  /// </summary>
  public bool? IsSubmitted { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by active status (no end date).
  /// </summary>
  public bool? IsActive { get; set; }

  /// <summary>
  /// Gets or sets the debit order frequency ID to filter by.
  /// </summary>
  public int? DebitOrderFrequencyId { get; set; }

  /// <summary>
  /// Returns an expression that matches recurring trade requests based on the criteria.
  /// </summary>
  /// <returns>The filter expression.</returns>
  public Expression<Func<RecurringTradeRequest, bool>> MatchesCriteria()
  {
    return request =>
      (this.PortfolioId == null || request.PortfolioId == this.PortfolioId)
      && (this.DebitOrderFrequencyId == null || request.DebitOrderFrequencyId == this.DebitOrderFrequencyId)
      && (this.IsSubmitted == null
        || (this.IsSubmitted.Value && request.SubmittedDateTime != null)
        || (!this.IsSubmitted.Value && request.SubmittedDateTime == null))
      && (this.IsActive == null
        || (this.IsActive.Value && request.EndDate == null)
        || (!this.IsActive.Value && request.EndDate != null));
  }
}
