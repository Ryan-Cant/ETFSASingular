namespace EtfSA.Maintenance.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for DocumentLock entity.
/// </summary>
public class DocumentLockLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentLockLookup"/> class.
  /// </summary>
  public DocumentLockLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="DocumentLockLookup"/> class from a DocumentLock entity.
  /// </summary>
  /// <param name="documentLock">The document lock entity.</param>
  public DocumentLockLookup(DocumentLock documentLock)
  {
    DocumentLockId = documentLock.DocumentLockId;
    DocumentId = documentLock.DocumentId;
    UserId = documentLock.UserId;
    LockedOn = documentLock.LockedOn;
  }

  /// <summary>
  /// Gets or sets the document lock ID.
  /// </summary>
  public int DocumentLockId { get; set; }

  /// <summary>
  /// Gets or sets the document ID.
  /// </summary>
  [Display(Name = "Document")]
  public int DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the user ID who holds the lock.
  /// </summary>
  [Display(Name = "User")]
  public int UserId { get; set; }

  /// <summary>
  /// Gets or sets when the lock was acquired.
  /// </summary>
  [Display(Name = "Locked On")]
  public DateTime LockedOn { get; set; }
}
