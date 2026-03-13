namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an investment strategy.
/// </summary>
[Index(nameof(StrategyName), IsUnique = true)]
public class Strategy : EtfSAModelBase<Strategy>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the strategy ID.
  /// </summary>
  [Key]
  public int StrategyId { get; set; }

  /// <summary>
  /// Gets or sets the strategy name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Strategy")]
  public required string StrategyName { get; set; }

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
