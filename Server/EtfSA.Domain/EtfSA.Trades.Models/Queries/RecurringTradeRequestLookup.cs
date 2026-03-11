namespace EtfSA.Trades.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Lookup DTO for RecurringTradeRequest entity.
/// </summary>
public class RecurringTradeRequestLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="RecurringTradeRequestLookup"/> class.
  /// </summary>
  public RecurringTradeRequestLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="RecurringTradeRequestLookup"/> class from a RecurringTradeRequest entity.
  /// </summary>
  /// <param name="recurringTradeRequest">The recurring trade request entity.</param>
  public RecurringTradeRequestLookup(RecurringTradeRequest recurringTradeRequest)
  {
    RecurringTradeRequestId = recurringTradeRequest.RecurringTradeRequestId;
    PortfolioId = recurringTradeRequest.PortfolioId;
    DebitOrderFrequencyName = recurringTradeRequest.DebitOrderFrequency?.DebitOrderFrequencyName ?? string.Empty;
    EscalationPercentage = recurringTradeRequest.EscalationPercentage;
    DebitOrderDay = recurringTradeRequest.DebitOrderDay;
    StartDate = recurringTradeRequest.StartDate;
    EndDate = recurringTradeRequest.EndDate;
    SubmittedDateTime = recurringTradeRequest.SubmittedDateTime;
    CancelSubmittedDateTime = recurringTradeRequest.CancelSubmittedDateTime;
    DetailCount = recurringTradeRequest.RecurringTradeRequestDetails.Count;
  }

  /// <summary>
  /// Gets or sets the recurring trade request ID.
  /// </summary>
  public int RecurringTradeRequestId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio ID.
  /// </summary>
  public int PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets the debit order frequency name.
  /// </summary>
  [Display(Name = "Frequency")]
  public string DebitOrderFrequencyName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the escalation percentage.
  /// </summary>
  [Display(Name = "Escalation %")]
  public decimal EscalationPercentage { get; set; }

  /// <summary>
  /// Gets or sets the debit order day of month.
  /// </summary>
  [Display(Name = "Debit Day")]
  public int DebitOrderDay { get; set; }

  /// <summary>
  /// Gets or sets the start date.
  /// </summary>
  [Display(Name = "Start Date")]
  public DateTime? StartDate { get; set; }

  /// <summary>
  /// Gets or sets the end date.
  /// </summary>
  [Display(Name = "End Date")]
  public DateTime? EndDate { get; set; }

  /// <summary>
  /// Gets or sets when the request was submitted.
  /// </summary>
  [Display(Name = "Submitted")]
  public DateTime? SubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets when cancellation was submitted.
  /// </summary>
  [Display(Name = "Cancel Submitted")]
  public DateTime? CancelSubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets the number of instrument allocations.
  /// </summary>
  [Display(Name = "Instruments")]
  public int DetailCount { get; set; }

  /// <summary>
  /// Gets whether this recurring request has been submitted.
  /// </summary>
  public bool IsSubmitted => SubmittedDateTime.HasValue;

  /// <summary>
  /// Gets whether this recurring request is active (no end date set).
  /// </summary>
  public bool IsActive => EndDate == null;
}
