namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a financial instrument (e.g., ETF, Fund).
/// </summary>
[Index(nameof(InstrumentCode), IsUnique = true)]
public class Instrument : EtfSAModelBase<Instrument>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  [Key]
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument code.
  /// </summary>
  [Required]
  [MaxLength(20)]
  [Display(Name = "Instrument Code")]
  public required string InstrumentCode { get; set; }

  /// <summary>
  /// Gets or sets the instrument name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Instrument Name")]
  public required string InstrumentName { get; set; }

  /// <summary>
  /// Gets or sets the buy price.
  /// </summary>
  [Column(TypeName = "decimal(18,6)")]
  [Display(Name = "Buy Price")]
  public decimal BuyPrice { get; set; }

  /// <summary>
  /// Gets or sets the sell price.
  /// </summary>
  [Column(TypeName = "decimal(18,6)")]
  [Display(Name = "Sell Price")]
  public decimal SellPrice { get; set; }

  /// <summary>
  /// Gets or sets whether this is a money market instrument.
  /// </summary>
  [Display(Name = "Money Market")]
  public bool MoneyMarketInd { get; set; }

  /// <summary>
  /// Gets or sets whether this instrument is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; } = true;

  /// <summary>
  /// Gets or sets the asset class ID.
  /// </summary>
  public int? AssetClassId { get; set; }

  /// <summary>
  /// Gets or sets the instrument type ID.
  /// </summary>
  public int? InstrumentTypeId { get; set; }

  /// <summary>
  /// Gets or sets the instrument provider ID.
  /// </summary>
  public int? InstrumentProviderId { get; set; }

  /// <summary>
  /// Gets or sets the investable type ID (e.g. Instrument, ModelPortfolio).
  /// </summary>
  public int? InvestableTypeId { get; set; }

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
  /// Navigation property to asset class.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(AssetClassId))]
  public AssetClass? AssetClass { get; set; }

  /// <summary>
  /// Navigation property to investable type.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestableTypeId))]
  public InvestableType? InvestableType { get; set; }
}
