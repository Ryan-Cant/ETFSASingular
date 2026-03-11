namespace EtfSA.Trades.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Lookup DTO for RecurringTradeRequestDetail entity.
/// </summary>
public class RecurringTradeRequestDetailLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="RecurringTradeRequestDetailLookup"/> class.
  /// </summary>
  public RecurringTradeRequestDetailLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="RecurringTradeRequestDetailLookup"/> class from a RecurringTradeRequestDetail entity.
  /// </summary>
  /// <param name="detail">The recurring trade request detail entity.</param>
  public RecurringTradeRequestDetailLookup(RecurringTradeRequestDetail detail)
  {
    RecurringTradeRequestDetailId = detail.RecurringTradeRequestDetailId;
    RecurringTradeRequestId = detail.RecurringTradeRequestId;
    InstrumentId = detail.InstrumentId;
    InstrumentName = detail.Instrument?.InstrumentName ?? string.Empty;
    Amount = detail.Amount;
  }

  /// <summary>
  /// Gets or sets the recurring trade request detail ID.
  /// </summary>
  public int RecurringTradeRequestDetailId { get; set; }

  /// <summary>
  /// Gets or sets the recurring trade request ID.
  /// </summary>
  public int RecurringTradeRequestId { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument name.
  /// </summary>
  [Display(Name = "Instrument")]
  public string InstrumentName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the monthly investment amount.
  /// </summary>
  [Display(Name = "Amount")]
  public decimal Amount { get; set; }
}
