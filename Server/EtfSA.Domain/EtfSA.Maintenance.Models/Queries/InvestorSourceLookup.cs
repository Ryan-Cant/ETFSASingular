namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InvestorSource entity.
/// </summary>
public class InvestorSourceLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorSourceLookup"/> class.
  /// </summary>
  public InvestorSourceLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorSourceLookup"/> class.
  /// </summary>
  /// <param name="entity">The investor source entity.</param>
  public InvestorSourceLookup(InvestorSource entity)
  {
    InvestorSourceId = entity.InvestorSourceId;
    InvestorSourceName = entity.InvestorSourceName;
  }

  /// <summary>
  /// Gets or sets the investor source ID.
  /// </summary>
  public int InvestorSourceId { get; set; }

  /// <summary>
  /// Gets or sets the investor source name.
  /// </summary>
  [Display(Name = "Investor Source")]
  public string InvestorSourceName { get; set; } = string.Empty;
}
