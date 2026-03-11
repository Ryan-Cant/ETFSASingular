namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Country entity.
/// </summary>
public class CountryLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CountryLookup"/> class.
  /// </summary>
  public CountryLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CountryLookup"/> class.
  /// </summary>
  /// <param name="country">The country entity.</param>
  public CountryLookup(Country country)
  {
    CountryId = country.CountryId;
    CountryName = country.CountryName;
    CountryCode = country.CountryCode;
  }

  /// <summary>
  /// Gets or sets the country ID.
  /// </summary>
  public int CountryId { get; set; }

  /// <summary>
  /// Gets or sets the country name.
  /// </summary>
  [Display(Name = "Country")]
  public string CountryName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the country code.
  /// </summary>
  [Display(Name = "Code")]
  public string CountryCode { get; set; } = string.Empty;
}
