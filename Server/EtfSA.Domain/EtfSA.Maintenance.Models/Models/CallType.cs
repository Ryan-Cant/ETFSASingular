namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a call centre call type.
/// </summary>
[Index(nameof(CallTypeName), IsUnique = true)]
public class CallType : EtfSAModelBase<CallType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the call type ID.
  /// </summary>
  [Key]
  public int CallTypeId { get; set; }

  /// <summary>
  /// Gets or sets the call type name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Call Type")]
  public required string CallTypeName { get; set; }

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
