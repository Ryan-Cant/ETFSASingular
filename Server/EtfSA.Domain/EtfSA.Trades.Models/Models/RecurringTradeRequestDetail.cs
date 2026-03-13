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
/// Represents a single instrument allocation within a recurring trade request.
/// </summary>
[Index(nameof(RecurringTradeRequestId))]
public class RecurringTradeRequestDetail : EtfSAModelBase<RecurringTradeRequestDetail>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the recurring trade request detail ID.
  /// </summary>
  [Key]
  public int RecurringTradeRequestDetailId { get; set; }

  /// <summary>
  /// Gets or sets the recurring trade request ID.
  /// </summary>
  [Required]
  [Display(Name = "Recurring Trade Request")]
  public int RecurringTradeRequestId { get; set; }

  /// <summary>
  /// Gets or sets the recurring trade request.
  /// </summary>
  [ForeignKey(nameof(RecurringTradeRequestId))]
  [JsonIgnore]
  public RecurringTradeRequest? RecurringTradeRequest { get; set; }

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
  /// Gets or sets the monthly investment amount.
  /// </summary>
  [Required]
  [Display(Name = "Amount")]
  [Column(TypeName = "decimal(18,2)")]
  public decimal Amount { get; set; }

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
