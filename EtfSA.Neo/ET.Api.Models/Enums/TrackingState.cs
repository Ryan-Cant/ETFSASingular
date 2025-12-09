namespace ET.Api.Models.Enums
{
  /// <summary>
  /// Represents the change-tracking state of an entity for persistence or synchronization operations.
  /// </summary>
  public enum TrackingState
  {
    Unmodified = 0,
    Added = 1,
    Modified = 2,
    Deleted = 3
  }
}