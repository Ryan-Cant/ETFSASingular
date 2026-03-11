namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for AssetClass entity.
/// </summary>
public class AssetClassLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="AssetClassLookup"/> class.
  /// </summary>
  public AssetClassLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="AssetClassLookup"/> class from an AssetClass entity.
  /// </summary>
  /// <param name="assetClass">The asset class entity.</param>
  public AssetClassLookup(AssetClass assetClass)
  {
    AssetClassId = assetClass.AssetClassId;
    AssetClassName = assetClass.AssetClassName;
    Description = assetClass.Description;
    IsActive = assetClass.IsActive;
  }

  /// <summary>
  /// Gets or sets the asset class ID.
  /// </summary>
  public int AssetClassId { get; set; }

  /// <summary>
  /// Gets or sets the asset class name.
  /// </summary>
  [Display(Name = "Asset Class")]
  public string AssetClassName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the description.
  /// </summary>
  [Display(Name = "Description")]
  public string? Description { get; set; }

  /// <summary>
  /// Gets or sets whether this asset class is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; }
}
