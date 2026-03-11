namespace EtfSA.Reporting.App.Reports.Distribution;

using System.Collections.Generic;

/// <summary>
/// Report model containing the distribution data for rendering.
/// </summary>
public class DistributionReportModel
{
  /// <summary>
  /// Gets or sets the list of distribution records.
  /// </summary>
  public List<EtfSA.Reporting.Contracts.Dtos.DistributionDto> Distributions { get; set; } = new();
}
