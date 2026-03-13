namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a province or state within a country.
/// </summary>
[Index(nameof(ProvinceName), nameof(CountryId), IsUnique = true)]
public class Province : EtfSAModelBase<Province>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the province ID.
  /// </summary>
  [Key]
  public int ProvinceId { get; set; }

  /// <summary>
  /// Gets or sets the province name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Province")]
  public required string ProvinceName { get; set; }

  /// <summary>
  /// Gets or sets the country ID.
  /// </summary>
  [Required]
  [Display(Name = "Country")]
  public int CountryId { get; set; }

  /// <summary>
  /// Gets or sets the country.
  /// </summary>
  [ForeignKey(nameof(CountryId))]
  [JsonIgnore]
  public Country? Country { get; set; }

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
