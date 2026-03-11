namespace EtfSA.Core.Models.Infrastructure;

using System;

/// <summary>
/// Interface for entities that track modification information.
/// </summary>
public interface ITemporalEntity
{
  /// <summary>
  /// Gets or sets the user ID who last modified the entity.
  /// </summary>
  int ModifiedBy { get; set; }

  /// <summary>
  /// Gets or sets the date and time when the entity was last modified.
  /// </summary>
  DateTime ModifiedOn { get; set; }
}
