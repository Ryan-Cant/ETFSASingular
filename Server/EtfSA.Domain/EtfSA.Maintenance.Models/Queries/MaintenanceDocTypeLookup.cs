namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for MaintenanceDocType entity.
/// </summary>
public class MaintenanceDocTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="MaintenanceDocTypeLookup"/> class.
  /// </summary>
  public MaintenanceDocTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="MaintenanceDocTypeLookup"/> class.
  /// </summary>
  /// <param name="docType">The maintenance doc type entity.</param>
  public MaintenanceDocTypeLookup(MaintenanceDocType docType)
  {
    MaintenanceDocTypeId = docType.MaintenanceDocTypeId;
    MaintenanceDocumentTypeName = docType.MaintenanceDocumentTypeName;
    IsPublic = docType.IsPublic;
  }

  /// <summary>
  /// Gets or sets the maintenance doc type ID.
  /// </summary>
  public int MaintenanceDocTypeId { get; set; }

  /// <summary>
  /// Gets or sets the maintenance document type name.
  /// </summary>
  [Display(Name = "Document Type")]
  public string MaintenanceDocumentTypeName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets whether this type is public.
  /// </summary>
  [Display(Name = "Public")]
  public bool IsPublic { get; set; }
}
