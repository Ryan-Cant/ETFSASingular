namespace EtfSA.BackgroundServices.Models;

using System;

/// <summary>
/// Represents a single discrepancy row for the Hub vs TAU recurring trade comparison.
/// One side will be populated while the other remains null.
/// </summary>
public class DiscrepancyItem
{
  /// <summary>Gets or sets the TAU contract number.</summary>
  public string? ContractNumber { get; set; }

  /// <summary>Gets or sets the Hub investor ID.</summary>
  public int? InvestorId { get; set; }

  /// <summary>Gets or sets the portfolio type name.</summary>
  public string? PortfolioType { get; set; }

  // --- Hub columns (populated for Hub-not-in-TAU) ---

  /// <summary>Gets or sets the Hub debit order day.</summary>
  public int? HubDebitOrderDate { get; set; }

  /// <summary>Gets or sets the Hub instrument code.</summary>
  public string? HubInstrumentCode { get; set; }

  /// <summary>Gets or sets the Hub investment amount.</summary>
  public decimal? HubInvestmentAmount { get; set; }

  /// <summary>Gets or sets the Hub bank name.</summary>
  public string? HubBankName { get; set; }

  /// <summary>Gets or sets the Hub account number.</summary>
  public string? HubAccountNumber { get; set; }

  /// <summary>Gets or sets the Hub branch code.</summary>
  public string? HubBranchCode { get; set; }

  /// <summary>Gets or sets whether the Hub bank detail is third-party.</summary>
  public bool? IsThirdPartyBankDetails { get; set; }

  /// <summary>Gets or sets the Hub start date.</summary>
  public DateTime? HubStartDate { get; set; }

  // --- TAU columns (populated for TAU-not-in-Hub) ---

  /// <summary>Gets or sets the TAU debit order date.</summary>
  public string? TauDebitOrderDate { get; set; }

  /// <summary>Gets or sets the TAU instrument code.</summary>
  public string? TauInstrumentCode { get; set; }

  /// <summary>Gets or sets the TAU investment amount.</summary>
  public decimal? TauInvestmentAmount { get; set; }

  /// <summary>Gets or sets the TAU bank name.</summary>
  public string? TauBankName { get; set; }

  /// <summary>Gets or sets the TAU bank account number.</summary>
  public string? TauBankAccountNumber { get; set; }

  /// <summary>Gets or sets the TAU branch code.</summary>
  public string? TauBranchCode { get; set; }

  /// <summary>Gets or sets the TAU commencement date.</summary>
  public string? TauCommencementDate { get; set; }
}
