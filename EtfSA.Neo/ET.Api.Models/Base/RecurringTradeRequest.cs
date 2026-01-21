namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using ET.Api.Models.Instruments;

  public class RecurringTradeRequest : PurchaseTradeRequestBase
  {
    public int DebitOrderDay { get; set; }

    public IEnumerable<RecurringTradeRequestDetail> Instruments { get; set; }
  }

  public class RecurringTradeRequestDetail
  {
    public int InstrumentID { get; set; }

    public string InstrumentName { get; set; }

    public decimal Amount { get; set; }
  }

  public class RecurringTradeRequestPost : PurchaseTradeRequestBase
  {
    public int DebitOrderDay { get; set; }

    /// <summary>
    /// Instrument Id being added / edited. If this is null, then only the debit order day is being changed.
    /// </summary>
    public List<InstrumentDetail> SelectedInstruments { get; set; } = new List<InstrumentDetail>();
    public string OTP { get; set; }
  }

  public class RecurringTradeRequestCancel : APIModelBase
  {
    /// <summary>
    /// Unique Portfolio Type Identifier from the Portfolio Types list.
    /// </summary>
    public int PortfolioTypeID { get; set; }
    public int InstrumentID { get; set; }
    public int InvestorID { get; set; }
  }

  public class DebitOrderDays : APIModelBase
  {
    public int DayOfMonth { get; set; }
    public string Description { get; set; }
  }

  public class TAUDebitOrder : APIModelBase
  {
    public string ContractNumber { get; set; }
    public string SelfLink { get; set; }
    public int PortfolioTypeID { get; set; }
    public DateTime StartDate { get; set; }
    public decimal Amount { get; set; }
  }
}