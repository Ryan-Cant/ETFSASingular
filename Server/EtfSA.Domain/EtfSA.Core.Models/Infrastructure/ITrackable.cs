namespace EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Interface for entities that support change tracking.
/// </summary>
public interface ITrackable
{
  /// <summary>
  /// Gets or sets the tracking state.
  /// </summary>
  TrackingState TrackingState { get; set; }
}
