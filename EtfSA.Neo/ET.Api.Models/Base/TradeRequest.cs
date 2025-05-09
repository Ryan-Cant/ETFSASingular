using System.Collections.Generic;
using ET.Api.Models.Instruments;

namespace ET.Api.Models
{
  public class TradeRequests
  {
    public class Purchase : PurchaseTradeRequestBase
    {
      public int InvestorID { get; set; }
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
      public int InstrumentID_From { get; set; }
      public List<InstrumentDetail> SwitchToInstrumentDetails { get; set; }
      public decimal Amount { get; set; }
      public string OTP { get; set; }
      public int InvestorID { get; set; }
    }
  }
}