namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a model portfolio instrument mapping.
/// </summary>
[Index(nameof(InstrumentCode), IsUnique = true)]
public class ModelPortfolioInstrument : EtfSAModelBase<ModelPortfolioInstrument>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the model portfolio instrument ID.
  /// </summary>
  [Key]
  public int ModelPortfolioInstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID (nullable, relates to Instruments table).
  /// </summary>
  public int? InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument code.
  /// </summary>
  [Required]
  [MaxLength(12)]
  [Display(Name = "Instrument Code")]
  public required string InstrumentCode { get; set; }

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
  /// Navigation property to instrument.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InstrumentId))]
  public Instrument? Instrument { get; set; }
}
