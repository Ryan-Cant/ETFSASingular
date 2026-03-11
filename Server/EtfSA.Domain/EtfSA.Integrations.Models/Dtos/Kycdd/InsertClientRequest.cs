namespace EtfSA.Integrations.Models.Dtos.Kycdd;

using System.Text.Json.Serialization;

/// <summary>
/// Request body for inserting a new KYCDD client record.
/// </summary>
public class InsertClientRequest
{
  /// <summary>Gets or sets the caller-supplied custom identifier for the client.</summary>
  [JsonPropertyName("custom_id")]
  public string CustomId { get; set; } = string.Empty;

  /// <summary>Gets or sets the client's given (first) name.</summary>
  [JsonPropertyName("given_name")]
  public string GivenName { get; set; } = string.Empty;

  /// <summary>Gets or sets the client's family (last) name.</summary>
  [JsonPropertyName("family_name")]
  public string FamilyName { get; set; } = string.Empty;

  /// <summary>Gets or sets the client's email address.</summary>
  [JsonPropertyName("email")]
  public string Email { get; set; } = string.Empty;

  /// <summary>Gets or sets the client's cell phone number.</summary>
  [JsonPropertyName("cell_number")]
  public string CellNumber { get; set; } = string.Empty;
}
