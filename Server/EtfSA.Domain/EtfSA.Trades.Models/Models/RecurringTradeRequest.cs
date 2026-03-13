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
/// Represents a recurring trade request (debit order) for a portfolio.
/// </summary>
[Index(nameof(PortfolioId))]
[Index(nameof(DebitOrderFrequencyId))]
public class RecurringTradeRequest : EtfSAModelBase<RecurringTradeRequest>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the recurring trade request ID.
  /// </summary>
  [Key]
  public int RecurringTradeRequestId { get; set; }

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
  /// Gets or sets the debit order frequency ID.
  /// </summary>
  [Required]
  [Display(Name = "Debit Order Frequency")]
  public int DebitOrderFrequencyId { get; set; }

  /// <summary>
  /// Gets or sets the debit order frequency.
  /// </summary>
  [ForeignKey(nameof(DebitOrderFrequencyId))]
  [JsonIgnore]
  public DebitOrderFrequency? DebitOrderFrequency { get; set; }

  /// <summary>
  /// Gets or sets the escalation percentage.
  /// </summary>
  [Display(Name = "Escalation Percentage")]
  [Column(TypeName = "decimal(18,4)")]
  public decimal EscalationPercentage { get; set; }

  /// <summary>
  /// Gets or sets the debit order day of month.
  /// </summary>
  [Required]
  [Display(Name = "Debit Order Day")]
  public int DebitOrderDay { get; set; }

  /// <summary>
  /// Gets or sets the start date.
  /// </summary>
  [Display(Name = "Start Date")]
  [Column(TypeName = "datetime2")]
  public DateTime? StartDate { get; set; }

  /// <summary>
  /// Gets or sets the end date.
  /// </summary>
  [Display(Name = "End Date")]
  [Column(TypeName = "datetime2")]
  public DateTime? EndDate { get; set; }

  /// <summary>
  /// Gets or sets when the request was submitted.
  /// </summary>
  [Display(Name = "Submitted Date Time")]
  [Column(TypeName = "datetime2")]
  public DateTime? SubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets when cancellation was submitted.
  /// </summary>
  [Display(Name = "Cancel Submitted Date Time")]
  [Column(TypeName = "datetime2")]
  public DateTime? CancelSubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets the recurring trade request details.
  /// </summary>
  [JsonIgnore]
  public ICollection<RecurringTradeRequestDetail> RecurringTradeRequestDetails { get; set; } = [];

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
  /// Gets whether this recurring request has been submitted.
  /// </summary>
  [NotMapped]
  public bool IsSubmitted => SubmittedDateTime.HasValue;

  /// <summary>
  /// Gets whether cancellation has been submitted.
  /// </summary>
  [NotMapped]
  public bool IsCancelSubmitted => CancelSubmittedDateTime.HasValue;

  /// <summary>
  /// Gets whether this recurring request is active (no end date set).
  /// </summary>
  [NotMapped]
  public bool IsActive => EndDate == null;
}
