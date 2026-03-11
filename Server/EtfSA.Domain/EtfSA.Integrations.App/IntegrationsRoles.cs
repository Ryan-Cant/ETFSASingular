namespace EtfSA.Integrations.App;

/// <summary>
/// Role definitions for the Integrations bounded context.
/// </summary>
public static class IntegrationsRoles
{
  /// <summary>
  /// Hyphen verification entity roles.
  /// </summary>
  public static class HyphenVerifications
  {
    /// <summary>
    /// Role required to view Hyphen verification records.
    /// </summary>
    public const string View = "HyphenVerifications.View";

    /// <summary>
    /// Role required to edit Hyphen verification records.
    /// </summary>
    public const string Edit = "HyphenVerifications.Edit";

    /// <summary>
    /// Role required to delete Hyphen verification records.
    /// </summary>
    public const string Delete = "HyphenVerifications.Delete";
  }

  /// <summary>
  /// Global API log entity roles.
  /// </summary>
  public static class GlobalApiLogs
  {
    /// <summary>
    /// Role required to view Global API log entries.
    /// </summary>
    public const string View = "GlobalApiLogs.View";
  }
}
