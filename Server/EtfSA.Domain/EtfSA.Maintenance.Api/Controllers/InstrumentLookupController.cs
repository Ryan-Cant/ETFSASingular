namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for instrument lookups.
/// </summary>
[Route("api/Instrument")]
[ApiController]
[Authorize]
public class InstrumentLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the full list of instruments.
  /// </summary>
  /// <returns>The instrument list.</returns>
  [HttpGet("GetInstrumentList")]
  public Task<IReadOnlyList<InstrumentLookup>> GetInstrumentList()
    => this.maintenanceQueryService.GetInstrumentLookupsAsync();

  /// <summary>
  /// Returns the list of tradeable instruments for a portfolio type.
  /// </summary>
  /// <param name="portfolioTypeId">The portfolio type ID.</param>
  /// <returns>The tradeable instrument list.</returns>
  [HttpGet("GetTradeableInstrumentList")]
  public Task<IReadOnlyList<InstrumentLookup>> GetTradeableInstrumentList([FromQuery(Name = "PortfolioTypeID")] int portfolioTypeId)
  {
    // TODO: Filter by portfolioTypeId when MaintenanceQueryService supports it.
    return this.maintenanceQueryService.GetInstrumentLookupsAsync();
  }
}
