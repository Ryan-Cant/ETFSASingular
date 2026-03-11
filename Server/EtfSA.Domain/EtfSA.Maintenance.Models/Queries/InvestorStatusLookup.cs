namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InvestorStatus entity.
/// </summary>
public class InvestorStatusLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorStatusLookup"/> class.
  /// </summary>
  public InvestorStatusLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorStatusLookup"/> class.
  /// </summary>
  /// <param name="entity">The investor status entity.</param>
  public InvestorStatusLookup(InvestorStatus entity)
  {
    InvestorStatusId = entity.InvestorStatusId;
    InvestorStatusName = entity.InvestorStatusName;
  }

  /// <summary>
  /// Gets or sets the investor status ID.
  /// </summary>
  public int InvestorStatusId { get; set; }

  /// <summary>
  /// Gets or sets the investor status name.
  /// </summary>
  [Display(Name = "Investor Status")]
  public string InvestorStatusName { get; set; } = string.Empty;
}
