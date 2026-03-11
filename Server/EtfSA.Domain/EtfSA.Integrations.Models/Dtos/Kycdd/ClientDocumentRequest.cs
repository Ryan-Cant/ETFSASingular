namespace EtfSA.Integrations.Models.Dtos.Kycdd;

using System.Text.Json.Serialization;

/// <summary>
/// Request body for retrieving the KYCDD documents for a client.
/// </summary>
public class ClientDocumentRequest
{
  /// <summary>Gets or sets the KYCDD client identifier.</summary>
  [JsonPropertyName("client_id")]
  public string ClientId { get; set; } = string.Empty;
}
