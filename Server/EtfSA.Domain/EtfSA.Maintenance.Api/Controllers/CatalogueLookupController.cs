namespace EtfSA.Maintenance.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Maintenance.Contracts.Services;
using EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Investor-facing endpoint for catalogue data (lookups used during trading).
/// </summary>
[Route("api/catalogue")]
[ApiController]
[Authorize]
public class CatalogueLookupController(
  IMaintenanceQueryService maintenanceQueryService
) : ControllerBase
{
  private readonly IMaintenanceQueryService maintenanceQueryService = maintenanceQueryService;

  /// <summary>
  /// Returns the portfolio catalogue containing asset classes, regions, instrument providers, and strategies.
  /// </summary>
  /// <returns>The portfolio catalogue.</returns>
  [HttpGet("portfolio-catalogue")]
  public async Task<PortfolioCatalogue> GetPortfolioCatalogue()
  {
    var assetClasses = await this.maintenanceQueryService.GetAssetClassLookupsAsync().ConfigureAwait(false);
    var regions = await this.maintenanceQueryService.GetRegionLookupsAsync().ConfigureAwait(false);
    var instrumentProviders = await this.maintenanceQueryService.GetInstrumentProviderLookupsAsync().ConfigureAwait(false);
    var strategies = await this.maintenanceQueryService.GetStrategyLookupsAsync().ConfigureAwait(false);

    return new PortfolioCatalogue
    {
      AssetClasses = assetClasses,
      Regions = regions,
      InstrumentProviders = instrumentProviders,
      Strategies = strategies,
    };
  }

  /// <summary>
  /// Returns the current trade cost parameters.
  /// </summary>
  /// <returns>The trade cost settings.</returns>
  [HttpGet("trade-costs")]
  public async Task<TradeCost> GetTradeCosts()
  {
    return await this.maintenanceQueryService.GetTradeCostsAsync().ConfigureAwait(false);
  }
}
