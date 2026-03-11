namespace EtfSA.Reporting.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Reporting.Contracts.Dtos;

/// <summary>
/// Service interface for querying distribution data from the TAU database.
/// </summary>
public interface IDistributionQueryService
{
  /// <summary>
  /// Gets the distribution list for an investor by portfolio type.
  /// Data originates from the TAU database transaction_summary_report.
  /// </summary>
  Task<List<DistributionDto>> GetDistributionsAsync(int portfolioTypeId, int investorId);
}
