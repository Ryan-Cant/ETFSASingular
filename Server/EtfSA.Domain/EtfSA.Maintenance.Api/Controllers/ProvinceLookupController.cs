namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for province lookups.
/// </summary>
[Route("api/province")]
[ApiController]
[Authorize]
public class ProvinceLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the list of provinces.
  /// </summary>
  /// <returns>The province list.</returns>
  [HttpGet]
  public Task<IReadOnlyList<ProvinceLookup>> GetProvinceList()
    => this.maintenanceQueryService.GetProvinceLookupsAsync();
}
