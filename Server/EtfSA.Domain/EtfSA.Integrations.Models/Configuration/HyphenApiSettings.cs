namespace EtfSA.Integrations.Models.Configuration;

/// <summary>
/// Configuration settings for the Hyphen bank account verification API.
/// Binds to the "HyphenApi" section in appsettings.json.
/// </summary>
public class HyphenApiSettings
{
  /// <summary>Gets or sets the Hyphen API base URL.</summary>
  public string BaseUrl { get; set; } = "https://api.hyphen.co.za";

  /// <summary>Gets or sets the Hyphen API access key used for HMAC token generation.</summary>
  public string AccessKey { get; set; } = string.Empty;

  /// <summary>Gets or sets the Hyphen API secret key used for HMAC token generation.</summary>
  public string SecretKey { get; set; } = string.Empty;
}
