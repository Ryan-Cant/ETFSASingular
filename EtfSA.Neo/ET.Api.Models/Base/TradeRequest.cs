namespace ET.Api.Models
{
  using System.Collections.Generic;
  using ET.Api.Models.Instruments;

  public class TradeRequests
  {
    public class Purchase : PurchaseTradeRequestBase
    {
      public List<InstrumentDetail> SelectedInstruments { get; set; }
      public int PaymentMethodID { get; set; }
      public string OTP { get; set; }
    }

    public class Sale : APIModelBase
    {
      public int InvestorID { get; set; }
      public int PortfolioTypeID { get; set; }
      public int InstrumentID { get; set; }
      public decimal Amount { get; set; }
      public string OTP { get; set; }
    }

    public class Switch : APIModelBase
    {
      public int PortfolioTypeID { get; set; }
      public int InstrumentIDFrom { get; set; }
      public List<InstrumentDetail> SwitchToInstrumentDetails { get; set; }
      public decimal Amount { get; set; }
      public string OTP { get; set; }
      public int InvestorID { get; set; }
    }
  }
}