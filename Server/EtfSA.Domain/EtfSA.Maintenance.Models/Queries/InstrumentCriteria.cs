namespace EtfSA.Maintenance.Models.Queries;

using System;
using System.Linq.Expressions;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Criteria for filtering Instrument entities.
/// </summary>
public class InstrumentCriteria
{
  /// <summary>
  /// Gets or sets the filter text.
  /// </summary>
  public string? FilterText { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID filter.
  /// </summary>
  public int? InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the asset class ID filter.
  /// </summary>
  public int? AssetClassId { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by active instruments only.
  /// </summary>
  public bool? IsActive { get; set; }

  /// <summary>
  /// Gets or sets whether to filter by money market instruments only.
  /// </summary>
  public bool? MoneyMarketInd { get; set; }

  /// <summary>
  /// Gets an expression that matches the criteria.
  /// </summary>
  /// <returns>An expression that can be used to filter instruments.</returns>
  public Expression<Func<Instrument, bool>> MatchesCriteria()
  {
    return instrument =>
      (this.InstrumentId == null || instrument.InstrumentId == this.InstrumentId)
      && (this.AssetClassId == null || instrument.AssetClassId == this.AssetClassId)
      && (this.IsActive == null || instrument.IsActive == this.IsActive)
      && (this.MoneyMarketInd == null || instrument.MoneyMarketInd == this.MoneyMarketInd)
      && (string.IsNullOrWhiteSpace(this.FilterText)
        || instrument.InstrumentCode.ToLower().Contains(this.FilterText.Trim().ToLower())
        || instrument.InstrumentName.ToLower().Contains(this.FilterText.Trim().ToLower()));
  }
}
