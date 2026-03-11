namespace EtfSA.Reporting.App.Reports.Distribution;

using System;
using System.Threading.Tasks;
using Neo.Reporting;
using EtfSA.Reporting.Contracts.Services;

/// <summary>
/// Builds the distribution report model by querying the TAU stored procedure.
/// </summary>
public class DistributionReportBuilder(
  IDistributionQueryService distributionQueryService) : IReportModelBuilder<DistributionReportCriteria, DistributionReportModel>
{
  /// <inheritdoc />
  public async Task<DistributionReportModel> BuildModelAsync(
    DistributionReportCriteria criteria,
    ReportOptions reportOptions)
  {
    ArgumentNullException.ThrowIfNull(criteria);

    var distributions = await distributionQueryService
      .GetDistributionsAsync(criteria.PortfolioTypeId, criteria.InvestorId)
      .ConfigureAwait(false);

    return new DistributionReportModel
    {
      Distributions = distributions,
    };
  }
}
