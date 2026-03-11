namespace EtfSA.Maintenance.Models.Queries;

/// <summary>
/// Trade cost parameters returned to the investor-facing app.
/// </summary>
public class TradeCost
{
  /// <summary>Strate cost as a percentage of trade value.</summary>
  public decimal StrateCostPercentage { get; set; }

  /// <summary>Minimum Strate cost.</summary>
  public decimal StrateCostMin { get; set; }

  /// <summary>Maximum Strate cost.</summary>
  public decimal StrateCostMax { get; set; }

  /// <summary>Investor Protection Levy.</summary>
  public decimal InvestorProtectionLevy { get; set; }

  /// <summary>VAT rate.</summary>
  public decimal Vat { get; set; }

  /// <summary>Securities Transfer Tax.</summary>
  public decimal STT { get; set; }

  /// <summary>CSDP cost.</summary>
  public decimal CSDPCost { get; set; }

  /// <summary>Brokerage rate.</summary>
  public decimal Brokerage { get; set; }

  /// <summary>Money market instrument rate.</summary>
  public decimal MoneyMarkedRate { get; set; }

  /// <summary>Minimum lump-sum investment amount.</summary>
  public decimal MinLumpSumAmount { get; set; }

  /// <summary>Annual contribution limit for tax-free accounts.</summary>
  public decimal AnnualContributionLimit { get; set; }

  /// <summary>Maximum value a trade may be submitted for.</summary>
  public decimal MaximumTradeValue { get; set; }
}
