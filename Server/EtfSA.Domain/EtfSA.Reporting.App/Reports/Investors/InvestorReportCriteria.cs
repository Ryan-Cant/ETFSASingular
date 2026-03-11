namespace EtfSA.Reporting.App.Reports.Investors;

/// <summary>
/// Criteria for the Investors report. Matches VB InvestorCriteria with optional status filter.
/// </summary>
public class InvestorReportCriteria
{
  /// <summary>
  /// Gets or sets the optional investor status ID filter.
  /// When null, all investor statuses are included.
  /// </summary>
  public int? InvestorStatusId { get; set; }
}
