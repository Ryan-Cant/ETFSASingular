namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InvestorHistoryStatus entity.
/// </summary>
public class InvestorHistoryStatusLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorHistoryStatusLookup"/> class.
  /// </summary>
  public InvestorHistoryStatusLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorHistoryStatusLookup"/> class.
  /// </summary>
  /// <param name="status">The investor history status entity.</param>
  public InvestorHistoryStatusLookup(InvestorHistoryStatus status)
  {
    InvestorHistoryStatusId = status.InvestorHistoryStatusId;
    Description = status.Description;
  }

  /// <summary>
  /// Gets or sets the investor history status ID.
  /// </summary>
  public int InvestorHistoryStatusId { get; set; }

  /// <summary>
  /// Gets or sets the status description.
  /// </summary>
  [Display(Name = "Description")]
  public string Description { get; set; } = string.Empty;
}
