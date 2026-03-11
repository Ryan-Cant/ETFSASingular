namespace EtfSA.Core.App;

using System.ComponentModel;
using EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Role definitions for Core bounded context.
/// </summary>
public class CoreRoles : IRoles
{
  /// <inheritdoc/>
  public string ResourceName => "Core";

  /// <inheritdoc/>
  public string DisplayName => "Core";

  /// <summary>
  /// Roles for System Settings management.
  /// </summary>
  public enum SystemSettings
  {
    [Description("View System Settings.")]
    View,
    [Description("Edit System Settings.")]
    Edit,
    [Description("Delete System Settings.")]
    Delete,
  }

  /// <summary>
  /// Roles for Service Schedule management.
  /// </summary>
  public enum ServiceSchedule
  {
    [Description("View Service Schedule.")]
    View,
    [Description("Edit Service Schedule.")]
    Edit,
  }
}
