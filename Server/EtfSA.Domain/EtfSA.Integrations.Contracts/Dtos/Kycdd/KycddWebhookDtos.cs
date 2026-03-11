namespace EtfSA.Integrations.Contracts.Dtos.Kycdd;

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

/// <summary>
/// KYCDD webhook payload for individual investor registration.
/// </summary>
public class KycddInvestorPayload
{
  [JsonPropertyName("ClientID")]
  public string? ClientId { get; set; }

  [JsonPropertyName("FirstName")]
  public string? FirstName { get; set; }

  [JsonPropertyName("MiddleName")]
  public string? MiddleName { get; set; }

  [JsonPropertyName("Surname")]
  public string? Surname { get; set; }

  [JsonPropertyName("Email")]
  public string? Email { get; set; }

  [JsonPropertyName("CellNumber")]
  public string? CellNumber { get; set; }

  [JsonPropertyName("IdNumber")]
  public string? IdNumber { get; set; }

  [JsonPropertyName("PassportNumber")]
  public string? PassportNumber { get; set; }

  [JsonPropertyName("DateOfBirth")]
  public DateTime? DateOfBirth { get; set; }

  [JsonPropertyName("Gender")]
  public string? Gender { get; set; }

  [JsonPropertyName("Title")]
  public string? Title { get; set; }

  [JsonPropertyName("TaxNumber")]
  public string? TaxNumber { get; set; }

  [JsonPropertyName("RegisteredForTaxInAnotherCountry")]
  public string? RegisteredForTaxInAnotherCountry { get; set; }

  [JsonPropertyName("ForeignTaxCountry")]
  public string? ForeignTaxCountry { get; set; }

  [JsonPropertyName("ForeignTaxNumber")]
  public string? ForeignTaxNumber { get; set; }

  [JsonPropertyName("PhysicalAddress1")]
  public string? PhysicalAddress1 { get; set; }

  [JsonPropertyName("PhysicalAddress2")]
  public string? PhysicalAddress2 { get; set; }

  [JsonPropertyName("PhysicalSuburb")]
  public string? PhysicalSuburb { get; set; }

  [JsonPropertyName("PhysicalCity")]
  public string? PhysicalCity { get; set; }

  [JsonPropertyName("PhysicalPostCode")]
  public string? PhysicalPostCode { get; set; }

  [JsonPropertyName("PhysicalProvince")]
  public string? PhysicalProvince { get; set; }

  [JsonPropertyName("PhysicalCountry")]
  public string? PhysicalCountry { get; set; }

  [JsonPropertyName("BankName")]
  public string? BankName { get; set; }

  [JsonPropertyName("AccountHolderName")]
  public string? AccountHolderName { get; set; }

  [JsonPropertyName("AccountType")]
  public string? AccountType { get; set; }

  [JsonPropertyName("BranchNumber")]
  public string? BranchNumber { get; set; }

  [JsonPropertyName("AccountNumber")]
  public string? AccountNumber { get; set; }

  [JsonPropertyName("Status")]
  public string? Status { get; set; }

  [JsonPropertyName("Step")]
  public string? Step { get; set; }

  [JsonPropertyName("ClientRiskScore")]
  public string? ClientRiskScore { get; set; }

  [JsonPropertyName("PoliticallyExposed")]
  public string? PoliticallyExposed { get; set; }

  [JsonPropertyName("PoliticallyExposedRelated")]
  public string? PoliticallyExposedRelated { get; set; }

  [JsonPropertyName("PoliticallyExposedDescription")]
  public string? PoliticallyExposedDescription { get; set; }

  [JsonPropertyName("PortfolioTypesSelection")]
  public KycddPortfolioSelection? PortfolioTypesSelection { get; set; }

  [JsonPropertyName("ParentGuardian")]
  public List<KycddParentGuardian>? ParentGuardian { get; set; }

  [JsonPropertyName("ThirdPartyBankDetails")]
  public List<KycddThirdPartyBankDetails>? ThirdPartyBankDetails { get; set; }
}

/// <summary>
/// Portfolio type selection from KYCDD registration.
/// </summary>
public class KycddPortfolioSelection
{
  [JsonPropertyName("TaxFree")]
  public bool TaxFree { get; set; }

  [JsonPropertyName("Discretionary")]
  public bool Discretionary { get; set; }
}

/// <summary>
/// Parent/guardian info for minor investors.
/// </summary>
public class KycddParentGuardian
{
  [JsonPropertyName("FirstName")]
  public string? FirstName { get; set; }

  [JsonPropertyName("MiddleName")]
  public string? MiddleName { get; set; }

  [JsonPropertyName("Surname")]
  public string? Surname { get; set; }

  [JsonPropertyName("Email")]
  public string? Email { get; set; }

  [JsonPropertyName("CellNumber")]
  public string? CellNumber { get; set; }

  [JsonPropertyName("IdNumber")]
  public string? IdNumber { get; set; }

  [JsonPropertyName("Title")]
  public string? Title { get; set; }

  [JsonPropertyName("Gender")]
  public string? Gender { get; set; }

  [JsonPropertyName("DateOfBirth")]
  public DateTime? DateOfBirth { get; set; }

  [JsonPropertyName("TaxNumber")]
  public string? TaxNumber { get; set; }

