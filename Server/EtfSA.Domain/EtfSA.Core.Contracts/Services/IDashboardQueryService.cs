namespace EtfSA.Core.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Contracts.Dtos;

/// <summary>
/// Query service for dashboard statistics.
/// </summary>
public interface IDashboardQueryService
{
  /// <summary>Returns aggregated statistics for the admin dashboard.</summary>
  Task<DashboardStatsDto> GetDashboardStatsAsync();
}
