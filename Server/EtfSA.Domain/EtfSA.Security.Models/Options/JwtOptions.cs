namespace EtfSA.Security.Models.Options;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Configuration options for JWT token generation and validation.
/// Bound from the <c>Jwt</c> section of application configuration.
/// </summary>
public class JwtOptions
{
  /// <summary>
  /// Gets or sets the HMAC-SHA256 signing key. Must be at least 32 bytes (256 bits).
  /// </summary>
  [Required]
  [MinLength(32)]
  public string Key { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the token issuer.
  /// </summary>
  public string Issuer { get; set; } = "EtfSA.Neo";

  /// <summary>
  /// Gets or sets the token audience.
  /// </summary>
  public string Audience { get; set; } = "EtfSA.Neo.App";

  /// <summary>
  /// Gets or sets the token expiry duration in minutes. Defaults to 20.
  /// </summary>
  public int ExpiryMinutes { get; set; } = 20;
}
