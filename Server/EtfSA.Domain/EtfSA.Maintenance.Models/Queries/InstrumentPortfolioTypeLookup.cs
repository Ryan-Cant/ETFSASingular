namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InstrumentPortfolioType entity.
/// </summary>
public class InstrumentPortfolioTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentPortfolioTypeLookup"/> class.
  /// </summary>
  public InstrumentPortfolioTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentPortfolioTypeLookup"/> class from an entity.
  /// </summary>
  /// <param name="instrumentPortfolioType">The instrument portfolio type entity.</param>
  public InstrumentPortfolioTypeLookup(InstrumentPortfolioType instrumentPortfolioType)
  {
    InstrumentPortfolioTypeId = instrumentPortfolioType.InstrumentPortfolioTypeId;
    InstrumentId = instrumentPortfolioType.InstrumentId;
    InstrumentCode = instrumentPortfolioType.Instrument?.InstrumentCode;
    PortfolioTypeId = instrumentPortfolioType.PortfolioTypeId;
    PortfolioTypeName = instrumentPortfolioType.PortfolioType?.PortfolioTypeName;
  }

  /// <summary>
  /// Gets or sets the instrument portfolio type ID.
  /// </summary>
  public int InstrumentPortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  [Display(Name = "Instrument")]
  public int InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument code.
  /// </summary>
  [Display(Name = "Instrument Code")]
  public string? InstrumentCode { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type ID.
  /// </summary>
  [Display(Name = "Portfolio Type")]
  public int PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type name.
  /// </summary>
  [Display(Name = "Portfolio Type")]
  public string? PortfolioTypeName { get; set; }
}
