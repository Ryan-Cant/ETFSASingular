namespace ET.Api.Models
{
  using ET.Api.Models.Instruments;
  using System;
  using System.Collections.Generic;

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
    }
  }
}