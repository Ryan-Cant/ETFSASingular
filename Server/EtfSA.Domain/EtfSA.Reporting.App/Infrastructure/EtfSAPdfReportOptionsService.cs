namespace EtfSA.Reporting.App.Infrastructure;

using Neo.Reporting.Pdf;
using Neo.Reporting.Pdf.Options;

/// <summary>
/// Configures default PDF report options for EtfSA reports.
/// </summary>
public class EtfSAPdfReportOptionsService : IPdfReportOptionsService
{
  /// <inheritdoc />
  public void ConfigureOptions(PdfReportOptions options)
  {
    options.Margins.Top = 10;
    options.Margins.Bottom = 10;
    options.Margins.Left = 10;
    options.Margins.Right = 10;
  }
}
