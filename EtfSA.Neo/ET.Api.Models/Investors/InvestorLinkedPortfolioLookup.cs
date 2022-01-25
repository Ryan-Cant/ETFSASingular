namespace ET.Api.Models.Investors
{
  public class InvestorLinkedPortfolioLookup
  {
    public int PortfolioID { get; set; }

    public int PortfolioTypeID { get; set; }

    public string PortfolioType { get; set; }

    public bool IsPrimary { get; set; }

    public bool ReinvestDividends { get; set; }

    public int? DebitOrderDay { get; set; }

    public decimal? DebitOrderAmount { get; set; }
  }
}