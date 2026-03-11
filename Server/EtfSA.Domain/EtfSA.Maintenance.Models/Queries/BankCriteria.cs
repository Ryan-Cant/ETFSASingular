namespace EtfSA.Maintenance.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Criteria for filtering Bank entities.
/// </summary>
public class BankCriteria
{
  /// <summary>
  /// Gets or sets the filter text.
  /// </summary>
  public string? FilterText { get; set; }

  /// <summary>
  /// Gets or sets the bank ID filter.
  /// </summary>
  public int? BankId { get; set; }

  /// <summary>
  /// Gets an expression that matches the criteria.
  /// </summary>
  /// <returns>An expression that can be used to filter banks.</returns>
  public Expression<Func<Bank, bool>> MatchesCriteria()
  {
    return bank =>
      (this.BankId == null || bank.BankId == this.BankId)
      && (string.IsNullOrWhiteSpace(this.FilterText)
        || bank.BankName.ToLower().Contains(this.FilterText.Trim().ToLower())
        || bank.DefaultBranchCode.ToLower().Contains(this.FilterText.Trim().ToLower()));
  }
}
