namespace EtfSA.Investors.Models.Queries;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Lookup DTO for PoliticalSensitivity entity.
/// </summary>
public class PoliticalSensitivityLookup
{
  /// <summary>
  /// Gets or sets the political sensitivity ID.
  /// </summary>
  public int PoliticalSensitivityId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets whether the investor is associated with a politically exposed person.
  /// </summary>
  [Display(Name = "Associated")]
  public bool AssociatedInd { get; set; }

  /// <summary>
  /// Gets or sets the jurisdiction of political exposure.
  /// </summary>
  public string? Jurisdiction { get; set; }

  /// <summary>
  /// Gets or sets the duration of political exposure.
  /// </summary>
  public string? Duration { get; set; }

  /// <summary>
  /// Gets or sets the year of political exposure.
  /// </summary>
  public string? Year { get; set; }

  /// <summary>
  /// Gets or sets the political position held.
  /// </summary>
  public string? Position { get; set; }
}
