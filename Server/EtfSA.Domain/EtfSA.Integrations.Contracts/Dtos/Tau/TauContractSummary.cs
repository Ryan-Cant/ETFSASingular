using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EtfSA.Integrations.Contracts.Dtos.Tau;

/// <summary>
/// Contract summary returned from TAU person roles → contracts link.
/// </summary>
public class TauContractSummary
{
    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("product")]
    public string? Product { get; set; }

    [JsonPropertyName("commencement_date")]
    public DateTime? CommencementDate { get; set; }

    [JsonPropertyName("links")]
    public List<TauLink>? Links { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}
