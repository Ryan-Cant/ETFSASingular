namespace EtfSA.Integrations.Models.Dtos.Kycdd;

using System.Text.Json.Serialization;

/// <summary>
/// Represents a single KYCDD document record returned in a documents response.
/// </summary>
public class Document
{
  /// <summary>Gets or sets the KYCDD document identifier.</summary>
  [JsonPropertyName("client_doc_id")]
  public string ClientDocId { get; set; } = string.Empty;

  /// <summary>Gets or sets the document name.</summary>
  [JsonPropertyName("name")]
  public string Name { get; set; } = string.Empty;

  /// <summary>Gets or sets the download link for the document.</summary>
  [JsonPropertyName("link")]
  public string Link { get; set; } = string.Empty;

  /// <summary>Gets or sets the document type code.</summary>
  [JsonPropertyName("type")]
  public string Type { get; set; } = string.Empty;

  /// <summary>Gets or sets the document description.</summary>
  [JsonPropertyName("desc")]
  public string Desc { get; set; } = string.Empty;
}
