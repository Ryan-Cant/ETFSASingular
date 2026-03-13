namespace EtfSA.Maintenance.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a country.
/// </summary>
[Index(nameof(CountryName), IsUnique = true)]
[Index(nameof(CountryCode), IsUnique = true)]
public class Country : EtfSAModelBase<Country>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the country ID.
  /// </summary>
  [Key]
  public int CountryId { get; set; }

  /// <summary>
  /// Gets or sets the country name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Country")]
  public required string CountryName { get; set; }

  /// <summary>
  /// Gets or sets the ISO country code.
  /// </summary>
  [Required]
  [MaxLength(3)]
  [Display(Name = "Country Code")]
  public required string CountryCode { get; set; }

  /// <summary>
  /// Gets or sets the provinces in this country.
  /// </summary>
  [JsonIgnore]
  public ICollection<Province> Provinces { get; set; } = [];

  /// <summary>
  /// Gets or sets the user who last modified this record.
  /// </summary>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was last modified.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
