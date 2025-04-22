
namespace ET.Api.Models
{
  public abstract class PurchaseTradeRequestBase : APIModelBase
  {
    public int InvestorID { get; set; }
    /// <summary>
    /// Reference to the portfolio type
    /// </summary>
    public int PortfolioTypeID { get; set; }
    public int? SourceOfFundsID { get; set; }
    public string SourceOfFundsAdditionalInfo { get; set; }
  }
}
