namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a geographic region.
/// </summary>
[Index(nameof(RegionName), IsUnique = true)]
public class Region : EtfSAModelBase<Region>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the region ID.
  /// </summary>
  [Key]
  public int RegionId { get; set; }

  /// <summary>
  /// Gets or sets the region name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Region")]
  public required string RegionName { get; set; }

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
