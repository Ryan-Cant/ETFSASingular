namespace EtfSA.Maintenance.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a portfolio type (e.g., Tax Free Savings, Unit Trust).
/// </summary>
[Index(nameof(PortfolioTypeName), IsUnique = true)]
public class PortfolioType : EtfSAModelBase<PortfolioType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the portfolio type ID.
  /// </summary>
  [Key]
  public int PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Portfolio Type")]
  public required string PortfolioTypeName { get; set; }

  /// <summary>
  /// Gets or sets whether this is a tax-free portfolio type.
  /// </summary>
  [Display(Name = "Tax Free")]
  public bool TaxFree { get; set; }

  /// <summary>
  /// Gets or sets the instruments available for this portfolio type.
  /// </summary>
  [JsonIgnore]
  public ICollection<InstrumentPortfolioType> InstrumentPortfolioTypes { get; set; } = [];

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
