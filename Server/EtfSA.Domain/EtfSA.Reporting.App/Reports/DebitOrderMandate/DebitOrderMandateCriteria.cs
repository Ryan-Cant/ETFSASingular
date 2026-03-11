namespace EtfSA.Reporting.App.Reports.DebitOrderMandate;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Criteria for the Debit Order Mandate report.
/// Requires the TAU contract number, self-link URL, and investor ID.
/// </summary>
public class DebitOrderMandateCriteria
{
  /// <summary>
  /// Gets or sets the TAU contract number.
  /// </summary>
  [Required]
  public string ContractNo { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the TAU self-link URL for the specific debit order.
  /// </summary>
  [Required]
  public string SelfLink { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the investor ID (primary key).
  /// </summary>
  [Required]
  public int InvestorId { get; set; }
}
