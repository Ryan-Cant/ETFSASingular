namespace EtfSA.Reporting.App.Reports.Investors;

using Neo.Reporting;

/// <summary>
/// Investors report — admin grid report backed by the RptProcs.rptInvestorReport stored procedure.
/// Supports data viewing and Excel export.
/// </summary>
public class InvestorsReport
  : ReportBase<InvestorReportBuilder, InvestorReportCriteria, InvestorReportModel>
{
  /// <inheritdoc />
  public override string ReportName => "Investors Report";

  /// <inheritdoc />
  public override bool EnablePdfDownload => false;

  /// <inheritdoc />
  public override bool EnableExcelDownload => true;

  /// <inheritdoc />
  public override bool EnableDataDownload => true;
}
