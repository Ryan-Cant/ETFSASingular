namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a debit order frequency (e.g., Monthly).
/// </summary>
[Index(nameof(DebitOrderFrequencyName), IsUnique = true)]
public class DebitOrderFrequency : EtfSAModelBase<DebitOrderFrequency>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the debit order frequency ID.
  /// </summary>
  [Key]
  public int DebitOrderFrequencyId { get; set; }

  /// <summary>
  /// Gets or sets the debit order frequency name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Frequency")]
  public required string DebitOrderFrequencyName { get; set; }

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
