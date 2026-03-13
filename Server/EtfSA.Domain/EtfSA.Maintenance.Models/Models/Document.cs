namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a document blob/file storage reference.
/// </summary>
public class Document : EtfSAModelBase<Document>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the document ID.
  /// </summary>
  [Key]
  public int DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the document name.
  /// </summary>
  [MaxLength(255)]
  [Display(Name = "Document Name")]
  public string? DocumentName { get; set; }

  /// <summary>
  /// Gets or sets the file content type (MIME type).
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Content Type")]
  public string? ContentType { get; set; }

  /// <summary>
  /// Gets or sets the file content (binary data).
  /// </summary>
  [JsonIgnore]
  public byte[]? FileContent { get; set; }

  /// <summary>
  /// Gets or sets the file size in bytes.
  /// </summary>
  [Display(Name = "File Size")]
  public long? FileSize { get; set; }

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
