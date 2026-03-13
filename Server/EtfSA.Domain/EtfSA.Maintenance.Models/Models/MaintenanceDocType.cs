namespace EtfSA.Maintenance.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a maintenance document type category.
/// </summary>
[Index(nameof(MaintenanceDocumentTypeName), IsUnique = true)]
public class MaintenanceDocType : EtfSAModelBase<MaintenanceDocType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the maintenance doc type ID.
  /// </summary>
  [Key]
  public int MaintenanceDocTypeId { get; set; }

  /// <summary>
  /// Gets or sets the maintenance document type name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Document Type")]
  public required string MaintenanceDocumentTypeName { get; set; }

  /// <summary>
  /// Gets or sets whether documents of this type are publicly visible.
  /// </summary>
  [Display(Name = "Public")]
  public bool IsPublic { get; set; }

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
  /// Navigation property to maintenance documents.
  /// </summary>
  [JsonIgnore]
  public ICollection<MaintenanceDocument> MaintenanceDocuments { get; set; } = [];
}
