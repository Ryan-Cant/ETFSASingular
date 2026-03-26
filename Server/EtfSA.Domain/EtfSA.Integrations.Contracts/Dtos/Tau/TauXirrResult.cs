using System.Text.Json.Serialization;

namespace EtfSA.Integrations.Contracts.Dtos.Tau;

/// <summary>
/// XIRR result from TAU: /rest/contracts/{number}/xirr/
/// </summary>
public class TauXirrResult
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("result_is_error")]
    public bool ResultIsError { get; set; }

    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; set; }

    [JsonPropertyName("annualised_xirr")]
    public TauValueHolder? AnnualisedXirr { get; set; }

    [JsonPropertyName("deannualised_xirr")]
    public TauValueHolder? DeannualisedXirr { get; set; }
}
