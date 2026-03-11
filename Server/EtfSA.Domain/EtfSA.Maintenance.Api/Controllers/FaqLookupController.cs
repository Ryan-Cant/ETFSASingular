namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for FAQ lookups.
/// </summary>
[Route("api/FAQ")]
[ApiController]
[AllowAnonymous]
public class FaqLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the list of active FAQs.
  /// </summary>
  /// <returns>The FAQ list.</returns>
  [HttpGet]
  public Task<IReadOnlyList<FaqLookup>> GetFaqList()
    => this.maintenanceQueryService.GetFaqLookupsAsync(activeOnly: true);
}
