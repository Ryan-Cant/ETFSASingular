using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EtfSA.Integrations.Contracts.Dtos.Tau;

public class TauValueHolder
{
    [JsonPropertyName("number")]
    public decimal Number { get; set; }

    [JsonPropertyName("unit")]
    public TauUnit? Unit { get; set; }

    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }
}

public class TauUnit
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("decimal_places")]
    public int DecimalPlaces { get; set; }

    [JsonPropertyName("display_format")]
    public string? DisplayFormat { get; set; }

    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }
}

public class TauLink
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("rel")]
    public string? Rel { get; set; }

    [JsonPropertyName("href")]
    public string? Href { get; set; }
}

public class TauElementList<T>
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("elements")]
    public List<T> Elements { get; set; } = [];

    [JsonPropertyName("links")]
    public object? Links { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public class TauInstrumentRef
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("all_ids")]
    public List<string>? AllIds { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("active")]
    public bool Active { get; set; }

    [JsonPropertyName("links")]
    public List<TauLink>? Links { get; set; }

    [JsonPropertyName("external_code")]
    public string? ExternalCode { get; set; }

    [JsonPropertyName("decimal_places")]
    public int DecimalPlaces { get; set; }
}
