namespace EtfSA.Investors.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Lookup DTO for Portfolio entity.
/// </summary>
public class PortfolioLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="PortfolioLookup"/> class.
  /// </summary>
  public PortfolioLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="PortfolioLookup"/> class from a Portfolio entity.
  /// </summary>
  /// <param name="portfolio">The portfolio entity.</param>
  public PortfolioLookup(Portfolio portfolio)
  {
    PortfolioId = portfolio.PortfolioId;
    InvestorId = portfolio.InvestorId;
    PortfolioTypeId = portfolio.PortfolioTypeId;
    PortfolioTypeName = portfolio.PortfolioType?.PortfolioTypeName ?? string.Empty;
    PrimaryInd = portfolio.PrimaryInd;
    TermsAcceptedDate = portfolio.TermsAcceptedDate;
    ClosedDate = portfolio.ClosedDate;
    ReinvestDividends = portfolio.ReinvestDividends;
    IsActive = portfolio.IsActive;
    ContractNumber = portfolio.ContractNumber;
    TauContractOid = portfolio.TauContractOid;
  }

  /// <summary>
  /// Gets or sets the portfolio ID.
  /// </summary>
  public int PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  public int InvestorId { get; set; }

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
  /// Gets or sets whether this is the primary portfolio.
  /// </summary>
  [Display(Name = "Primary")]
  public bool PrimaryInd { get; set; }

  /// <summary>
  /// Gets or sets when terms were accepted.
  /// </summary>
  [Display(Name = "Terms Accepted")]
  public DateTime? TermsAcceptedDate { get; set; }

  /// <summary>
  /// Gets or sets when the portfolio was closed.
  /// </summary>
  [Display(Name = "Closed Date")]
  public DateTime? ClosedDate { get; set; }

  /// <summary>
  /// Gets or sets whether to reinvest dividends.
  /// </summary>
  [Display(Name = "Reinvest Dividends")]
  public bool ReinvestDividends { get; set; }

  /// <summary>
  /// Gets or sets whether the portfolio is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; }

  /// <summary>
  /// Gets or sets the TAU contract number.
  /// </summary>
  public string? ContractNumber { get; set; }

  /// <summary>
  /// Gets or sets the TAU contract OID (persistent identifier).
  /// </summary>
  public string? TauContractOid { get; set; }
}
