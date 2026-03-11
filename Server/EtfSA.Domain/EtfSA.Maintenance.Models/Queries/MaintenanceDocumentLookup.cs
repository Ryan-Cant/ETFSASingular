namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for MaintenanceDocument entity.
/// </summary>
public class MaintenanceDocumentLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="MaintenanceDocumentLookup"/> class.
  /// </summary>
  public MaintenanceDocumentLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="MaintenanceDocumentLookup"/> class.
  /// </summary>
  /// <param name="document">The maintenance document entity.</param>
  public MaintenanceDocumentLookup(MaintenanceDocument document)
  {
    MaintenanceDocumentId = document.MaintenanceDocumentId;
    DocumentId = document.DocumentId;
    MaintenanceDocTypeId = document.MaintenanceDocTypeId;
    DocumentName = document.DocumentName;
    MaintenanceDocumentTypeName = document.MaintenanceDocType?.MaintenanceDocumentTypeName;
  }

  /// <summary>
  /// Gets or sets the maintenance document ID.
  /// </summary>
  public int MaintenanceDocumentId { get; set; }

  /// <summary>
  /// Gets or sets the document ID.
  /// </summary>
  public int? DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the maintenance doc type ID.
  /// </summary>
  public int MaintenanceDocTypeId { get; set; }

  /// <summary>
  /// Gets or sets the document name.
  /// </summary>
  [Display(Name = "Document Name")]
  public string? DocumentName { get; set; }

  /// <summary>
  /// Gets or sets the maintenance document type name.
  /// </summary>
  [Display(Name = "Document Type")]
  public string? MaintenanceDocumentTypeName { get; set; }
}
