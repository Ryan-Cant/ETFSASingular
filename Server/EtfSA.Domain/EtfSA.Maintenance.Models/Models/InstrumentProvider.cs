namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an instrument provider (e.g., Satrix, Sygnia).
/// </summary>
[Index(nameof(InstrumentProviderName), IsUnique = true)]
public class InstrumentProvider : EtfSAModelBase<InstrumentProvider>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the instrument provider ID.
  /// </summary>
  [Key]
  public int InstrumentProviderId { get; set; }

  /// <summary>
  /// Gets or sets the instrument provider name.
  /// </summary>
  [Required]
  [MaxLength(250)]
  [Display(Name = "Provider Name")]
  public required string InstrumentProviderName { get; set; }

  /// <summary>
  /// Gets or sets the image document ID.
  /// </summary>
  public int? ImageId { get; set; }

  /// <summary>
  /// Gets or sets whether this provider is active.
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
}
