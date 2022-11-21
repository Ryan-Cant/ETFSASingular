namespace ET.Api.Models
{
  public class TradeCost : APIModelBase
  {
    /// <summary>
    /// Strate Cost Percentage
    /// </summary>
    public decimal StrateCostPercentage { get; set; }

    /// <summary>
    /// Minimum Strate Cost
    /// </summary>
    public decimal StrateCostMin { get; set; }

    /// <summary>
    /// Maximum Strate Cost
    /// </summary>
    public decimal StrateCostMax { get; set; }

    /// <summary>
    /// Investor Protection Levy
    /// </summary>
    public decimal InvestorProtectionLevy { get; set; }

    /// <summary>
    /// VAT
    /// </summary>
    public decimal Vat { get; set; }
    public decimal STT { get; set; }
    public decimal CSDPCost { get; set; }

    /// <summary>
    /// Brokerage
    /// </summary>
    public decimal Brokerage { get; set; }

    /// <summary>
    /// Money Marked Instrument Rate
    /// </summary>
    public decimal MoneyMarkedRate { get; set; }

    /// <summary>
    /// Minimum Lump Sum Amount
    /// </summary>
    public decimal MinLumpSumAmount { get; set; }

    /// <summary>
    /// Limit of annual contributions to tax free account
    /// </summary>
    public decimal AnnualContributionLimit { get; set; }

    /// <summary>
    /// The minimum value a model portfolio instrument can be traded for
    /// </summary>
    public int ModelPortfolioMinimumTradeValue { get; set; }

    /// <summary>
    /// The minimum value a etf instrument can be traded for
    /// </summary>
    public int InstrumentMinimumTradeValue { get; set; }

    /// <summary>
    /// The maximum value a etf instrument/model portfolio can be traded for, via debit order/once off collection
    /// </summary>
    public decimal MaximumTradeValue { get; set; }
  }
}