namespace EtfSA.Core.Api.Controllers;

using System.Threading.Tasks;
using EtfSA.Core.Contracts.Dtos;
using EtfSA.Core.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles dashboard read operations.
/// </summary>
[ApiController]
[Route("api/admin")]
[Authorize]
public class DashboardQueryController(IDashboardQueryService dashboardQueryService) : ControllerBase
{
  /// <summary>Returns aggregated statistics for the admin dashboard.</summary>
  [HttpGet("dashboard")]
  public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
  {
    var stats = await dashboardQueryService.GetDashboardStatsAsync().ConfigureAwait(false);
    return Ok(stats);
  }
}
