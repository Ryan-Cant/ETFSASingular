namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for PortfolioType entity.
/// </summary>
public class PortfolioTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="PortfolioTypeLookup"/> class.
  /// </summary>
  public PortfolioTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="PortfolioTypeLookup"/> class.
  /// </summary>
  /// <param name="entity">The portfolio type entity.</param>
  public PortfolioTypeLookup(PortfolioType entity)
  {
    PortfolioTypeId = entity.PortfolioTypeId;
    PortfolioTypeName = entity.PortfolioTypeName;
    TaxFree = entity.TaxFree;
  }

  /// <summary>
  /// Gets or sets the portfolio type ID.
  /// </summary>
  public int PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type name.
  /// </summary>
  [Display(Name = "Portfolio Type")]
  public string PortfolioTypeName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets whether this is a tax-free portfolio type.
  /// </summary>
  [Display(Name = "Tax Free")]
  public bool TaxFree { get; set; }
}
