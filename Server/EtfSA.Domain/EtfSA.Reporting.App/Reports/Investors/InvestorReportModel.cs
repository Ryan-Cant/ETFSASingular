namespace EtfSA.Reporting.App.Reports.Investors;

using System.Collections.Generic;

/// <summary>
/// Report model wrapping the list of investor rows.
/// </summary>
public class InvestorReportModel
{
  /// <summary>
  /// Gets or sets the investor report rows.
  /// </summary>
  public List<InvestorReportRow> Investors { get; set; } = new();
}
