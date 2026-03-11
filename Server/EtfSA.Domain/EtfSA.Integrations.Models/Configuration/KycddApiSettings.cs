namespace EtfSA.Integrations.Models.Configuration;

/// <summary>
/// Configuration settings for the KYCDD identity verification API.
/// Binds to the "KycddApi" section in appsettings.json.
/// </summary>
public class KycddApiSettings
{
  /// <summary>Gets or sets the KYCDD API base URL.</summary>
  public string BaseUrl { get; set; } = string.Empty;

  /// <summary>Gets or sets the KYCDD API key sent in the Authorization header.</summary>
  public string ApiKey { get; set; } = string.Empty;
}
