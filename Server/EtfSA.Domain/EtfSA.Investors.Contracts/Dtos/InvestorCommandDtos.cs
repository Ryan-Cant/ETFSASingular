namespace EtfSA.Investors.Contracts.Dtos;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>
/// Command to update investor address details.
/// </summary>
public class UpdateAddressCommand
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("AddressDetail")]
  public InvestorAddressDetailDto? AddressDetail { get; set; }

  [JsonPropertyName("DocumentID")]
  public int? DocumentId { get; set; }
}

/// <summary>
/// Investor address detail fields.
/// </summary>
public class InvestorAddressDetailDto
{
  [JsonPropertyName("CountryID")]
  public int? CountryId { get; set; }

  [JsonPropertyName("ProvinceID")]
  public int? ProvinceId { get; set; }

  [JsonPropertyName("AddressLine1")]
  public string? AddressLine1 { get; set; }

  [JsonPropertyName("AddressLine2")]
  public string? AddressLine2 { get; set; }

  [JsonPropertyName("AddressLine3")]
  public string? AddressLine3 { get; set; }

  [JsonPropertyName("City")]
  public string? City { get; set; }

  [JsonPropertyName("Suburb")]
  public string? Suburb { get; set; }

  [JsonPropertyName("PostalCode")]
  public string? PostalCode { get; set; }
}

/// <summary>
/// Command to update investor identity.
/// </summary>
public class UpdateIdentityCommand
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("IDType")]
  public int? IdType { get; set; }

  [JsonPropertyName("Gender")]
  public int? Gender { get; set; }

  [JsonPropertyName("BirthDate")]
  public DateTime? BirthDate { get; set; }

  [JsonPropertyName("IDNo")]
  [MaxLength(50)]
  public string? IdNo { get; set; }

  [JsonPropertyName("CountryID")]
  public int? CountryId { get; set; }

  [JsonPropertyName("DocumentID")]
  public int? DocumentId { get; set; }

  [JsonPropertyName("AdditionalDocumentID")]
  public int? AdditionalDocumentId { get; set; }
}

/// <summary>
/// Command to update investor tax details.
/// </summary>
public class InvestorTaxDetailCommand
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("TaxNumber")]
  [MaxLength(50)]
  public string? TaxNumber { get; set; }

  [JsonPropertyName("DocumentID")]
  public int? DocumentId { get; set; }

  [JsonPropertyName("InvestorForeignTaxes")]
  public List<InvestorForeignTaxDto>? InvestorForeignTaxes { get; set; }
}

/// <summary>
/// Foreign tax details DTO.
/// </summary>
public class InvestorForeignTaxDto
{
  [JsonPropertyName("InvestorForeignTaxID")]
  public int InvestorForeignTaxId { get; set; }

  [JsonPropertyName("TaxNumber")]
  [MaxLength(50)]
  public string? TaxNumber { get; set; }

  [JsonPropertyName("CountryID")]
  public int? CountryId { get; set; }
}

/// <summary>
/// Response for investor OTP details.
/// </summary>
public class InvestorOtpDetailsResponse
{
  [JsonPropertyName("EmailAddress")]
  public string? EmailAddress { get; set; }

  [JsonPropertyName("CellNo")]
  public string? CellNo { get; set; }

  [JsonPropertyName("OTPMethod")]
  public int? OtpMethod { get; set; }
}

/// <summary>
/// Response for ID number validation.
/// </summary>
public class IdCheckResultResponse
{
  [JsonPropertyName("Result")]
  public int Result { get; set; }

  [JsonPropertyName("Message")]
  public string? Message { get; set; }
}
