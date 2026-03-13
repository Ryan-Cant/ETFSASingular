namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Represents an investor's foreign tax detail.
/// </summary>
public class InvestorForeignTax : EtfSAModelBase<InvestorForeignTax>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor foreign tax ID.
  /// </summary>
  [Key]
  public int InvestorForeignTaxId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the tax number.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Tax Number")]
  public string? TaxNumber { get; set; }

  /// <summary>
  /// Gets or sets the country ID.
  /// </summary>
  [Required]
  [Display(Name = "Country")]
  public int CountryId { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets the country.
  /// </summary>
  [ForeignKey(nameof(CountryId))]
  public Country? Country { get; set; }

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
}
