namespace EtfSA.Maintenance.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for MarketPrice entity.
/// </summary>
public class MarketPriceLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="MarketPriceLookup"/> class.
  /// </summary>
  public MarketPriceLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="MarketPriceLookup"/> class.
  /// </summary>
  /// <param name="entity">The market price entity.</param>
  public MarketPriceLookup(MarketPrice entity)
  {
    MarketPriceId = entity.MarketPriceId;
    InstrumentId = entity.InstrumentId;
    PriceDate = entity.PriceDate;
    Price = entity.Price;
    InstrumentCode = entity.Instrument?.InstrumentCode;
    InstrumentName = entity.Instrument?.InstrumentName;
  }

  /// <summary>
  /// Gets or sets the market price ID.
  /// </summary>
  public int MarketPriceId { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the price date.
  /// </summary>
  [Display(Name = "Price Date")]
  public DateTime PriceDate { get; set; }

  /// <summary>
  /// Gets or sets the price.
  /// </summary>
  [Display(Name = "Price")]
  public decimal Price { get; set; }

  /// <summary>
  /// Gets or sets the instrument code.
  /// </summary>
  [Display(Name = "Instrument Code")]
  public string? InstrumentCode { get; set; }

  /// <summary>
  /// Gets or sets the instrument name.
  /// </summary>
  [Display(Name = "Instrument")]
  public string? InstrumentName { get; set; }
}
