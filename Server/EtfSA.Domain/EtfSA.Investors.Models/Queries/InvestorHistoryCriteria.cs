namespace EtfSA.Investors.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Criteria for filtering investor history records.
/// </summary>
public class InvestorHistoryCriteria
{
  /// <summary>
  /// Gets or sets the investor ID to filter by.
  /// </summary>
  public int? InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the change status to filter by.
  /// </summary>
  public int? ChangeStatus { get; set; }

  /// <summary>
  /// Gets or sets the ID number to filter by.
  /// </summary>
  public string? IDNo { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by authorised records only.
  /// </summary>
  public bool? Authorised { get; set; }

  /// <summary>
  /// Returns an expression that matches investor history records based on the criteria.
  /// </summary>
  /// <returns>The filter expression.</returns>
  public Expression<Func<InvestorHistory, bool>> MatchesCriteria()
  {
    return history =>
      (this.InvestorId == null || history.InvestorId == this.InvestorId)
      && (this.ChangeStatus == null || history.ChangeStatus == this.ChangeStatus)
      && (string.IsNullOrWhiteSpace(this.IDNo)
        || (history.IDNo != null && history.IDNo == this.IDNo))
      && (this.Authorised == null
        || (this.Authorised.Value && history.UserIDAuthorised != null)
        || (!this.Authorised.Value && history.UserIDAuthorised == null));
  }
}
