namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a trade type (e.g., Buy, Sell, Switch).
/// </summary>
[Index(nameof(TradeTypeName), IsUnique = true)]
public class TradeType : EtfSAModelBase<TradeType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the trade type ID.
  /// </summary>
  [Key]
  public int TradeTypeId { get; set; }

  /// <summary>
  /// Gets or sets the trade type name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Trade Type")]
  public required string TradeTypeName { get; set; }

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
