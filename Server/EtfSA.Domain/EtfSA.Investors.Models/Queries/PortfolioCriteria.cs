namespace EtfSA.Investors.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Criteria for filtering portfolios.
/// </summary>
public class PortfolioCriteria
{
  /// <summary>
  /// Gets or sets the portfolio ID to filter by.
  /// </summary>
  public int? PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID to filter by.
  /// </summary>
  public int? InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type ID to filter by.
  /// </summary>
  public int? PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by active portfolios only.
  /// </summary>
  public bool? IsActive { get; set; }

  /// <summary>
  /// Returns an expression that matches portfolios based on the criteria.
  /// </summary>
  /// <returns>The filter expression.</returns>
  public Expression<Func<Portfolio, bool>> MatchesCriteria()
  {
    return portfolio =>
      (this.PortfolioId == null || portfolio.PortfolioId == this.PortfolioId)
      && (this.InvestorId == null || portfolio.InvestorId == this.InvestorId)
      && (this.PortfolioTypeId == null || portfolio.PortfolioTypeId == this.PortfolioTypeId)
      && (this.IsActive == null
        || (this.IsActive.Value && portfolio.ClosedDate == null)
        || (!this.IsActive.Value && portfolio.ClosedDate != null));
  }
}
