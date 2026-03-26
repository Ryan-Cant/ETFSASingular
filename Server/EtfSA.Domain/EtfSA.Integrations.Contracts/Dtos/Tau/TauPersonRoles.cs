using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EtfSA.Integrations.Contracts.Dtos.Tau;

/// <summary>
/// Person roles response from TAU: /rest/persons/{id}/roles
/// </summary>
public class TauPersonRoles
{
    [JsonPropertyName("elements")]
    public List<TauPersonRole> Elements { get; set; } = [];
}

public class TauPersonRole
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("links")]
    public List<TauLink>? Links { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }
}
