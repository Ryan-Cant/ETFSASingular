namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for DocumentRejectionReason entity.
/// </summary>
public class DocumentRejectionReasonLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentRejectionReasonLookup"/> class.
  /// </summary>
  public DocumentRejectionReasonLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentRejectionReasonLookup"/> class.
  /// </summary>
  /// <param name="reason">The document rejection reason entity.</param>
  public DocumentRejectionReasonLookup(DocumentRejectionReason reason)
  {
    DocumentRejectionReasonId = reason.DocumentRejectionReasonId;
    Reason = reason.Reason;
  }

  /// <summary>
  /// Gets or sets the document rejection reason ID.
  /// </summary>
  public int DocumentRejectionReasonId { get; set; }

  /// <summary>
  /// Gets or sets the rejection reason.
  /// </summary>
  [Display(Name = "Rejection Reason")]
  public string Reason { get; set; } = string.Empty;
}
