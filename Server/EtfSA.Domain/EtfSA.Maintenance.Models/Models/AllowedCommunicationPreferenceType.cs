namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an allowed combination of communication type and preference type.
/// </summary>
[Index(nameof(CommunicationTypeId), nameof(CommunicationPreferenceTypeId), IsUnique = true)]
public class AllowedCommunicationPreferenceType : EtfSAModelBase<AllowedCommunicationPreferenceType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the allowed communication preference type ID.
  /// </summary>
  [Key]
  public int AllowedCommunicationPreferenceTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication type ID.
  /// </summary>
  public int? CommunicationTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication preference type ID.
  /// </summary>
  public int? CommunicationPreferenceTypeId { get; set; }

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
  /// Navigation property to communication type.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(CommunicationTypeId))]
  public CommunicationType? CommunicationType { get; set; }

  /// <summary>
  /// Navigation property to communication preference type.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(CommunicationPreferenceTypeId))]
  public CommunicationPreferenceType? CommunicationPreferenceType { get; set; }
}
