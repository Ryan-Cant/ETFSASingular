namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for bank account type lookups.
/// </summary>
[Route("api/bank-account-type")]
[ApiController]
[Authorize]
public class BankAccountTypeLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the list of bank account types.
  /// </summary>
  /// <returns>The bank account type list.</returns>
  [HttpGet]
  public Task<IReadOnlyList<BankAccountTypeLookup>> GetBankAccountTypeList()
    => this.maintenanceQueryService.GetBankAccountTypeLookupsAsync();
}
