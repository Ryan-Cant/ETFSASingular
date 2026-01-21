namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using ET.Api.Models.Base;
  using Newtonsoft.Json;

  public class KYCDDInvestor
  {
    [JsonProperty("client_id")]
    public Guid ClientID { get; set; }

    [JsonProperty("custom_id")]
    public string CustomID { get; set; }

    [JsonProperty("step")]
    public string Step { get; set; }

    [JsonProperty("is_the_investor_registered_for_personal_income")]
    public string IsInvestorRegisteredForPersonalIncome { get; set; }

    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("initials")]
    public string Initials { get; set; }

    [JsonProperty("given_name")]
    public string GivenName { get; set; }

    [JsonProperty("family_name")]
    public string FamilyName { get; set; }

    [JsonProperty("name")]
    public string FullName { get; set; }

    [JsonProperty("sex")]
    public string Sex { get; set; }

    [JsonProperty("occupation")]
    public string Occupation { get; set; }

    [JsonProperty("email")]
    public string Email { get; set; }

    [JsonProperty("cell_number")]
    public string CellNumber { get; set; }

    [JsonProperty("work_number")]
    public string WorkNumber { get; set; }

    [JsonProperty("home_number")]
    public string HomeNumber { get; set; }

    [JsonProperty("national_id")]
    public string NationalID { get; set; }

    [JsonProperty("bday")]
    public DateTime? Birthday { get; set; }

    [JsonProperty("passport_number")]
    public string PassportNumber { get; set; }

    [JsonProperty("place_of_issue")]
    public string PlaceOfIssue { get; set; }

    [JsonProperty("passport_expiry_date")]
    public DateTime? PassportExpiryDate { get; set; }

    [JsonProperty("income_tax_number")]
    public string IncomeTaxNumber { get; set; }

    [JsonProperty("are_you_registered_for_tax_in_another_country")]
    public string RegisteredForTaxInAnotherCountry { get; set; }

    [JsonProperty("country_that_you_are_registered_for_tax_in")]
    public string TaxRegisteredCountry { get; set; }

    [JsonProperty("foreign_tax_number")]
    public string ForeignTaxNumber { get; set; }

    [JsonProperty("bank_name")]
    public string BankName { get; set; }

    [JsonProperty("bank_account_number")]
    public string BankAccountNumber { get; set; }

    [JsonProperty("bank_account_holder")]
    public string BankAccountHolder { get; set; }

    [JsonProperty("bank_branch_code")]
    public string BankBranchCode { get; set; }

    [JsonProperty("account_type")]
    public string AccountType { get; set; }

    [JsonProperty("physical_address_line_1")]
    public string PhysicalAddressLine1 { get; set; }

    [JsonProperty("physical_address_line_2")]
    public string PhysicalAddressLine2 { get; set; }

    [JsonProperty("physical_address_line_3")]
    public string PhysicalAddressLine3 { get; set; }

    [JsonProperty("physical_city")]
    public string PhysicalCity { get; set; }

    [JsonProperty("physical_suburb")]
    public string PhysicalSuburb { get; set; }

    [JsonProperty("physical_province")]
    public string PhysicalProvince { get; set; }

    [JsonProperty("physical_country")]
    public string PhysicalCountry { get; set; }

    [JsonProperty("physical_postal_code")]
    public string PhysicalPostalCode { get; set; }

    [JsonProperty("do_you_have_a_different_postal_address")]
    public string HasDifferentPostalAddress { get; set; }

    [JsonProperty("postal_address_line_1")]
    public string PostalAddressLine1 { get; set; }

    [JsonProperty("postal_address_line_2")]
    public string PostalAddressLine2 { get; set; }

    [JsonProperty("postal_address_line_3")]
    public string PostalAddressLine3 { get; set; }

    [JsonProperty("postal_city")]
    public string PostalCity { get; set; }

    [JsonProperty("postal_country")]
    public string PostalCountry { get; set; }

    [JsonProperty("postal_postal_code")]
    public string PostalPostalCode { get; set; }

    [JsonProperty("client_risk_score")]
    public int ClientRiskScore { get; set; }

    [JsonProperty("created_date")]
    public DateTime CreatedDate { get; set; }

    [JsonProperty("date_entered_current_step")]
    public DateTime DateEnteredCurrentStep { get; set; }

    [JsonProperty("status_type_id")]
    public Guid StatusTypeID { get; set; }

    [JsonProperty("parent_guardian_information")]
    public List<ParentGuardian> ParentGuardianInformation { get; set; }

    [JsonProperty("3rd_party_bank_details")]
    public List<ThirdPartyBankDetails> ThirdPartyBankDetails { get; set; }

    [JsonProperty("status")]
    public string Status { get; set; }

    [JsonProperty("is_politically_sensitive")]
    public string IsPoliticallySensitive { get; set; }

    [JsonProperty("politically_sensitive_jurisdiction")]
    public string PoliticallySensitiveJurisdiction { get; set; }

    [JsonProperty("politically_sensitive_position")]
    public string PoliticallySensitivePosition { get; set; }

    [JsonProperty("politically_sensitive_year")]
    public string PoliticallySensitiveYear { get; set; }

    [JsonProperty("politically_sensitive_duration")]
    public string PoliticallySensitiveDuration { get; set; }

    [JsonProperty("which_type_of_investment_would_you_like_to_open")]
    private string PortfolioTypesSelectionJson { get; set; }

    public List<string> PortfolioTypesSelection
    {
      get => JsonConvert.DeserializeObject<List<string>>(this.PortfolioTypesSelectionJson ?? "[]");
    }
  }

  public class ParentGuardian
  {
    [JsonProperty("client_id")]
    public Guid ClientId { get; set; }

    [JsonProperty("custom_id")]
    public string CustomId { get; set; }

    [JsonProperty("step")]
    public string Step { get; set; }

    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("initials")]
    public string Initials { get; set; }

    [JsonProperty("given_name")]
    public string GivenName { get; set; }

    [JsonProperty("family_name")]
    public string FamilyName { get; set; }

    [JsonProperty("sex")]
    public string Sex { get; set; }

    [JsonProperty("occupation")]
    public string Occupation { get; set; }

    [JsonProperty("capacity")]
    public string Capacity { get; set; }

    [JsonProperty("email_address")]
    public string EmailAddress { get; set; }

    [JsonProperty("cell_number")]
    public string CellNumber { get; set; }

    [JsonProperty("work_number")]
    public string WorkNumber { get; set; }

    [JsonProperty("home_number")]
    public string HomeNumber { get; set; }

    [JsonProperty("national_id")]
    public string IDNo { get; set; }

    [JsonProperty("bday")]
    public DateTime? Birthday { get; set; }

    [JsonProperty("passport_number")]
    public string PassportNumber { get; set; }

    [JsonProperty("place_of_issue")]
    public string PlaceOfIssue { get; set; }

    [JsonProperty("passport_expiry_date")]
    public DateTime? PassportExpiryDate { get; set; }

    [JsonProperty("income_tax_number")]
    public string IncomeTaxNumber { get; set; }

    [JsonProperty("are_you_registered_for_tax_in_another_country")]
    public string RegisteredForTaxInAnotherCountry { get; set; }

    [JsonProperty("country_that_you_are_registered_for_tax_in")]
    public string TaxRegisteredCountry { get; set; }

    [JsonProperty("foreign_tax_number")]
    public string ForeignTaxNumber { get; set; }

    [JsonProperty("address_line1")]
    public string AddressLine1 { get; set; }

    [JsonProperty("address_line2")]
    public string AddressLine2 { get; set; }

    [JsonProperty("address_level1")]
    public string AddressLevel1 { get; set; }

    [JsonProperty("address_level2")]
    public string AddressLevel2 { get; set; }

    [JsonProperty("address_level4")]
    public string AddressLevel4 { get; set; }

    [JsonProperty("country")]
    public string Country { get; set; }

    [JsonProperty("province")]
    public string Province { get; set; }

    [JsonProperty("postal_code")]
    public string PostalCode { get; set; }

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

    [JsonProperty("parent_workflow_id")]
    public Guid ParentWorkflowId { get; set; }

    [JsonProperty("relation_process_flow_id")]
    public Guid RelationProcessFlowId { get; set; }

    [JsonProperty("relation_number")]
    public string RelationNumber { get; set; }

    [JsonProperty("sibling_count")]
    public int SiblingCount { get; set; }

    [JsonProperty("parent_status_type_id")]
    public Guid ParentStatusTypeId { get; set; }

    [JsonProperty("is_politically_sensitive")]
    public string IsPoliticallySensitive { get; set; }

    [JsonProperty("politically_sensitive_jurisdiction")]
    public string PoliticallySensitiveJurisdiction { get; set; }

    [JsonProperty("politically_sensitive_position")]
    public string PoliticallySensitivePosition { get; set; }

    [JsonProperty("politically_sensitive_year")]
    public string PoliticallySensitiveYear { get; set; }

    [JsonProperty("politically_sensitive_duration")]
    public string PoliticallySensitiveDuration { get; set; }

    [JsonProperty("identity_document")]
    public KYCDDDocument IdentityDocument { get; set; }

    [JsonProperty("proof_of_address")]
    public KYCDDDocument ProofOfAddress { get; set; }

    [JsonProperty("proof_of_tax")]
    public KYCDDDocument ProofOfTax { get; set; }
  }

  public class ThirdPartyBankDetails
  {
    [JsonProperty("client_id")]
    public Guid ClientID { get; set; }

    [JsonProperty("bank_name")]
    public string BankName { get; set; }

    [JsonProperty("bank_account_number")]
    public string BankAccountNumber { get; set; }

    [JsonProperty("bank_account_holder")]
    public string BankAccountHolder { get; set; }

    [JsonProperty("bank_branch_code")]
    public string BankBranchCode { get; set; }

    [JsonProperty("account_type")]
    public string AccountType { get; set; }

    [JsonProperty("family_name")]
    public string FamilyName { get; set; }

    [JsonProperty("initials")]
    public string Initials { get; set; }

    [JsonProperty("national_id")]
    public string NationalID { get; set; }

    [JsonProperty("3rd_party_banking_documents")]
    public KYCDDDocument ThirdPartyBankingDocument { get; set; }
  }
}
