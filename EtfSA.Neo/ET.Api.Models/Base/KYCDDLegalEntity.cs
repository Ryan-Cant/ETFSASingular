namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using Newtonsoft.Json;

  public class KYCDDLegalEntity
  {
    [JsonProperty("client_id")]
    public Guid ClientID { get; set; }

    [JsonProperty("custom_id")]
    public string CustomId { get; set; }

    [JsonProperty("step")]
    public string Step { get; set; }

    [JsonProperty("type_of_entity")]
    public string TypeOfEntity { get; set; }

    [JsonProperty("trading_address_string")]
    public string TradingAddressString { get; set; }

    [JsonProperty("registration_number")]
    public string RegistrationNumber { get; set; }

    [JsonProperty("entity_name")]
    public string EntityName { get; set; }

    [JsonProperty("authorised_person_email")]
    public string AuthorisedPersonEmail { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("trading_name")]
    public string TradingName { get; set; }

    [JsonProperty("list_of_members_directors")]
    public string ListOfMembersDirectors { get; set; }

    [JsonProperty("entity_type")]
    public string EntityType { get; set; }

    [JsonProperty("number_of_directors")]
    public string NumberOfDirectors { get; set; }

    [JsonProperty("address_line1")]
    public string AddressLine1 { get; set; }

    [JsonProperty("address_line2")]
    public string AddressLine2 { get; set; }

    [JsonProperty("address_line3")]
    public string AddressLine3 { get; set; }

    [JsonProperty("address_level2")]
    public string AddressLevel2 { get; set; }

    [JsonProperty("province")]
    public string Province { get; set; }

    [JsonProperty("country")]
    public string Country { get; set; }

    [JsonProperty("postal_code")]
    public string PostalCode { get; set; }

    [JsonProperty("entity_postal_address")]
    public string EntityPostalAddress { get; set; }

    [JsonProperty("how_many_shareholders_own_more_than_5")]
    public string HowManyShareholdersOwnMoreThan5 { get; set; }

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

    [JsonProperty("is_the_entity_listed")]
    public string IsTheEntityListed { get; set; }

    [JsonProperty("is_the_entity_vat_registered")]
    public string IsTheEntityVatRegistered { get; set; }

    [JsonProperty("is_the_entity_registered_for_tax_in_another")]
    public string IsTheEntityRegisteredForTaxInAnother { get; set; }

    [JsonProperty("other_tax_number")]
    public string OtherTaxNumber { get; set; }

    [JsonProperty("is_the_entity_exempt_from_paying_dividend")]
    public string IsTheEntityExemptFromPayingDividend { get; set; }

    [JsonProperty("if_yes_please_select_the_reason_for_exemption")]
    public string IfYesPleaseSelectTheReasonForExemption { get; set; }

    [JsonProperty("is_the_entity_exempt_from_paying_tax")]
    public string OtherTaxCountry { get; set; }

    [JsonProperty("tax_reference_number")]
    public string TaxReferenceNumber { get; set; }

    [JsonProperty("vat_number")]
    public string VatNumber { get; set; }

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
    public List<AuthorisedRepresentative> AuthorisedRepresentative { get; set; }

    [JsonProperty("shareholders")]
    public List<Shareholder> Shareholders { get; set; }
  }

  public class Shareholder
  {
    [JsonProperty("client_id")]
    public Guid ClientId { get; set; }

    [JsonProperty("custom_id")]
    public string CustomId { get; set; }

    [JsonProperty("step")]
    public string Step { get; set; }

    [JsonProperty("type_of_shareholder")]
    public string TypeOfShareholder { get; set; }

    [JsonProperty("shareholding")]
    public string Shareholding { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("client_risk_score")]
    public int ClientRiskScore { get; set; }

    [JsonProperty("created_date")]
    public DateTime CreatedDate { get; set; }

    [JsonProperty("date_entered_current_step")]
    public DateTime DateEnteredCurrentStep { get; set; }

    [JsonProperty("status_type_id")]
    public Guid StatusTypeId { get; set; }
  }
}