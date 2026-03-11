namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for DocumentType entity.
/// </summary>
public class DocumentTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentTypeLookup"/> class.
  /// </summary>
  public DocumentTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentTypeLookup"/> class.
  /// </summary>
  /// <param name="documentType">The document type entity.</param>
  public DocumentTypeLookup(DocumentType documentType)
  {
    DocumentTypeId = documentType.DocumentTypeId;
    DocumentTypeName = documentType.DocumentTypeName;
    BankingDocumentInd = documentType.BankingDocumentInd;
  }

  /// <summary>
  /// Gets or sets the document type ID.
  /// </summary>
  public int DocumentTypeId { get; set; }

  /// <summary>
  /// Gets or sets the document type name.
  /// </summary>
  [Display(Name = "Document Type")]
  public string DocumentTypeName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets whether this is a banking document type.
  /// </summary>
  [Display(Name = "Banking Document")]
  public bool BankingDocumentInd { get; set; }
}
