namespace EtfSA.Reporting.App.Reports.Distribution;

/// <summary>
/// Criteria for the Distribution report.
/// </summary>
public class DistributionReportCriteria
{
  /// <summary>
  /// Gets or sets the portfolio type ID.
  /// </summary>
  public int PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  public int InvestorId { get; set; }
}
