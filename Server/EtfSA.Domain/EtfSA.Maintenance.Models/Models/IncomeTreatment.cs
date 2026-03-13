namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an income treatment type (e.g., Reinvest, Distribute).
/// </summary>
[Index(nameof(IncomeTreatmentName), IsUnique = true)]
public class IncomeTreatment : EtfSAModelBase<IncomeTreatment>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the income treatment ID.
  /// </summary>
  [Key]
  public int IncomeTreatmentId { get; set; }

  /// <summary>
  /// Gets or sets the income treatment name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Income Treatment")]
  public required string IncomeTreatmentName { get; set; }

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
