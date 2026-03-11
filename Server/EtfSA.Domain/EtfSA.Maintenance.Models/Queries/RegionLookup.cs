namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Region entity.
/// </summary>
public class RegionLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="RegionLookup"/> class.
  /// </summary>
  public RegionLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="RegionLookup"/> class.
  /// </summary>
  /// <param name="region">The region entity.</param>
  public RegionLookup(Region region)
  {
    RegionId = region.RegionId;
    RegionName = region.RegionName;
  }

  /// <summary>
  /// Gets or sets the region ID.
  /// </summary>
  public int RegionId { get; set; }

  /// <summary>
  /// Gets or sets the region name.
  /// </summary>
  [Display(Name = "Region")]
  public string RegionName { get; set; } = string.Empty;
}
