namespace EtfSA.Trades.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Represents a single trade request within a batch.
/// </summary>
[Index(nameof(TradeBatchId))]
[Index(nameof(InstrumentId))]
[Index(nameof(RequestDateTime))]
public class TradeRequest : EtfSAModelBase<TradeRequest>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the trade request ID.
  /// </summary>
  [Key]
  public int TradeRequestId { get; set; }

  /// <summary>
  /// Gets or sets the trade batch ID.
  /// </summary>
  [Required]
  [Display(Name = "Trade Batch")]
  public int TradeBatchId { get; set; }

  /// <summary>
  /// Gets or sets the trade batch.
  /// </summary>
  [ForeignKey(nameof(TradeBatchId))]
  [JsonIgnore]
  public TradeBatch? TradeBatch { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  [Required]
  [Display(Name = "Instrument")]
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument.
  /// </summary>
  [ForeignKey(nameof(InstrumentId))]
  [JsonIgnore]
  public Instrument? Instrument { get; set; }

  /// <summary>
  /// Gets or sets when the request was made.
  /// </summary>
  [Required]
  [Display(Name = "Request Date Time")]
  [Column(TypeName = "datetime2")]
  public DateTime RequestDateTime { get; set; }

  /// <summary>
  /// Gets or sets the number of units.
  /// </summary>
  [Required]
  [Display(Name = "No Of Units")]
  [Column(TypeName = "decimal(18,6)")]
  public decimal NoOfUnits { get; set; }

  /// <summary>
  /// Gets or sets the amount.
  /// </summary>
  [Required]
  [Display(Name = "Amount")]
  [Column(TypeName = "decimal(18,2)")]
  public decimal Amount { get; set; }

  /// <summary>
  /// Gets or sets the percentage.
  /// </summary>
  [Display(Name = "Percentage")]
  [Column(TypeName = "decimal(18,4)")]
  public decimal Percentage { get; set; }

  /// <summary>
  /// Gets or sets when the request was submitted.
  /// </summary>
  [Display(Name = "Submitted Date Time")]
  [Column(TypeName = "datetime2")]
  public DateTime? SubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets when the request was cancelled.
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
  /// Gets or sets the link to the trade in the external system.
  /// </summary>
  [MaxLength(500)]
  [Display(Name = "Self Link")]
  public string? SelfLink { get; set; }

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
  /// Gets or sets additional source of funds information.
  /// </summary>
  [MaxLength(500)]
  [Display(Name = "Source of Funds Additional Info")]
  public string? SourceOfFundsAdditionalInfo { get; set; }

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
  /// Gets whether this request has been submitted.
  /// </summary>
  [NotMapped]
  public bool IsSubmitted => SubmittedDateTime.HasValue;

  /// <summary>
  /// Gets whether this request has been cancelled.
  /// </summary>
  [NotMapped]
  public bool IsCancelled => CancelledDateTime.HasValue;
}
