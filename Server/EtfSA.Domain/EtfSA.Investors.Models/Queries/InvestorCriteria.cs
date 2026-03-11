namespace EtfSA.Investors.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Criteria for filtering investors.
/// </summary>
public class InvestorCriteria
{
  /// <summary>
  /// Gets or sets the investor ID to filter by.
  /// </summary>
  public int? InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor type ID to filter by.
  /// </summary>
  public int? InvestorTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investor status ID to filter by.
  /// </summary>
  public int? InvestorStatusId { get; set; }

  /// <summary>
  /// Gets or sets the ID number to filter by.
  /// </summary>
  public string? IDNumber { get; set; }

  /// <summary>
  /// Gets or sets the email address to filter by.
  /// </summary>
  public string? EmailAddress { get; set; }

  /// <summary>
  /// Gets or sets the filter text to search across name, ID number, and email.
  /// </summary>
  public string? FilterText { get; set; }

  /// <summary>
  /// Returns an expression that matches investors based on the criteria.
  /// </summary>
  /// <returns>The filter expression.</returns>
  public Expression<Func<Investor, bool>> MatchesCriteria()
  {
    return investor =>
      (this.InvestorId == null || investor.InvestorId == this.InvestorId)
      && (this.InvestorTypeId == null || investor.InvestorTypeId == this.InvestorTypeId)
      && (this.InvestorStatusId == null || investor.InvestorStatusId == this.InvestorStatusId)
      && (string.IsNullOrWhiteSpace(this.IDNumber)
        || investor.IDNumber == this.IDNumber)
      && (string.IsNullOrWhiteSpace(this.EmailAddress)
        || (investor.EmailAddress != null
          && investor.EmailAddress.ToLower() == this.EmailAddress.ToLower()))
      && (string.IsNullOrWhiteSpace(this.FilterText)
        || investor.FirstNames.ToLower().Contains(this.FilterText.Trim().ToLower())
        || investor.Surname.ToLower().Contains(this.FilterText.Trim().ToLower())
        || (investor.IDNumber != null
          && investor.IDNumber.Contains(this.FilterText.Trim()))
        || (investor.EmailAddress != null
          && investor.EmailAddress.ToLower().Contains(this.FilterText.Trim().ToLower())));
  }
}
