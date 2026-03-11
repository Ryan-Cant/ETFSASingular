using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EtfSA.Integrations.Contracts.Dtos.Tau;

/// <summary>
/// Response from TAU: /rest/contracts/{id}/portfolio/available/ or /total/
/// </summary>
public class TauAggregatePortfolioValue
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("cash_value")]
    public TauCashValue? CashValue { get; set; }

    [JsonPropertyName("portfolio_values")]
    public TauElementList<TauPortfolioElement>? PortfolioValues { get; set; }

    [JsonPropertyName("total")]
    public TauValueHolder? Total { get; set; }

    [JsonPropertyName("valuation_date")]
    public DateTime? ValuationDate { get; set; }
}

public class TauCashValue
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("percentage_of_aggregate")]
    public TauValueHolder? PercentageOfAggregate { get; set; }

    [JsonPropertyName("total")]
    public TauValueHolder? Total { get; set; }

    [JsonPropertyName("cash_values")]
    public TauElementList<TauCashValueElement>? CashValues { get; set; }
}

public class TauCashValueElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("value")]
    public TauValueHolder? Value { get; set; }
}

public class TauPortfolioElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("portfolio_name")]
    public string? PortfolioName { get; set; }

    [JsonPropertyName("portfolio_ideal")]
    public TauPortfolioIdeal? PortfolioIdeal { get; set; }

    [JsonPropertyName("unit_values")]
    public TauElementList<TauUnitValueElement>? UnitValues { get; set; }

    [JsonPropertyName("value")]
    public TauValueHolder? Value { get; set; }

    [JsonPropertyName("percentage_of_aggregate")]
    public TauValueHolder? PercentageOfAggregate { get; set; }
}

public class TauPortfolioIdeal
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("all_ids")]
    public List<string>? AllIds { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

public class TauUnitValueElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("instrument")]
    public TauInstrumentRef? Instrument { get; set; }

    [JsonPropertyName("price")]
    public TauValueHolder? Price { get; set; }

    [JsonPropertyName("price_date")]
    public DateTime? PriceDate { get; set; }

    [JsonPropertyName("units")]
    public TauValueHolder? Units { get; set; }

    [JsonPropertyName("value")]
    public TauValueHolder? Value { get; set; }

    [JsonPropertyName("value_available")]
    public TauValueHolder? ValueAvailable { get; set; }

    [JsonPropertyName("percentage_of_aggregate")]
    public TauValueHolder? PercentageOfAggregate { get; set; }

    [JsonPropertyName("percentage_of_portfolio")]
    public TauValueHolder? PercentageOfPortfolio { get; set; }
}
