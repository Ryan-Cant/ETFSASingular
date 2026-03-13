namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a communication preference type (e.g., Email preferred, SMS preferred).
/// </summary>
[Index(nameof(CommunicationPreferenceTypeName), IsUnique = true)]
public class CommunicationPreferenceType : EtfSAModelBase<CommunicationPreferenceType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the communication preference type ID.
  /// </summary>
  [Key]
  public int CommunicationPreferenceTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication preference type name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Communication Preference Type")]
  public required string CommunicationPreferenceTypeName { get; set; }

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
