namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a maintenance document.
/// </summary>
public class MaintenanceDocument : EtfSAModelBase<MaintenanceDocument>, IAuditTrailEntity
{
  /// <summary>
  /// Gets or sets the maintenance document ID.
  /// </summary>
  [Key]
  public int MaintenanceDocumentId { get; set; }

  /// <summary>
  /// Gets or sets the document ID (reference to document storage).
  /// </summary>
  public int? DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the maintenance doc type ID.
  /// </summary>
  [Required]
  public int MaintenanceDocTypeId { get; set; }

  /// <summary>
  /// Gets or sets the document name.
  /// </summary>
  [MaxLength(255)]
  [Display(Name = "Document Name")]
  public string? DocumentName { get; set; }

  /// <summary>
  /// Gets or sets the user who created this record.
  /// </summary>
  [JsonIgnore]
  public int CreatedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was created.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime CreatedOn { get; set; }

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
  /// Navigation property to maintenance doc type.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(MaintenanceDocTypeId))]
  public MaintenanceDocType? MaintenanceDocType { get; set; }
}
