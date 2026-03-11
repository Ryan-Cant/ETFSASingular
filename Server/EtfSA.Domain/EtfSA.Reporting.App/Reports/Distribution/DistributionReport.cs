namespace EtfSA.Reporting.App.Reports.Distribution;

using Neo.Reporting;

/// <summary>
/// Distribution report — provides distribution data for on-screen viewing and Excel export.
/// PDF is disabled; data and Excel downloads are enabled without role restrictions.
/// </summary>
public class DistributionReport
  : ReportBase<DistributionReportBuilder, DistributionReportCriteria, DistributionReportModel>
{
  /// <inheritdoc />
  public override string ReportName => "Distribution";

  /// <inheritdoc />
  public override bool EnablePdfDownload => false;

  /// <inheritdoc />
  public override bool EnableExcelDownload => true;

  /// <inheritdoc />
  public override bool EnableDataDownload => true;
}
