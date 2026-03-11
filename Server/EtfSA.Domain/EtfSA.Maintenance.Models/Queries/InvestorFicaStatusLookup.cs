namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InvestorFicaStatus entity.
/// </summary>
public class InvestorFicaStatusLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorFicaStatusLookup"/> class.
  /// </summary>
  public InvestorFicaStatusLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorFicaStatusLookup"/> class.
  /// </summary>
  /// <param name="status">The investor FICA status entity.</param>
  public InvestorFicaStatusLookup(InvestorFicaStatus status)
  {
    InvestorFicaStatusId = status.InvestorFicaStatusId;
    InvestorFicaStatusName = status.InvestorFicaStatusName;
  }

  /// <summary>
  /// Gets or sets the investor FICA status ID.
  /// </summary>
  public int InvestorFicaStatusId { get; set; }

  /// <summary>
  /// Gets or sets the investor FICA status name.
  /// </summary>
  [Display(Name = "FICA Status")]
  public string InvestorFicaStatusName { get; set; } = string.Empty;
}
