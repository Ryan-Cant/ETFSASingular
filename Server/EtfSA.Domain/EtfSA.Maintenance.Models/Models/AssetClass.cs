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
/// Represents an asset class (e.g., Equity, Bonds, Property).
/// </summary>
[Index(nameof(AssetClassName), IsUnique = true)]
public class AssetClass : EtfSAModelBase<AssetClass>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the asset class ID.
  /// </summary>
  [Key]
  public int AssetClassId { get; set; }

  /// <summary>
  /// Gets or sets the asset class name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Asset Class")]
  public required string AssetClassName { get; set; }

  /// <summary>
  /// Gets or sets the description.
  /// </summary>
  [MaxLength(255)]
  public string? Description { get; set; }

  /// <summary>
  /// Gets or sets whether this asset class is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; } = true;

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

  /// <summary>
  /// Navigation property to instruments.
  /// </summary>
  [JsonIgnore]
  public ICollection<Instrument> Instruments { get; set; } = [];
}
