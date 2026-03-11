namespace EtfSA.Core.Models.Infrastructure;

using System;

/// <summary>
/// Interface for entities that track creation and modification audit information.
/// </summary>
public interface IAuditTrailEntity : ITemporalEntity
{
  /// <summary>
  /// Gets or sets the user ID who created the entity.
  /// </summary>
  int CreatedBy { get; set; }

  /// <summary>
  /// Gets or sets the date and time when the entity was created.
  /// </summary>
  DateTime CreatedOn { get; set; }
}
