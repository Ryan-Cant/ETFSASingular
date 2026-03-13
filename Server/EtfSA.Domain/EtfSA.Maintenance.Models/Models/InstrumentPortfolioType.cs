namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents the many-to-many relationship between instruments and portfolio types.
/// </summary>
[Index(nameof(InstrumentId), nameof(PortfolioTypeId), IsUnique = true)]
public class InstrumentPortfolioType : EtfSAModelBase<InstrumentPortfolioType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the instrument portfolio type ID.
  /// </summary>
  [Key]
  public int InstrumentPortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  [Required]
  [Display(Name = "Instrument")]
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InstrumentId))]
  public Instrument? Instrument { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type ID.
  /// </summary>
  [Required]
  [Display(Name = "Portfolio Type")]
  public int PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type.
  /// </summary>
  [ForeignKey(nameof(PortfolioTypeId))]
  [JsonIgnore]
  public PortfolioType? PortfolioType { get; set; }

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
