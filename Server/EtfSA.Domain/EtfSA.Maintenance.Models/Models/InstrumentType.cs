namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an instrument type (e.g., ETF, Unit Trust).
/// </summary>
[Index(nameof(InstrumentTypeName), IsUnique = true)]
public class InstrumentType : EtfSAModelBase<InstrumentType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the instrument type ID.
  /// </summary>
  [Key]
  public int InstrumentTypeId { get; set; }

  /// <summary>
  /// Gets or sets the instrument type name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Instrument Type")]
  public required string InstrumentTypeName { get; set; }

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
