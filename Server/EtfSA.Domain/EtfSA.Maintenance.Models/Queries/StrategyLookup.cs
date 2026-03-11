namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Strategy entity.
/// </summary>
public class StrategyLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="StrategyLookup"/> class.
  /// </summary>
  public StrategyLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="StrategyLookup"/> class.
  /// </summary>
  /// <param name="strategy">The strategy entity.</param>
  public StrategyLookup(Strategy strategy)
  {
    StrategyId = strategy.StrategyId;
    StrategyName = strategy.StrategyName;
  }

  /// <summary>
  /// Gets or sets the strategy ID.
  /// </summary>
  public int StrategyId { get; set; }

  /// <summary>
  /// Gets or sets the strategy name.
  /// </summary>
  [Display(Name = "Strategy")]
  public string StrategyName { get; set; } = string.Empty;
}
