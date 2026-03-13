namespace EtfSA.Investors.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Maintenance.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Represents an investor entity.
/// </summary>
[Index(nameof(IDNumber), IsUnique = true)]
[Index(nameof(PassportNo))]
[Index(nameof(EmailAddress))]
public class Investor : EtfSAModelBase<Investor>, ITemporalEntity, IAuditTrailEntity
{
  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Key]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor type ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor Type")]
  public int InvestorTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investor type.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorTypeId))]
  public InvestorType? InvestorType { get; set; }

  /// <summary>
  /// Gets or sets the investor status ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor Status")]
  public int InvestorStatusId { get; set; }

  /// <summary>
  /// Gets or sets the investor status.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorStatusId))]
  public InvestorStatus? InvestorStatus { get; set; }

  /// <summary>
  /// Gets or sets the first names.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "First Names")]
  public required string FirstNames { get; set; }

  /// <summary>
  /// Gets or sets the surname.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Surname")]
  public required string Surname { get; set; }

  /// <summary>
  /// Gets or sets the date of birth.
  /// </summary>
  [Display(Name = "Date of Birth")]
  [Column(TypeName = "datetime2")]
  public DateTime? DateOfBirth { get; set; }

  /// <summary>
  /// Gets or sets the gender.
  /// </summary>
  [MaxLength(1)]
  public string? Gender { get; set; }

  /// <summary>
  /// Gets or sets the ID number.
  /// </summary>
  [MaxLength(13)]
  [Display(Name = "ID Number")]
  public string? IDNumber { get; set; }

  /// <summary>
  /// Gets or sets the passport number.
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "Passport Number")]
  public string? PassportNo { get; set; }

  /// <summary>
  /// Gets or sets the foreign tax number.
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "Foreign Tax Number")]
  public string? ForeignTaxNo { get; set; }

  /// <summary>
  /// Gets or sets the telephone number.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Telephone")]
  public string? TelephoneNo { get; set; }

  /// <summary>
  /// Gets or sets the cellphone number.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Cellphone")]
  public string? CellphoneNo { get; set; }

  /// <summary>
  /// Gets or sets the fax number.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Fax")]
  public string? FaxNo { get; set; }

  /// <summary>
  /// Gets or sets the email address.
  /// </summary>
  [MaxLength(100)]
  [EmailAddress]
  [Display(Name = "Email Address")]
  public string? EmailAddress { get; set; }

  /// <summary>
  /// Gets or sets address line 1.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Address Line 1")]
  public string? AddressLine1 { get; set; }

  /// <summary>
  /// Gets or sets address line 2.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Address Line 2")]
  public string? AddressLine2 { get; set; }

  /// <summary>
  /// Gets or sets the city.
  /// </summary>
  [MaxLength(50)]
  public string? City { get; set; }

  /// <summary>
  /// Gets or sets the postal code.
  /// </summary>
  [MaxLength(10)]
  [Display(Name = "Postal Code")]
  public string? PostalCode { get; set; }

  /// <summary>
  /// Gets or sets the province ID.
  /// </summary>
  [Display(Name = "Province")]
  public int? ProvinceId { get; set; }

  /// <summary>
  /// Gets or sets the province.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(ProvinceId))]
  public Province? Province { get; set; }

  /// <summary>
  /// Gets or sets the country ID.
  /// </summary>
  [Display(Name = "Country")]
  public int? CountryId { get; set; }

  /// <summary>
  /// Gets or sets the country.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(CountryId))]
  public Country? Country { get; set; }

  /// <summary>
  /// Gets or sets the investor source ID.
  /// </summary>
  [Display(Name = "Investor Source")]
  public int? InvestorSourceId { get; set; }

  /// <summary>
  /// Gets or sets the investor source.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorSourceId))]
  public InvestorSource? InvestorSource { get; set; }

  /// <summary>
  /// Gets or sets whether this is an RIA investor.
  /// </summary>
  [Display(Name = "RIA Investor")]
  public bool RiaInvestor { get; set; }

  /// <summary>
  /// Gets or sets the source of funds.
  /// </summary>
  [MaxLength(500)]
  [Display(Name = "Source of Funds")]
  public string? SourceOfFunds { get; set; }

  /// <summary>
  /// Gets or sets the source of wealth.
  /// </summary>
  [MaxLength(500)]
  [Display(Name = "Source of Wealth")]
  public string? SourceOfWealth { get; set; }

  /// <summary>
  /// Gets or sets the OTP code.
  /// </summary>
  [MaxLength(10)]
  public string? OTP { get; set; }

  /// <summary>
  /// Gets or sets the OTP expiry date.
  /// </summary>
  [Column(TypeName = "datetime2")]
  public DateTime? OTPExpiryDate { get; set; }

  /// <summary>
  /// Gets or sets the OTP communication preference type ID.
  /// </summary>
  public int? OTPCommunicationPreferenceTypeID { get; set; }

  /// <summary>
  /// Gets or sets the OTP lockout time.
  /// </summary>
  [Column(TypeName = "datetime2")]
  public DateTime? OTPLockoutTime { get; set; }

  /// <summary>
  /// Gets or sets the failed OTP attempt count.
  /// </summary>
  public int FailedCount { get; set; }

  /// <summary>
  /// Gets or sets whether FICA verification is complete.
  /// </summary>
  public bool FicaVerified { get; set; }

  /// <summary>
  /// Gets or sets the FICA status ID for identity verification.
  /// </summary>
  [Display(Name = "FICA Status - Identity")]
  public int? FicaStatusIdIdentity { get; set; }

  /// <summary>
  /// Gets or sets the FICA status ID for address verification.
  /// </summary>
  [Display(Name = "FICA Status - Address")]
  public int? FicaStatusIdAddress { get; set; }

  /// <summary>
  /// Gets or sets the FICA status ID for tax number verification.
  /// </summary>
  [Display(Name = "FICA Status - Tax Number")]
  public int? FicaStatusIdTaxNumber { get; set; }

  /// <summary>
  /// Gets or sets whether the investor is ready to invest.
  /// </summary>
  public bool ReadyToInvest { get; set; }

  /// <summary>
  /// Gets or sets the associated user ID.
  /// </summary>
  public int? UserID { get; set; }

  /// <summary>
  /// Gets or sets whether the investor is inactive.
  /// </summary>
  public bool Inactive { get; set; }

  /// <summary>
  /// Gets or sets the external registration ID (KYCDD ClientID GUID).
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "External Registration ID")]
  public string? ExternalRegistrationId { get; set; }

  /// <summary>
  /// Gets or sets the portfolios.
  /// </summary>
  [JsonIgnore]
  public ICollection<Portfolio> Portfolios { get; set; } = [];

  /// <summary>
  /// Gets or sets the bank details.
  /// </summary>
  [JsonIgnore]
  public ICollection<InvestorBankDetail> BankDetails { get; set; } = [];

  /// <summary>
  /// Gets or sets the documents.
  /// </summary>
  [JsonIgnore]
  public ICollection<InvestorDocument> Documents { get; set; } = [];

  /// <summary>
  /// Gets or sets the user who last modified this record.
  /// </summary>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was last modified.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }

  /// <summary>
  /// Gets or sets the user who created this record.
  /// </summary>
  [JsonIgnore]
  public int CreatedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was created.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime CreatedOn { get; set; }

  /// <summary>
  /// Gets the full name of the investor.
  /// </summary>
  [NotMapped]
  public string FullName => $"{FirstNames} {Surname}".Trim();
}
