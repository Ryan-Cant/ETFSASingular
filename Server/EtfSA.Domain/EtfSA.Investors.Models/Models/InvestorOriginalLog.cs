namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Represents the original investor data captured at the time of onboarding.
/// </summary>
public class InvestorOriginalLog : EtfSAModelBase<InvestorOriginalLog>
{
  /// <summary>
  /// Gets or sets the original log ID.
  /// </summary>
  [Key]
  public int OriginalLogId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor's first name.
  /// </summary>
  [Required]
  [MaxLength(200)]
  [Display(Name = "First Name")]
  public required string FirstName { get; set; }

  /// <summary>
  /// Gets or sets the investor's surname.
  /// </summary>
  [Required]
  [MaxLength(200)]
  [Display(Name = "Surname")]
  public required string Surname { get; set; }

  /// <summary>
  /// Gets or sets the investor's ID number.
  /// </summary>
  [Required]
  [MaxLength(13)]
  [Display(Name = "ID Number")]
  public required string IDNo { get; set; }

  /// <summary>
  /// Gets or sets the investor's title.
  /// </summary>
  [Required]
  [MaxLength(20)]
  [Display(Name = "Title")]
  public required string Title { get; set; }

  /// <summary>
  /// Gets or sets the tax number.
  /// </summary>
  [Required]
  [MaxLength(10)]
  [Display(Name = "Tax Number")]
  public required string TaxNumber { get; set; }

  /// <summary>
  /// Gets or sets the province ID.
  /// </summary>
  [Required]
  [Display(Name = "Province")]
  public int ProvinceId { get; set; }

  /// <summary>
  /// Gets or sets address line 1.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Address Line 1")]
  public required string AddressLine1 { get; set; }

  /// <summary>
  /// Gets or sets address line 2.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Address Line 2")]
  public required string AddressLine2 { get; set; }

  /// <summary>
  /// Gets or sets the city.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "City")]
  public required string City { get; set; }

  /// <summary>
  /// Gets or sets the suburb.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Suburb")]
  public required string Suburb { get; set; }

  /// <summary>
  /// Gets or sets the postal code.
  /// </summary>
  [Required]
  [MaxLength(10)]
  [Display(Name = "Postal Code")]
  public required string PostalCode { get; set; }

  /// <summary>
  /// Gets or sets when the original log was created.
  /// </summary>
  [Required]
  [Column(TypeName = "datetime2")]
  [Display(Name = "Create Date Time")]
  public DateTime CreateDateTime { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets the province.
  /// </summary>
  [ForeignKey(nameof(ProvinceId))]
  public Province? Province { get; set; }
}
