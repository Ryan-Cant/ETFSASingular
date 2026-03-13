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
/// Represents a batch of trade requests for a portfolio.
/// </summary>
[Index(nameof(PortfolioId), nameof(TradeTypeId))]
[Index(nameof(CreatedDate))]
public class TradeBatch : EtfSAModelBase<TradeBatch>, ITemporalEntity, IAuditTrailEntity
{
  /// <summary>
  /// Gets or sets the trade batch ID.
  /// </summary>
  [Key]
  public int TradeBatchId { get; set; }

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
  /// Gets or sets the trade type ID.
  /// </summary>
  [Required]
  [Display(Name = "Trade Type")]
  public int TradeTypeId { get; set; }

  /// <summary>
  /// Gets or sets the trade type.
  /// </summary>
  [ForeignKey(nameof(TradeTypeId))]
  [JsonIgnore]
  public TradeType? TradeType { get; set; }

  /// <summary>
  /// Gets or sets the payment method ID.
  /// </summary>
  [Display(Name = "Payment Method")]
  public int? PaymentMethodId { get; set; }

  /// <summary>
  /// Gets or sets the payment method.
  /// </summary>
  [ForeignKey(nameof(PaymentMethodId))]
  [JsonIgnore]
  public PaymentMethod? PaymentMethod { get; set; }

  /// <summary>
  /// Gets or sets when the batch was submitted.
  /// </summary>
  [Display(Name = "Submitted Date Time")]
  [Column(TypeName = "datetime2")]
  public DateTime? SubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets when the batch was created.
  /// </summary>
  [Display(Name = "Created Date")]
  [Column(TypeName = "datetime2")]
  public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

  /// <summary>
  /// Gets or sets when the batch was cancelled.
  /// </summary>
  [Display(Name = "Cancelled Date Time")]
  [Column(TypeName = "datetime2")]
  public DateTime? CancelledDateTime { get; set; }

  /// <summary>
  /// Gets or sets the reason for cancellation.
  /// </summary>
  [MaxLength(200)]
  [Display(Name = "Cancelled Reason")]
  public string? CancelledReason { get; set; }

  /// <summary>
  /// Gets or sets the failed submission count.
  /// </summary>
  [Display(Name = "Failed Submission Count")]
  public int FailedSubmissionCount { get; set; }

  /// <summary>
  /// Gets or sets the trade requests in this batch.
  /// </summary>
  [JsonIgnore]
  public ICollection<TradeRequest> TradeRequests { get; set; } = [];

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
  /// Gets whether this batch has been submitted.
  /// </summary>
  [NotMapped]
  public bool IsSubmitted => SubmittedDateTime.HasValue;

  /// <summary>
  /// Gets whether this batch has been cancelled.
  /// </summary>
  [NotMapped]
  public bool IsCancelled => CancelledDateTime.HasValue;
}
