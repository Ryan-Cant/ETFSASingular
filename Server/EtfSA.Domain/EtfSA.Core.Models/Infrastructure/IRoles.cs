namespace EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Interface for role definitions.
/// </summary>
public interface IRoles
{
  /// <summary>
  /// Gets the resource name for this role group.
  /// </summary>
  string ResourceName { get; }

  /// <summary>
  /// Gets the display name for this role group.
  /// </summary>
  string DisplayName { get; }
}
