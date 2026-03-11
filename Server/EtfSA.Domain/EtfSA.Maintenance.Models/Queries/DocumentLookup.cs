namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Document entity.
/// </summary>
public class DocumentLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentLookup"/> class.
  /// </summary>
  public DocumentLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentLookup"/> class from a Document entity.
  /// </summary>
  /// <param name="document">The document entity.</param>
  public DocumentLookup(Document document)
  {
    DocumentId = document.DocumentId;
    DocumentName = document.DocumentName;
    ContentType = document.ContentType;
    FileSize = document.FileSize;
  }

  /// <summary>
  /// Gets or sets the document ID.
  /// </summary>
  public int DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the document name.
  /// </summary>
  [Display(Name = "Document Name")]
  public string? DocumentName { get; set; }

  /// <summary>
  /// Gets or sets the content type.
  /// </summary>
  [Display(Name = "Content Type")]
  public string? ContentType { get; set; }

  /// <summary>
  /// Gets or sets the file size in bytes.
  /// </summary>
  [Display(Name = "File Size")]
  public long? FileSize { get; set; }
}
