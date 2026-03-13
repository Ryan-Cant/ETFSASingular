namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a historical market price for an instrument.
/// </summary>
[Index(nameof(InstrumentId), nameof(PriceDate), IsUnique = true)]
public class MarketPrice : EtfSAModelBase<MarketPrice>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the market price ID.
  /// </summary>
  [Key]
  public int MarketPriceId { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  [Required]
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the price date.
  /// </summary>
  [Required]
  [Column(TypeName = "datetime2")]
  [Display(Name = "Price Date")]
  public DateTime PriceDate { get; set; }

  /// <summary>
  /// Gets or sets the price value.
  /// </summary>
  [Required]
  [Column(TypeName = "decimal(18,6)")]
  [Display(Name = "Price")]
  public decimal Price { get; set; }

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
  /// Navigation property to instrument.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InstrumentId))]
  public Instrument? Instrument { get; set; }
}
