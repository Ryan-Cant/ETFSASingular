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

/// <summary>
/// Tax-free contributions from TAU: /rest/contracts/{number}/tax_free_contributions
/// </summary>
public class TauTaxFreeContributions
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("elements")]
    public List<TauTaxFreeContributionElement> Elements { get; set; } = [];
}

public class TauTaxFreeContributionElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("tax_year")]
    public TauTaxYear? TaxYear { get; set; }

    [JsonPropertyName("contributions")]
    public TauContributionsList? Contributions { get; set; }

    [JsonPropertyName("lifetime_total")]
    public TauValueHolder? LifetimeTotal { get; set; }

    [JsonPropertyName("year_total")]
    public TauValueHolder? YearTotal { get; set; }
}

public class TauTaxYear
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("open")]
    public bool Open { get; set; }

    [JsonPropertyName("period")]
    public TauTaxYearPeriod? Period { get; set; }
}

public class TauTaxYearPeriod
{
    [JsonPropertyName("start_date")]
    public DateTime StartDate { get; set; }

    [JsonPropertyName("end_date")]
    public DateTime EndDate { get; set; }
}

public class TauContributionsList
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("elements")]
    public List<TauContributionElement> Elements { get; set; } = [];
}

public class TauContributionElement
{
    [JsonPropertyName("media_type")]
    public string? MediaType { get; set; }

    [JsonPropertyName("instruction_state")]
    public string? InstructionState { get; set; }

    [JsonPropertyName("instruction_type")]
    public string? InstructionType { get; set; }

    [JsonPropertyName("premium")]
    public TauValueHolder? Premium { get; set; }

    [JsonPropertyName("premium_date")]
    public string? PremiumDate { get; set; }

    [JsonPropertyName("cash_in_date")]
    public string? CashInDate { get; set; }
}
