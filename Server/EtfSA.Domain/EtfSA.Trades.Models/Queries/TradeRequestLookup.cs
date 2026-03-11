namespace EtfSA.Trades.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Lookup DTO for TradeRequest entity.
/// </summary>
public class TradeRequestLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="TradeRequestLookup"/> class.
  /// </summary>
  public TradeRequestLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="TradeRequestLookup"/> class from a TradeRequest entity.
  /// </summary>
  /// <param name="tradeRequest">The trade request entity.</param>
  public TradeRequestLookup(TradeRequest tradeRequest)
  {
    TradeRequestId = tradeRequest.TradeRequestId;
    TradeBatchId = tradeRequest.TradeBatchId;
    InstrumentName = tradeRequest.Instrument?.InstrumentName ?? string.Empty;
    RequestDateTime = tradeRequest.RequestDateTime;
    NoOfUnits = tradeRequest.NoOfUnits;
    Amount = tradeRequest.Amount;
    Percentage = tradeRequest.Percentage;
    SubmittedDateTime = tradeRequest.SubmittedDateTime;
    CancelledDateTime = tradeRequest.CancelledDateTime;
    IsSubmitted = tradeRequest.IsSubmitted;
    IsCancelled = tradeRequest.IsCancelled;
    SelfLink = tradeRequest.SelfLink;
  }

  /// <summary>
  /// Gets or sets the trade request ID.
  /// </summary>
  public int TradeRequestId { get; set; }

  /// <summary>
  /// Gets or sets the trade batch ID.
  /// </summary>
  public int TradeBatchId { get; set; }

  /// <summary>
  /// Gets or sets the instrument name.
  /// </summary>
  [Display(Name = "Instrument")]
  public string InstrumentName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets when the request was made.
  /// </summary>
  [Display(Name = "Request Date Time")]
  public DateTime RequestDateTime { get; set; }

  /// <summary>
  /// Gets or sets the number of units.
  /// </summary>
  [Display(Name = "No Of Units")]
  public decimal NoOfUnits { get; set; }

  /// <summary>
  /// Gets or sets the investment amount.
  /// </summary>
  [Display(Name = "Amount")]
  public decimal Amount { get; set; }

  /// <summary>
  /// Gets or sets the percentage allocation.
  /// </summary>
  [Display(Name = "Percentage")]
  public decimal Percentage { get; set; }

  /// <summary>
  /// Gets or sets when the request was submitted.
  /// </summary>
  [Display(Name = "Submitted")]
  public DateTime? SubmittedDateTime { get; set; }

  /// <summary>
  /// Gets or sets when the request was cancelled.
  /// </summary>
  [Display(Name = "Cancelled")]
  public DateTime? CancelledDateTime { get; set; }

  /// <summary>
  /// Gets or sets whether this request has been submitted.
  /// </summary>
  public bool IsSubmitted { get; set; }

  /// <summary>
  /// Gets or sets whether this request has been cancelled.
  /// </summary>
  public bool IsCancelled { get; set; }

  /// <summary>
  /// Gets or sets the link to the trade in the external system.
  /// </summary>
  [Display(Name = "Self Link")]
  public string? SelfLink { get; set; }
}
