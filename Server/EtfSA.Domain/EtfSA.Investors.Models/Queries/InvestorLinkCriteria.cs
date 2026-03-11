namespace EtfSA.Investors.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Criteria for filtering investor links.
/// </summary>
public class InvestorLinkCriteria
{
  /// <summary>
  /// Gets or sets the investor ID to filter by.
  /// </summary>
  public int? InvestorId { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by authorised person status.
  /// </summary>
  public bool? IsAuthorisedPerson { get; set; }

  /// <summary>
  /// Returns an expression that matches investor links based on the criteria.
  /// </summary>
  /// <returns>The filter expression.</returns>
  public Expression<Func<InvestorLink, bool>> MatchesCriteria()
  {
    return link =>
      (this.InvestorId == null || link.InvestorId == this.InvestorId)
      && (this.IsAuthorisedPerson == null || link.IsAuthorisedPerson == this.IsAuthorisedPerson);
  }
}
