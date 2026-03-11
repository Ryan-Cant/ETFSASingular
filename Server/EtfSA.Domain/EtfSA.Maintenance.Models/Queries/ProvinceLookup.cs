namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Province entity.
/// </summary>
public class ProvinceLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="ProvinceLookup"/> class.
  /// </summary>
  public ProvinceLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="ProvinceLookup"/> class.
  /// </summary>
  /// <param name="province">The province entity.</param>
  public ProvinceLookup(Province province)
  {
    ProvinceId = province.ProvinceId;
    ProvinceName = province.ProvinceName;
    CountryId = province.CountryId;
    CountryName = province.Country?.CountryName;
  }

  /// <summary>
  /// Gets or sets the province ID.
  /// </summary>
  public int ProvinceId { get; set; }

  /// <summary>
  /// Gets or sets the province name.
  /// </summary>
  [Display(Name = "Province")]
  public string ProvinceName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the country ID.
  /// </summary>
  public int CountryId { get; set; }

  /// <summary>
  /// Gets or sets the country name.
  /// </summary>
  [Display(Name = "Country")]
  public string? CountryName { get; set; }
}
