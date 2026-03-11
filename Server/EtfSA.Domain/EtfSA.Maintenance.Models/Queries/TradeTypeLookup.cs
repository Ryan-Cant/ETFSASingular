namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for TradeType entity.
/// </summary>
public class TradeTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="TradeTypeLookup"/> class.
  /// </summary>
  public TradeTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="TradeTypeLookup"/> class.
  /// </summary>
  /// <param name="entity">The trade type entity.</param>
  public TradeTypeLookup(TradeType entity)
  {
    TradeTypeId = entity.TradeTypeId;
    TradeTypeName = entity.TradeTypeName;
  }

  /// <summary>
  /// Gets or sets the trade type ID.
  /// </summary>
  public int TradeTypeId { get; set; }

  /// <summary>
  /// Gets or sets the trade type name.
  /// </summary>
  [Display(Name = "Trade Type")]
  public string TradeTypeName { get; set; } = string.Empty;
}
