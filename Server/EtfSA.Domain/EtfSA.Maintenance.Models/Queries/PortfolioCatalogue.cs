namespace EtfSA.Maintenance.Models.Queries;

using System.Collections.Generic;

/// <summary>
/// Composite DTO returned by the catalogue endpoint containing lookup data used during trading.
/// </summary>
public class PortfolioCatalogue
{
  /// <summary>
  /// Gets or sets the list of asset classes.
  /// </summary>
  public IReadOnlyList<AssetClassLookup> AssetClasses { get; set; } = [];

  /// <summary>
  /// Gets or sets the list of regions.
  /// </summary>
  public IReadOnlyList<RegionLookup> Regions { get; set; } = [];

  /// <summary>
  /// Gets or sets the list of instrument providers.
  /// </summary>
  public IReadOnlyList<InstrumentProviderLookup> InstrumentProviders { get; set; } = [];

  /// <summary>
  /// Gets or sets the list of strategies.
  /// </summary>
  public IReadOnlyList<StrategyLookup> Strategies { get; set; } = [];
}
