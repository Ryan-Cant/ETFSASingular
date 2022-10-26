namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using System.Linq;

  public class TradeRequests
  {
    // TradeRequest maps to the Business object, the other Models are used purely to accept specific instructions via the API.
    public class TradeRequest : APIModelBase
    {
      public Guid Guid { get; set; }
      public int PortfolioID { get; set; }
      public int PortfolioTypeID { get; set; }
      public int InstrumentID { get; set; }
      public int TradeTypeID { get; set; }
      public int PaymentMothodID { get; set; }
      public DateTime RequestDateTime { get; set; }
      public decimal Amount { get; set; }
      public decimal NoOfUnits { get; set; }
    }

    public class Purchase : APIModelBase
    {
      public int PortfolioTypeID { get; set; }
      public List<SelectedInstrument> SelectedInstruments { get; set; }
      public int PaymentMethodID { get; set; }
      public decimal Amount => this.SelectedInstruments.Sum(c => c.Amount);
      public string OTP { get; set; }
    }

    public class Sale : APIModelBase
    {
      public int PortfolioTypeID { get; set; }
      public int InstrumentID { get; set; }
      public decimal Amount { get; set; }
      public string OTP { get; set; }
      // public decimal NoOfUnits { get; set; }
    }

    public class Switch : APIModelBase
    {
      public int PortfolioTypeID { get; set; }
      public int InstrumentID_From { get; set; }
      public List<InstrumentsToDetails> InstrumentsToDetails { get; set; }
      public decimal Amount { get; set; }
      public string OTP { get; set; }
    }

    public class InstrumentsToDetails
    {
      public int InstrumentID_To { get; set; }
      public decimal Amount { get; set; }
    }

    public class SelectedInstrument
    {
      public int InstrumentID { get; set; }
      public decimal Amount { get; set; }
    }
  }
}