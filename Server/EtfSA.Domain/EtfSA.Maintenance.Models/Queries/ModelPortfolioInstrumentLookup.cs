namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for ModelPortfolioInstrument entity.
/// </summary>
public class ModelPortfolioInstrumentLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="ModelPortfolioInstrumentLookup"/> class.
  /// </summary>
  public ModelPortfolioInstrumentLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="ModelPortfolioInstrumentLookup"/> class from an entity.
  /// </summary>
  /// <param name="modelPortfolioInstrument">The model portfolio instrument entity.</param>
  public ModelPortfolioInstrumentLookup(ModelPortfolioInstrument modelPortfolioInstrument)
  {
    ModelPortfolioInstrumentId = modelPortfolioInstrument.ModelPortfolioInstrumentId;
    InstrumentId = modelPortfolioInstrument.InstrumentId;
    InstrumentCode = modelPortfolioInstrument.InstrumentCode;
  }

  /// <summary>
  /// Gets or sets the model portfolio instrument ID.
  /// </summary>
  public int ModelPortfolioInstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument ID.
  /// </summary>
  [Display(Name = "Instrument")]
  public int? InstrumentId { get; set; }

  /// <summary>
  /// Gets or sets the instrument code.
  /// </summary>
  [Display(Name = "Instrument Code")]
  public string InstrumentCode { get; set; } = string.Empty;
}
