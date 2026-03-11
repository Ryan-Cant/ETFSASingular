namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for country lookups.
/// </summary>
[Route("api/country")]
[ApiController]
[Authorize]
public class CountryLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the list of countries.
  /// </summary>
  /// <returns>The country list.</returns>
  [HttpGet]
  public Task<IReadOnlyList<CountryLookup>> GetCountryList()
    => this.maintenanceQueryService.GetCountryLookupsAsync();
}
