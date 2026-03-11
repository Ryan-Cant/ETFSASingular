namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Instrument entity.
/// </summary>
public class InstrumentLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentLookup"/> class.
  /// </summary>
  public InstrumentLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentLookup"/> class from an Instrument entity.
  /// </summary>
  /// <param name="instrument">The instrument entity.</param>
  public InstrumentLookup(Instrument instrument)
  {
    InstrumentId = instrument.InstrumentId;
    InstrumentCode = instrument.InstrumentCode;
    InstrumentName = instrument.InstrumentName;
    BuyPrice = instrument.BuyPrice;
    SellPrice = instrument.SellPrice;
    IsActive = instrument.IsActive;
    AssetClassName = instrument.AssetClass?.AssetClassName;
  }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument code.
  /// </summary>
  [Display(Name = "Code")]
  public string InstrumentCode { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the instrument name.
  /// </summary>
  [Display(Name = "Name")]
  public string InstrumentName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the buy price.
  /// </summary>
  [Display(Name = "Buy Price")]
  public decimal BuyPrice { get; set; }

  /// <summary>
  /// Gets or sets the sell price.
  /// </summary>
  [Display(Name = "Sell Price")]
  public decimal SellPrice { get; set; }

  /// <summary>
  /// Gets or sets whether this instrument is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; }

  /// <summary>
  /// Gets or sets the asset class name.
  /// </summary>
  [Display(Name = "Asset Class")]
  public string? AssetClassName { get; set; }
}
