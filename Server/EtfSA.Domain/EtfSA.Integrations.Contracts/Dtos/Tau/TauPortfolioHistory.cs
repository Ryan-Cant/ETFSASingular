using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EtfSA.Integrations.Contracts.Dtos.Tau;

/// <summary>
/// Response from TAU: /rest/contracts/{id}/portfolio/total/?cash=No&amp;frequency=...
/// </summary>
public class TauPortfolioHistory
{
    [JsonPropertyName("elements")]
    public List<TauValueAtDate> Elements { get; set; } = [];
}

public class TauValueAtDate
{
    [JsonPropertyName("valuation_date")]
    public DateTime ValuationDate { get; set; }

    [JsonPropertyName("portfolio_values")]
    public TauElementList<TauHistoryPortfolio>? PortfolioValues { get; set; }

    [JsonPropertyName("total")]
    public TauValueHolder? Total { get; set; }
}

public class TauHistoryPortfolio
{
    [JsonPropertyName("portfolio_name")]
    public string? PortfolioName { get; set; }

    [JsonPropertyName("unit_values")]
    public TauElementList<TauHistoryInstrumentBalance>? Instruments { get; set; }
}

public class TauHistoryInstrumentBalance
{
    [JsonPropertyName("instrument")]
    public TauHistoryInstrument? Instrument { get; set; }

    [JsonPropertyName("price")]
    public TauValueHolder? Price { get; set; }

    [JsonPropertyName("value_available")]
    public TauValueHolder? Value { get; set; }
}

public class TauHistoryInstrument
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
