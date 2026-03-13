namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a document type (e.g., ID Document, Proof of Address, Bank Statement).
/// </summary>
[Index(nameof(DocumentTypeName), IsUnique = true)]
public class DocumentType : EtfSAModelBase<DocumentType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the document type ID.
  /// </summary>
  [Key]
  public int DocumentTypeId { get; set; }

  /// <summary>
  /// Gets or sets the document type name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Document Type")]
  public required string DocumentTypeName { get; set; }

  /// <summary>
  /// Gets or sets whether this is a banking document type.
  /// </summary>
  [Display(Name = "Banking Document")]
  public bool BankingDocumentInd { get; set; }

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
