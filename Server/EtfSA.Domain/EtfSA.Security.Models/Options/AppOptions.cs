namespace EtfSA.Security.Models.Options;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// General application configuration options.
/// Bound from the <c>App</c> section of application configuration.
/// </summary>
public class AppOptions
{
  /// <summary>
  /// Gets or sets the base URL of the frontend application, used for constructing email links.
  /// </summary>
  [Required]
  public string BaseUrl { get; set; } = "http://localhost:3000";
}
