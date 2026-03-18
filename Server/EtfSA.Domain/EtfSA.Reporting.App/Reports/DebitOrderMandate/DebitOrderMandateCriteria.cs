namespace EtfSA.Reporting.App.Reports.DebitOrderMandate;

/// <summary>
/// Criteria for the Debit Order Mandate report.
/// Requires the TAU contract number, self-link URL, and investor ID.
/// </summary>
public class DebitOrderMandateCriteria
{
  /// <summary>
  /// Gets or sets the TAU contract number.
  /// </summary>
  public required string ContractNo { get; set; }

  /// <summary>
  /// Gets or sets the TAU self-link URL for the specific debit order.
  /// </summary>
  public required string SelfLink { get; set; }

  /// <summary>
  /// Gets or sets the investor ID (primary key).
  /// </summary>
  public required int InvestorId { get; set; }
}
