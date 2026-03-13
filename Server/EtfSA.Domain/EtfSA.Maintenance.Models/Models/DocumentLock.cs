namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a lock on a document during authorization workflows.
/// </summary>
public class DocumentLock : EtfSAModelBase<DocumentLock>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the document lock ID.
  /// </summary>
  [Key]
  public int DocumentLockId { get; set; }

  /// <summary>
  /// Gets or sets the document ID being locked.
  /// </summary>
  [Required]
  public int DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the user ID who holds the lock.
  /// </summary>
  [Required]
  public int UserId { get; set; }

  /// <summary>
  /// Gets or sets when the lock was acquired.
  /// </summary>
  [Required]
  [Column(TypeName = "datetime2")]
  [Display(Name = "Locked On")]
  public DateTime LockedOn { get; set; }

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
