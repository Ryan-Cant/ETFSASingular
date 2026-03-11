namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InstrumentRiskRating entity.
/// </summary>
public class InstrumentRiskRatingLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentRiskRatingLookup"/> class.
  /// </summary>
  public InstrumentRiskRatingLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentRiskRatingLookup"/> class.
  /// </summary>
  /// <param name="riskRating">The instrument risk rating entity.</param>
  public InstrumentRiskRatingLookup(InstrumentRiskRating riskRating)
  {
    InstrumentRiskRatingId = riskRating.InstrumentRiskRatingId;
    RiskRating = riskRating.RiskRating;
    Description = riskRating.Description;
  }

  /// <summary>
  /// Gets or sets the instrument risk rating ID.
  /// </summary>
  public int InstrumentRiskRatingId { get; set; }

  /// <summary>
  /// Gets or sets the risk rating value.
  /// </summary>
  [Display(Name = "Risk Rating")]
  public int RiskRating { get; set; }

  /// <summary>
  /// Gets or sets the description.
  /// </summary>
  [Display(Name = "Description")]
  public string? Description { get; set; }
}
