namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for bank lookups.
/// </summary>
[Route("api/bank")]
[ApiController]
[Authorize]
public class BankLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the list of banks.
  /// </summary>
  /// <returns>The bank list.</returns>
  [HttpGet]
  public Task<IReadOnlyList<BankLookup>> GetBankList()
    => this.maintenanceQueryService.GetBankLookupsAsync();
}
