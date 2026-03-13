namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an instrument risk rating level.
/// </summary>
[Index(nameof(RiskRating), IsUnique = true)]
public class InstrumentRiskRating : EtfSAModelBase<InstrumentRiskRating>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the instrument risk rating ID.
  /// </summary>
  [Key]
  public int InstrumentRiskRatingId { get; set; }

  /// <summary>
  /// Gets or sets the risk rating value.
  /// </summary>
  [Required]
  [Display(Name = "Risk Rating")]
  public int RiskRating { get; set; }

  /// <summary>
  /// Gets or sets the description of this risk rating.
  /// </summary>
  [MaxLength(255)]
  [Display(Name = "Description")]
  public string? Description { get; set; }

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
