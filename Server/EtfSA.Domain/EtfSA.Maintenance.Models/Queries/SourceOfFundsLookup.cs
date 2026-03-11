namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for SourceOfFunds entity.
/// </summary>
public class SourceOfFundsLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="SourceOfFundsLookup"/> class.
  /// </summary>
  public SourceOfFundsLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="SourceOfFundsLookup"/> class.
  /// </summary>
  /// <param name="entity">The source of funds entity.</param>
  public SourceOfFundsLookup(SourceOfFunds entity)
  {
    SourceOfFundsId = entity.SourceOfFundsId;
    SourceOfFundsName = entity.SourceOfFundsName;
  }

  /// <summary>
  /// Gets or sets the source of funds ID.
  /// </summary>
  public int SourceOfFundsId { get; set; }

  /// <summary>
  /// Gets or sets the source of funds name.
  /// </summary>
  [Display(Name = "Source of Funds")]
  public string SourceOfFundsName { get; set; } = string.Empty;
}
