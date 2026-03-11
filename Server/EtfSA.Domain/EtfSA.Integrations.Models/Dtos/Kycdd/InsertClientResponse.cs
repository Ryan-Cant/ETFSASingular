namespace EtfSA.Integrations.Models.Dtos.Kycdd;

using System.Text.Json.Serialization;

/// <summary>
/// Response returned after inserting a new KYCDD client record.
/// </summary>
public class InsertClientResponse
{
  /// <summary>Gets or sets the KYCDD-assigned client identifier.</summary>
  [JsonPropertyName("client_id")]
  public string ClientId { get; set; } = string.Empty;

  /// <summary>Gets or sets the verification workflow status.</summary>
  [JsonPropertyName("status")]
  public string Status { get; set; } = string.Empty;
}
