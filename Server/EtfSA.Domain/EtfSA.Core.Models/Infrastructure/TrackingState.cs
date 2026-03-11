namespace EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Represents the change tracking state of an entity.
/// </summary>
public enum TrackingState
{
  /// <summary>
  /// Entity has not been modified.
  /// </summary>
  Unchanged = 0,

  /// <summary>
  /// Entity is newly created.
  /// </summary>
  Added = 1,

  /// <summary>
  /// Entity has been modified.
  /// </summary>
  Modified = 2,

  /// <summary>
  /// Entity has been marked for deletion.
  /// </summary>
  Deleted = 3
}
