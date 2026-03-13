namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a reason for document rejection.
/// </summary>
[Index(nameof(Reason), IsUnique = true)]
public class DocumentRejectionReason : EtfSAModelBase<DocumentRejectionReason>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the document rejection reason ID.
  /// </summary>
  [Key]
  public int DocumentRejectionReasonId { get; set; }

  /// <summary>
  /// Gets or sets the rejection reason.
  /// </summary>
  [Required]
  [MaxLength(255)]
  [Display(Name = "Rejection Reason")]
  public required string Reason { get; set; }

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
