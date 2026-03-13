namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Represents a snapshot of investor data captured at the time of a change.
/// </summary>
public class InvestorHistory : EtfSAModelBase<InvestorHistory>
{
  /// <summary>
  /// Gets or sets the investor history ID.
  /// </summary>
  [Key]
  public int InvestorHistoryId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Display(Name = "Investor")]
  public int? InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor's first name.
  /// </summary>
  [MaxLength(200)]
  [Display(Name = "First Name")]
  public string? FirstName { get; set; }

  /// <summary>
  /// Gets or sets the investor's surname.
  /// </summary>
  [MaxLength(200)]
  [Display(Name = "Surname")]
  public string? Surname { get; set; }

  /// <summary>
  /// Gets or sets the investor's ID number.
  /// </summary>
  [MaxLength(13)]
  [Display(Name = "ID Number")]
  public string? IDNo { get; set; }

  /// <summary>
  /// Gets or sets the investor's title.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Title")]
  public string? Title { get; set; }

  /// <summary>
  /// Gets or sets the ID type ID.
  /// </summary>
  [Display(Name = "ID Type")]
  public int? IDTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investor's username.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Username")]
  public string? UserName { get; set; }

  /// <summary>
  /// Gets or sets the tax number.
  /// </summary>
  [MaxLength(10)]
  [Display(Name = "Tax Number")]
  public string? TaxNumber { get; set; }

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
  /// Gets or sets address line 3.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Address Line 3")]
  public string? AddressLine3 { get; set; }

  /// <summary>
  /// Gets or sets the city.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "City")]
  public string? City { get; set; }

  /// <summary>
  /// Gets or sets the suburb.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Suburb")]
  public string? Suburb { get; set; }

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
  /// Gets or sets the country ID.
  /// </summary>
  [Display(Name = "Country")]
  public int? CountryId { get; set; }

  /// <summary>
  /// Gets or sets the country name.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Country")]
  public string? Country { get; set; }

  /// <summary>
  /// Gets or sets the email address.
  /// </summary>
  [MaxLength(255)]
  [Display(Name = "Email Address")]
  public string? EmailAddress { get; set; }

  /// <summary>
  /// Gets or sets the cell number.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Cell Number")]
  public string? CellNo { get; set; }

  /// <summary>
  /// Gets or sets whether the investor requires investment advice.
  /// </summary>
  [Display(Name = "Requires Investment Advice")]
  public bool? RequiresInvestmentAdvice { get; set; }

  /// <summary>
  /// Gets or sets the passport country of issue ID.
  /// </summary>
  [Display(Name = "Passport Country of Issue")]
  public int? PassportCountryOfIssueId { get; set; }

  /// <summary>
  /// Gets or sets the country of issue name.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Country of Issue")]
  public string? CountryOfIssue { get; set; }

  /// <summary>
  /// Gets or sets the user ID of the person who made the change.
  /// </summary>
  [Required]
  [Display(Name = "Changed By User")]
  public int UserIDChanged { get; set; }

  /// <summary>
  /// Gets or sets the user ID of the person who authorised the change.
  /// </summary>
  [Display(Name = "Authorised By User")]
  public int? UserIDAuthorised { get; set; }

  /// <summary>
  /// Gets or sets when the change was created.
  /// </summary>
  [Required]
  [Column(TypeName = "datetime2")]
  [Display(Name = "Create Date Time")]
  public DateTime CreateDateTime { get; set; }

  /// <summary>
  /// Gets or sets when the change was authorised.
  /// </summary>
  [Column(TypeName = "datetime2")]
  [Display(Name = "Authorization Date Time")]
  public DateTime? AuthDateTime { get; set; }

  /// <summary>
  /// Gets or sets the change status.
  /// </summary>
  [Required]
  [Display(Name = "Change Status")]
  public int ChangeStatus { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets the user who made the change.
  /// </summary>
  [ForeignKey(nameof(UserIDChanged))]
  public User? ChangedByUser { get; set; }

  /// <summary>
  /// Gets or sets the user who authorised the change.
  /// </summary>
  [ForeignKey(nameof(UserIDAuthorised))]
  public User? AuthorisedByUser { get; set; }

  /// <summary>
  /// Gets or sets the province.
  /// </summary>
  [ForeignKey(nameof(ProvinceId))]
  public Province? Province { get; set; }
}
