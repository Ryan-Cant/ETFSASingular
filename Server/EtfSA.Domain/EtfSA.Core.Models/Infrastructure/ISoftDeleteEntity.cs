namespace EtfSA.Core.Models.Infrastructure;

using System;

/// <summary>
/// Interface for entities that support soft deletion.
/// </summary>
public interface ISoftDeleteEntity
{
  /// <summary>
  /// Gets or sets a value indicating whether this entity has been deleted.
  /// </summary>
  bool IsDeleted { get; set; }

  /// <summary>
  /// Gets or sets the user ID who deleted the entity.
  /// </summary>
  int? DeletedBy { get; set; }

  /// <summary>
  /// Gets or sets the date and time when the entity was deleted.
  /// </summary>
  DateTime? DeletedOn { get; set; }
}
