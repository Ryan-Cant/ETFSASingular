using System;
using ET.Api.Models.Base;
using Newtonsoft.Json;

public class AuthorisedRepresentative
{
  [JsonProperty("client_id")]
  public Guid ClientID { get; set; }

  [JsonProperty("custom_id")]
  public string CustomId { get; set; }

  [JsonProperty("step")]
  public string Step { get; set; }

  [JsonProperty("family_name")]
  public string LastName { get; set; }

  [JsonProperty("given_name")]
  public string FirstName { get; set; }

  [JsonProperty("sex")]
  public string Sex { get; set; }

  [JsonProperty("national_id")]
  public string NationalId { get; set; }

  [JsonProperty("bday")]
  public DateTime DateOfBirth { get; set; }

  [JsonProperty("address_line1")]
  public string AddressLine1 { get; set; }

  [JsonProperty("address_line2")]
  public string AddressLine2 { get; set; }

  [JsonProperty("income_tax_number")]
  public string IncomeTaxNumber { get; set; }

  [JsonProperty("initials")]
  public string Initials { get; set; }

  [JsonProperty("title")]
  public string Title { get; set; }

  [JsonProperty("occupation")]
  public string Occupation { get; set; }

  [JsonProperty("capacity")]
  public string Capacity { get; set; }

  [JsonProperty("marital_status")]
  public string MaritalStatus { get; set; }

  [JsonProperty("email_address")]
  public string EmailAddress { get; set; }

  [JsonProperty("cell_number")]
  public string CellNumber { get; set; }

  [JsonProperty("work_number")]
  public string WorkNumber { get; set; }

  [JsonProperty("home_number")]
  public string HomeNumber { get; set; }

  [JsonProperty("passport_number")]
  public string PassportNumber { get; set; }

  [JsonProperty("place_of_issue")]
  public string PlaceOfIssue { get; set; }

  [JsonProperty("passport_expiry_date")]
  public string PassportExpiryDate { get; set; }

  [JsonProperty("are_you_registered_for_tax_in_another_country")]
  public string AreYouRegisteredForTaxInAnotherCountry { get; set; }

  [JsonProperty("country_that_you_are_registered_for_tax_in")]
  public string CountryThatYouAreRegisteredForTaxIn { get; set; }

  [JsonProperty("foreign_tax_number")]
  public string ForeignTaxNumber { get; set; }

  [JsonProperty("i_consider_myself_to_be_or_to_be_associated_with")]
  public string IConsiderMyselfToBeOrToBeAssociatedWith { get; set; }

  [JsonProperty("jurisdiction")]
  public string Jurisdiction { get; set; }

  [JsonProperty("position")]
  public string Position { get; set; }

  [JsonProperty("year")]
  public string Year { get; set; }

  [JsonProperty("duration")]
  public string Duration { get; set; }

  [JsonProperty("address_level1")]
  public string AddressLevel1 { get; set; }

  [JsonProperty("address_level2")]
  public string AddressLevel2 { get; set; }

  [JsonProperty("province")]
  public string Province { get; set; }

  [JsonProperty("country")]
  public string Country { get; set; }

  [JsonProperty("postal_code")]
  public string PostalCode { get; set; }

  [JsonProperty("authd_rep_full_name")]
  public string AuthdRepFullName { get; set; }

  [JsonProperty("id_or_passport_number")]
  public string IdOrPassportNumber { get; set; }

  [JsonProperty("physical_excl_postal_code")]
  public string PhysicalExclPostalCode { get; set; }

  [JsonProperty("contact_number")]
  public string ContactNumber { get; set; }

  [JsonProperty("name")]
  public string Name { get; set; }

  [JsonProperty("client_risk_score")]
  public int ClientRiskScore { get; set; }

  [JsonProperty("initials_ex_last_name")]
  public string InitialsExLastName { get; set; }

  [JsonProperty("created_date")]
  public DateTime CreatedDate { get; set; }

  [JsonProperty("date_entered_current_step")]
  public DateTime DateEnteredCurrentStep { get; set; }

  [JsonProperty("status_type_id")]
  public Guid StatusTypeId { get; set; }

  [JsonProperty("identity_document")]
  public KYCDDDocument IdentityDocument { get; set; }

  [JsonProperty("proof_of_address")]
  public KYCDDDocument ProofOfAddress { get; set; }

  [JsonProperty("proof_of_tax")]
  public KYCDDDocument ProofOfTax { get; set; }
}