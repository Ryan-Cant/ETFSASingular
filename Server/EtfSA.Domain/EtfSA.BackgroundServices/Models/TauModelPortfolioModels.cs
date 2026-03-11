namespace EtfSA.BackgroundServices.Models;

using System.Collections.Generic;
using System.Text.Json.Serialization;

// GET /rest/model_portfolios/{urn}/investment_choice/?effective_date={date}
internal sealed class TauInvestmentChoiceResponse
{
    [JsonPropertyName("investment_choices")]
    public TauInvestmentChoices? InvestmentChoices { get; set; }
}

internal sealed class TauInvestmentChoices
{
    [JsonPropertyName("elements")]
    public List<TauInvestmentChoiceElement>? Elements { get; set; }
}

internal sealed class TauInvestmentChoiceElement
{
    [JsonPropertyName("instrument_selections")]
    public TauInstrumentSelections? InstrumentSelections { get; set; }
}

internal sealed class TauInstrumentSelections
{
    [JsonPropertyName("elements")]
    public List<TauInstrumentSelectionElement>? Elements { get; set; }
}

internal sealed class TauInstrumentSelectionElement
{
    [JsonPropertyName("instrument")]
    public TauInstrumentText? Instrument { get; set; }

    [JsonPropertyName("percentage_allocation")]
    public TauPercentageAllocation? PercentageAllocation { get; set; }
}

internal sealed class TauInstrumentText
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }
}

internal sealed class TauPercentageAllocation
{
    [JsonPropertyName("number")]
    public string? Number { get; set; }
}
