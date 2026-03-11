namespace EtfSA.BackgroundServices.Models;

using System.Collections.Generic;
using System.Text.Json.Serialization;

// Shared reference type used by TAU for URN references
internal sealed class TauReference
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.Reference+json";

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

// Response from any TAU POST/PUT that includes HATEOAS links
internal sealed class TauLinkedResponse
{
    [JsonPropertyName("all_ids")]
    public List<string>? AllIds { get; set; }

    [JsonPropertyName("links")]
    public List<TauResponseLink>? Links { get; set; }
}

internal sealed class TauResponseLink
{
    [JsonPropertyName("rel")]
    public string? Rel { get; set; }

    [JsonPropertyName("href")]
    public string? Href { get; set; }
}

// POST /rest/party/people/{urn}/contact_detail
internal sealed class TauContactDetail
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.party.ContactDetails+json";

    [JsonPropertyName("cell")]
    public string Cell { get; set; } = "";

    [JsonPropertyName("description")]
    public string Description { get; set; } = "";

    [JsonPropertyName("email_address")]
    public string EmailAddress { get; set; } = "";

    [JsonPropertyName("fax")]
    public string Fax { get; set; } = "";

    [JsonPropertyName("fax_recipient")]
    public string FaxRecipient { get; set; } = "";

    [JsonPropertyName("home_phone")]
    public string HomePhone { get; set; } = "";

    [JsonPropertyName("work_phone")]
    public string WorkPhone { get; set; } = "";

    [JsonPropertyName("party")]
    public TauReference? Party { get; set; }
}

// POST /rest/party/people/{urn}/personal_detail
internal sealed class TauPersonalDetail
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.party.person.PersonalDetail+json";

    [JsonPropertyName("first_names")]
    public string FirstNames { get; set; } = "";

    [JsonPropertyName("surname")]
    public string Surname { get; set; } = "";

    [JsonPropertyName("id_number")]
    public string IdNumber { get; set; } = "";

    [JsonPropertyName("initials")]
    public string Initials { get; set; } = "";

    [JsonPropertyName("date_of_birth")]
    public string DateOfBirth { get; set; } = "";

    [JsonPropertyName("gender")]
    public TauReference? Gender { get; set; }

    [JsonPropertyName("language")]
    public TauReference? Language { get; set; }

    [JsonPropertyName("marital_status")]
    public TauReference? MaritalStatus { get; set; }

    [JsonPropertyName("title")]
    public TauReference? Title { get; set; }

    [JsonPropertyName("passport_number")]
    public string? PassportNumber { get; set; }

    [JsonPropertyName("passport_country_of_issue")]
    public TauReference? PassportCountryOfIssue { get; set; }
}

// POST /rest/party/people/{urn}/physical_address
internal sealed class TauPhysicalAddress
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.party.Address+json";

    [JsonPropertyName("address_owner")]
    public TauReference? AddressOwner { get; set; }

    [JsonPropertyName("line1")]
    public string Line1 { get; set; } = "";

    [JsonPropertyName("line2")]
    public string Line2 { get; set; } = "";

    [JsonPropertyName("line3")]
    public string Line3 { get; set; } = "";

    [JsonPropertyName("suburb")]
    public string Suburb { get; set; } = "";

    [JsonPropertyName("city")]
    public string City { get; set; } = "";

    [JsonPropertyName("region")]
    public string Region { get; set; } = "";

    [JsonPropertyName("code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("country")]
    public TauReference? Country { get; set; }
}

// POST /rest/party/people (create new person)
internal sealed class TauPersonCreate
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.party.person.Person+json";

    [JsonPropertyName("personal_detail")]
    public TauPersonalDetail? PersonalDetail { get; set; }

    [JsonPropertyName("contact_details")]
    public TauContactDetail? ContactDetails { get; set; }

    [JsonPropertyName("physical_address")]
    public TauPhysicalAddress? PhysicalAddress { get; set; }
}

// POST /rest/role/investors (create investor role)
internal sealed class TauInvestorRole
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.contract.Investor+json";

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("party")]
    public TauReference? Party { get; set; }

    [JsonPropertyName("delivery_communication_preference")]
    public TauReference? DeliveryCommunicationPreference { get; set; }

    [JsonPropertyName("tax_residence_configuration")]
    public TauTaxResidenceConfiguration? TaxResidenceConfiguration { get; set; }
}

// Tax residences
internal sealed class TauTaxResidenceConfiguration
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.party.TaxResidenceConfiguration+json";

    [JsonPropertyName("tax_residences")]
    public TauTaxResidenceList? TaxResidences { get; set; }
}

internal sealed class TauTaxResidenceList
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.common.UnpaginatedList+json";

    [JsonPropertyName("elements")]
    public List<TauTaxResidence>? Elements { get; set; }
}

internal sealed class TauTaxResidence
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.party.TaxResidence+json";

    [JsonPropertyName("tax_number")]
    public string TaxNumber { get; set; } = "";

    [JsonPropertyName("country")]
    public TauReference? Country { get; set; }
}

// POST /rest/contracts (create contract)
internal sealed class TauContractCreate
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.contract.Contract+json";

    [JsonPropertyName("commencement_date")]
    public string CommencementDate { get; set; } = "";

    [JsonPropertyName("agency")]
    public TauReference? Agency { get; set; }

    [JsonPropertyName("ifa")]
    public TauReference? Ifa { get; set; }

    [JsonPropertyName("investor")]
    public TauReference? Investor { get; set; }

    [JsonPropertyName("fee_split")]
    public TauReference? FeeSplit { get; set; }

    [JsonPropertyName("fee_structure_name")]
    public TauReference? FeeStructureName { get; set; }

    [JsonPropertyName("product")]
    public TauReference? Product { get; set; }

    [JsonPropertyName("brand")]
    public TauReference? Brand { get; set; }
}

// AEOI Status
internal sealed class TauAeoiStatus
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.contract.AEOIStatus+json";

    [JsonPropertyName("is_self_certified")]
    public bool IsSelfCertified { get; set; } = true;

    [JsonPropertyName("self_certification_received_date")]
    public string SelfCertificationReceivedDate { get; set; } = "";
}

// POST /rest/fund_raising_strategies
internal sealed class TauFundRaisingStrategy
{
    [JsonPropertyName("media_type")]
    public string MediaType { get; set; } = "application/vnd.net.lautus.gls.fundraisingstrategy.FundRaisingStrategySelection+json";

    [JsonPropertyName("contract")]
    public TauReference? Contract { get; set; }

    [JsonPropertyName("name")]
    public TauReference? Name { get; set; }

    [JsonPropertyName("strategy")]
    public string Strategy { get; set; } = "";

    [JsonPropertyName("instrument")]
    public TauReference? Instrument { get; set; }
}

// GET /rest/party/people/{urn}/roles response
internal sealed class TauPersonRolesResponse
{
    [JsonPropertyName("elements")]
    public List<TauPersonRoleElement>? Elements { get; set; }
}

internal sealed class TauPersonRoleElement
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("contracts")]
    public TauContractList? Contracts { get; set; }
}

internal sealed class TauContractList
{
    [JsonPropertyName("elements")]
    public List<TauContractElement>? Elements { get; set; }
}

internal sealed class TauContractElement
{
    [JsonPropertyName("all_ids")]
    public List<string>? AllIds { get; set; }
}
