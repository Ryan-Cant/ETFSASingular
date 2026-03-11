namespace EtfSA.BackgroundServices.Models;

using System.Collections.Generic;
using System.Text.Json.Serialization;

// GET /rest/contracts/{urn}/fee_configuration response
internal sealed class TauFeeConfigurationResponse
{
    [JsonPropertyName("ifa_fixed_fee_rules")]
    public TauFeeRules? IfaFixedFeeRules { get; set; }
}

internal sealed class TauFeeRules
{
    [JsonPropertyName("elements")]
    public List<TauFeeRuleElement>? Elements { get; set; }
}

internal sealed class TauFeeRuleElement
{
    [JsonPropertyName("fixed_rate")]
    public TauFeeRate? FixedRate { get; set; }
}

internal sealed class TauFeeRate
{
    [JsonPropertyName("number")]
    public string? Number { get; set; }
}

// POST /rest/fees (fee change request)
internal sealed class TauFeeChangeRequest
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.fee.FeeChangeSet+json";

    [JsonPropertyName("contract")]
    public TauReference? Contract { get; set; }

    [JsonPropertyName("ifa_fixed_fee_rule")]
    public TauFeeChangeRule? IfaFixedFeeRule { get; set; }
}

internal sealed class TauFeeChangeRule
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.fee.IFAFixedFeeRule+json";

    [JsonPropertyName("fixed_rate")]
    public TauFeeRate? FixedRate { get; set; }
}
