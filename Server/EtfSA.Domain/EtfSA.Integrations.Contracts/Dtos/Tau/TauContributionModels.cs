using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EtfSA.Integrations.Contracts.Dtos.Tau;

/// <summary>
/// Recurring/lump-sum contributions from TAU: /rest/contracts/{number}/recurring_contributions
/// </summary>
public class TauRecurringContributions
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("elements")]
    public List<TauRecurringContributionElement> Elements { get; set; } = [];
}

public class TauRecurringContributionElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("ref_id")]
    public object? RefId { get; set; }

    [JsonPropertyName("links")]
    public TauContributionLinks? Links { get; set; }

    [JsonPropertyName("start_date")]
    public DateTime? StartDate { get; set; }

    [JsonPropertyName("end_date")]
    public DateTime? EndDate { get; set; }

    [JsonPropertyName("contribution_day")]
    public int? ContributionDay { get; set; }

    [JsonPropertyName("frequency")]
    public TauFrequency? Frequency { get; set; }

    [JsonPropertyName("next_collection_date")]
    public string? NextCollectionDate { get; set; }

    [JsonPropertyName("initial_contribution")]
    public TauValueHolder? InitialContribution { get; set; }

    [JsonPropertyName("next_collection_amount")]
    public TauValueHolder? NextCollectionAmount { get; set; }

    [JsonPropertyName("last_processed_date")]
    public string? LastProcessedDate { get; set; }

    [JsonPropertyName("bank_account")]
    public TauBankAccountRef? BankAccount { get; set; }

    [JsonPropertyName("investable_choice")]
    public TauInvestableChoice? InvestableChoice { get; set; }
}

/// <summary>
/// Links object for contribution elements with self link.
/// </summary>
public class TauContributionLinks
{
    [JsonPropertyName("self")]
    public TauLink? Self { get; set; }

    [JsonPropertyName("investable_selections")]
    public TauLink? InvestableSelections { get; set; }
}

public class TauFrequency
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

public class TauBankAccountRef
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("ref_id")]
    public object? RefId { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("links")]
    public List<TauLink>? Links { get; set; }
}

public class TauInvestableChoice
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("investable_selections")]
    public TauInvestableSelections? InvestableSelections { get; set; }

    [JsonPropertyName("locked")]
    public bool Locked { get; set; }
}

public class TauInvestableSelections
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("elements")]
    public List<TauInvestableSelectionElement> Elements { get; set; } = [];

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public class TauInvestableSelectionElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("investable")]
    public TauInvestable? Investable { get; set; }

    [JsonPropertyName("percentage_allocation")]
    public TauValueHolder? PercentageAllocation { get; set; }
}

public class TauInvestable
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("all_ids")]
    public List<string>? AllIds { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("links")]
    public List<TauLink>? Links { get; set; }
}

/// <summary>
/// Lump-sum contributions from TAU: /rest/contracts/{number}/lump_sum_contributions
/// </summary>
public class TauLumpSumContributions
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("elements")]
    public List<TauLumpSumContributionElement> Elements { get; set; } = [];
}

public class TauLumpSumContributionElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("links")]
    public TauContributionLinks? Links { get; set; }

    [JsonPropertyName("instruction_state")]
    public string? InstructionState { get; set; }

    [JsonPropertyName("instruction_type")]
    public string? InstructionType { get; set; }

    [JsonPropertyName("initial_contribution")]
    public TauValueHolder? InitialContribution { get; set; }

    [JsonPropertyName("lump_sum_amount")]
    public TauValueHolder? LumpSumAmount { get; set; }

    [JsonPropertyName("method_of_payment")]
    public string? MethodOfPayment { get; set; }

    [JsonPropertyName("start_date")]
    public DateTime? StartDate { get; set; }

    [JsonPropertyName("contribution_date")]
    public DateTime? ContributionDate { get; set; }

    [JsonPropertyName("deposit_date")]
    public DateTime? DepositDate { get; set; }

    [JsonPropertyName("investable_choice")]
    public TauInvestableChoice? InvestableChoice { get; set; }

    [JsonPropertyName("bank_account")]
    public TauBankAccountRef? BankAccount { get; set; }

    [JsonPropertyName("started")]
    public bool Started { get; set; }

    [JsonPropertyName("done")]
    public bool Done { get; set; }

    [JsonPropertyName("number")]
    public decimal Number { get; set; }
}
