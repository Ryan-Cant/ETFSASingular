namespace ET.Api.Models.Base
{
  using System;
  using System.Collections.Generic;
  using Newtonsoft.Json;
  using Singular.Documents;

  public class KYCDDClubStokvelAssociation
  {
    [JsonProperty("client_id")]
    public Guid ClientId { get; set; }

    [JsonProperty("custom_id")]
    public string CustomId { get; set; }

    [JsonProperty("step")]
    public string Step { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("entity_type")]
    public string EntityType { get; set; }

    [JsonProperty("chairperson")]
    public string Chairperson { get; set; }

    [JsonProperty("secretary")]
    public string Secretary { get; set; }

    [JsonProperty("treasurer")]
    public string Treasurer { get; set; }

    [JsonProperty("list_of_other_members")]
    public string ListOfOtherMembers { get; set; }

    [JsonProperty("authorised_representative_s")]
    public string AuthorisedRepresentatives { get; set; }

    [JsonProperty("number_of_authorised_representatives")]
    public string NumberOfAuthorisedRepresentatives { get; set; }

    [JsonProperty("bank_name")]
    public string BankName { get; set; }

    [JsonProperty("account_holder")]
    public string AccountHolder { get; set; }

    [JsonProperty("account_number")]
    public string AccountNumber { get; set; }

    [JsonProperty("branch_code")]
    public string BranchCode { get; set; }

    [JsonProperty("account_type")]
    public string AccountType { get; set; }

    [JsonProperty("entity_unique_code")]
    public string EntityUniqueCode { get; set; }

    [JsonProperty("trading_address_string")]
    public string TradingAddressString { get; set; }

    [JsonProperty("registration_number")]
    public string RegistrationNumber { get; set; }

    [JsonProperty("list_of_members")]
    public string ListOfMembers { get; set; }

    [JsonProperty("authorised_person_email")]
    public string AuthorisedPersonEmail { get; set; }

    [JsonProperty("client_risk_score")]
    public int ClientRiskScore { get; set; }

    [JsonProperty("initials")]
    public string Initials { get; set; }

    [JsonProperty("created_date")]
    public DateTime CreatedDate { get; set; }

    [JsonProperty("date_entered_current_step")]
    public DateTime DateEnteredCurrentStep { get; set; }

    [JsonProperty("status_type_id")]
    public Guid StatusTypeId { get; set; }

    [JsonProperty("authorised_representative")]
    public List<AuthorisedRepresentative> AuthorisedRepresentativesList { get; set; }

    [JsonProperty("constitution")]
    public Document Constitution { get; set; }
  }
}