  [JsonPropertyName("PhysicalAddress1")]
  public string? PhysicalAddress1 { get; set; }

  [JsonPropertyName("PhysicalAddress2")]
  public string? PhysicalAddress2 { get; set; }

  [JsonPropertyName("PhysicalSuburb")]
  public string? PhysicalSuburb { get; set; }

  [JsonPropertyName("PhysicalCity")]
  public string? PhysicalCity { get; set; }

  [JsonPropertyName("PhysicalPostCode")]
  public string? PhysicalPostCode { get; set; }

  [JsonPropertyName("PhysicalProvince")]
  public string? PhysicalProvince { get; set; }

  [JsonPropertyName("PhysicalCountry")]
  public string? PhysicalCountry { get; set; }

  [JsonPropertyName("IdentityDocument")]
  public KycddDocumentRef? IdentityDocument { get; set; }

  [JsonPropertyName("ProofOfAddress")]
  public KycddDocumentRef? ProofOfAddress { get; set; }

  [JsonPropertyName("ProofOfTax")]
  public KycddDocumentRef? ProofOfTax { get; set; }
}

/// <summary>
/// Third-party bank detail from KYCDD.
/// </summary>
public class KycddThirdPartyBankDetails
{
  [JsonPropertyName("BankName")]
  public string? BankName { get; set; }

  [JsonPropertyName("AccountHolderName")]
  public string? AccountHolderName { get; set; }

  [JsonPropertyName("AccountType")]
  public string? AccountType { get; set; }

  [JsonPropertyName("BranchNumber")]
  public string? BranchNumber { get; set; }

  [JsonPropertyName("AccountNumber")]
  public string? AccountNumber { get; set; }

  [JsonPropertyName("ThirdPartyIDNo")]
  public string? ThirdPartyIdNo { get; set; }

  [JsonPropertyName("BankingDocuments")]
  public KycddDocumentRef? BankingDocuments { get; set; }
}

/// <summary>
/// A KYCDD document reference.
/// </summary>
public class KycddDocumentRef
{
  [JsonPropertyName("ClientDocID")]
  public string? ClientDocId { get; set; }

  [JsonPropertyName("Name")]
  public string? Name { get; set; }

  [JsonPropertyName("Link")]
  public string? Link { get; set; }

  [JsonPropertyName("Type")]
  public string? Type { get; set; }

  [JsonPropertyName("Desc")]
  public string? Desc { get; set; }
}

/// <summary>
/// KYCDD webhook payload for legal entity registration.
/// </summary>
public class KycddLegalEntityPayload
{
  [JsonPropertyName("ClientID")]
  public string? ClientId { get; set; }

  [JsonPropertyName("EntityName")]
  public string? EntityName { get; set; }

  [JsonPropertyName("EntityType")]
  public string? EntityType { get; set; }

  [JsonPropertyName("RegistrationNumber")]
  public string? RegistrationNumber { get; set; }

  [JsonPropertyName("Status")]
  public string? Status { get; set; }

  [JsonPropertyName("Step")]
  public string? Step { get; set; }

  [JsonPropertyName("AuthorisedRepresentative")]
  public List<KycddAuthorisedRepresentative>? AuthorisedRepresentative { get; set; }
}

/// <summary>
/// Authorised representative from a legal entity payload.
/// </summary>
public class KycddAuthorisedRepresentative
{
  [JsonPropertyName("ClientID")]
  public string? ClientId { get; set; }

  [JsonPropertyName("FirstName")]
  public string? FirstName { get; set; }

  [JsonPropertyName("MiddleName")]
  public string? MiddleName { get; set; }

  [JsonPropertyName("Surname")]
  public string? Surname { get; set; }

  [JsonPropertyName("Email")]
  public string? Email { get; set; }

  [JsonPropertyName("CellNumber")]
  public string? CellNumber { get; set; }

  [JsonPropertyName("IdNumber")]
  public string? IdNumber { get; set; }

  [JsonPropertyName("PassportNumber")]
  public string? PassportNumber { get; set; }

  [JsonPropertyName("Title")]
  public string? Title { get; set; }

  [JsonPropertyName("Gender")]
  public string? Gender { get; set; }

  [JsonPropertyName("DateOfBirth")]
  public DateTime? DateOfBirth { get; set; }

  [JsonPropertyName("TaxNumber")]
  public string? TaxNumber { get; set; }

  [JsonPropertyName("PhysicalAddress1")]
  public string? PhysicalAddress1 { get; set; }

  [JsonPropertyName("PhysicalAddress2")]
  public string? PhysicalAddress2 { get; set; }

  [JsonPropertyName("PhysicalCity")]
  public string? PhysicalCity { get; set; }

  [JsonPropertyName("PhysicalPostCode")]
  public string? PhysicalPostCode { get; set; }

  [JsonPropertyName("PhysicalProvince")]
  public string? PhysicalProvince { get; set; }

  [JsonPropertyName("PhysicalCountry")]
  public string? PhysicalCountry { get; set; }

  [JsonPropertyName("IdentityDocument")]
  public KycddDocumentRef? IdentityDocument { get; set; }

  [JsonPropertyName("ProofOfAddress")]
  public KycddDocumentRef? ProofOfAddress { get; set; }

  [JsonPropertyName("ProofOfTax")]
  public KycddDocumentRef? ProofOfTax { get; set; }
}
