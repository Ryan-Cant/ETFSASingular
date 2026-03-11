namespace EtfSA.Reporting.App.Reports.Investors;

using System;

/// <summary>
/// Model for a single row in the Investors report.
/// Columns based on typical investor report fields from the rptInvestorReport stored procedure.
/// </summary>
public class InvestorReportRow
{
  public int InvestorId { get; set; }

  public string FirstName { get; set; } = string.Empty;

  public string Surname { get; set; } = string.Empty;

  public string IDNumber { get; set; } = string.Empty;

  public string Email { get; set; } = string.Empty;

  public string CellNo { get; set; } = string.Empty;

  public string Status { get; set; } = string.Empty;

  public DateTime? RegistrationDate { get; set; }

  public string PortfolioTypes { get; set; } = string.Empty;
}
