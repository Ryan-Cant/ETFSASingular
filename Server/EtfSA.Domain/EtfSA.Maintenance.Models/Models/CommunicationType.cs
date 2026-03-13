namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a communication type (e.g., Email, SMS).
/// </summary>
[Index(nameof(CommunicationTypeName), IsUnique = true)]
public class CommunicationType : EtfSAModelBase<CommunicationType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the communication type ID.
  /// </summary>
  [Key]
  public int CommunicationTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication type name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Communication Type")]
  public required string CommunicationTypeName { get; set; }

  /// <summary>
  /// Gets or sets the email template.
  /// </summary>
  [MaxLength(4000)]
  [Display(Name = "Email Template")]
  public string? EmailTemplate { get; set; }

  /// <summary>
  /// Gets or sets the SMS template.
  /// </summary>
  [MaxLength(160)]
  [Display(Name = "SMS Template")]
  public string? SmsTemplate { get; set; }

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
