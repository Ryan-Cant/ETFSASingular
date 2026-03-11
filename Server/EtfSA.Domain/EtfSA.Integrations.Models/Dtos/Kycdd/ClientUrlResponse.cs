namespace EtfSA.Integrations.Models.Dtos.Kycdd;

using System.Text.Json.Serialization;

/// <summary>
/// Response containing the KYCDD verification URL for a client.
/// </summary>
public class ClientUrlResponse
{
  /// <summary>Gets or sets the URL the client should visit to complete identity verification.</summary>
  [JsonPropertyName("url")]
  public string Url { get; set; } = string.Empty;
}
