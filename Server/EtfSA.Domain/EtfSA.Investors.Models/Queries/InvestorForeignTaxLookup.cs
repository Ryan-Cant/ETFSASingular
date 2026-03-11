namespace EtfSA.Investors.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Lookup DTO for InvestorForeignTax entity.
/// </summary>
public class InvestorForeignTaxLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorForeignTaxLookup"/> class.
  /// </summary>
  public InvestorForeignTaxLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorForeignTaxLookup"/> class from an InvestorForeignTax entity.
  /// </summary>
  /// <param name="foreignTax">The foreign tax entity.</param>
  public InvestorForeignTaxLookup(InvestorForeignTax foreignTax)
  {
    InvestorForeignTaxId = foreignTax.InvestorForeignTaxId;
    InvestorId = foreignTax.InvestorId;
    TaxNumber = foreignTax.TaxNumber;
    CountryName = foreignTax.Country?.CountryName ?? string.Empty;
  }

  /// <summary>
  /// Gets or sets the investor foreign tax ID.
  /// </summary>
  public int InvestorForeignTaxId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the tax number.
  /// </summary>
  [Display(Name = "Tax Number")]
  public string? TaxNumber { get; set; }

  /// <summary>
  /// Gets or sets the country name.
  /// </summary>
  [Display(Name = "Country")]
  public string CountryName { get; set; } = string.Empty;
}
