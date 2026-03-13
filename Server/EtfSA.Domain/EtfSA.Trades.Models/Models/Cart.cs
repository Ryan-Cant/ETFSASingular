namespace EtfSA.Trades.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Represents a pending investment cart (trade staging) for a portfolio.
/// </summary>
[Index(nameof(PortfolioId))]
public class Cart : EtfSAModelBase<Cart>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the cart ID.
  /// </summary>
  [Key]
  public int CartId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio ID.
  /// </summary>
  [Required]
  [Display(Name = "Portfolio")]
  public int PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio.
  /// </summary>
  [ForeignKey(nameof(PortfolioId))]
  [JsonIgnore]
  public Portfolio? Portfolio { get; set; }

  /// <summary>
  /// Gets or sets the source of funds ID.
  /// </summary>
  [Display(Name = "Source of Funds")]
  public int? SourceOfFundsId { get; set; }

  /// <summary>
  /// Gets or sets the source of funds.
  /// </summary>
  [ForeignKey(nameof(SourceOfFundsId))]
  [JsonIgnore]
  public SourceOfFunds? SourceOfFunds { get; set; }

  /// <summary>
  /// Gets or sets additional source of funds description.
  /// </summary>
  [MaxLength(80)]
  [Display(Name = "Source of Funds Description")]
  public string? SourceOfFundsDescription { get; set; }

  /// <summary>
  /// Gets or sets the investment type (lump sum, recurring, etc.).
  /// </summary>
  [Required]
  [Display(Name = "Investment Type")]
  public int InvestmentType { get; set; }

  /// <summary>
  /// Gets or sets the payment method ID.
  /// </summary>
  [Required]
  [Display(Name = "Payment Method")]
  public int PaymentMethodId { get; set; }

  /// <summary>
  /// Gets or sets the debit order day of month.
  /// </summary>
  [Display(Name = "Debit Order Day")]
  public int? DebitOrderDay { get; set; }

  /// <summary>
  /// Gets or sets the cart line items.
  /// </summary>
  [JsonIgnore]
  public ICollection<CartDetail> CartDetails { get; set; } = [];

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
