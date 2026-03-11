namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for source of funds lookups.
/// </summary>
[Route("api/SourceOfFunds")]
[ApiController]
[Authorize]
public class SourceOfFundsLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the list of source of funds options.
  /// </summary>
  /// <returns>The source of funds list.</returns>
  [HttpGet("GetSourceOfFundsList")]
  public Task<IReadOnlyList<SourceOfFundsLookup>> GetSourceOfFundsList()
    => this.maintenanceQueryService.GetSourceOfFundsLookupsAsync();
}
