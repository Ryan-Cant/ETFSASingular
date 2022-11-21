namespace ET.Api.Models
{
  using ET.Api.Models.Instruments;
  using System.Collections.Generic;
  using static ET.Api.Models.TradeRequests;

  public class RecurringTradeRequest : APIModelBase
  {
    /// <summary>
    /// Unique Portfolio Type Identifier from the Portfolio Types list.
    /// </summary>
    public int PortfolioTypeID { get; set; }

    public int DebitOrderDay { get; set; }

    public IEnumerable<RecurringTradeRequestDetail> Instruments { get; set; }

    public int SourceOfFundsID { get; set; }

    public string SourceOfFundsDescription { get; set; }
  }

  public class RecurringTradeRequestDetail
  {
    public int InstrumentID { get; set; }

    public string InstrumentName { get; set; }

    public decimal Amount { get; set; }
  }

  public class RecurringTradeRequestPost : APIModelBase
  {
    /// <summary>
    /// Unique Portfolio Type Identifier from the Portfolio Types list.
    /// </summary>
    public int PortfolioTypeID { get; set; }
    public int DebitOrderDay { get; set; }
    public int sourceOfFundsID {get; set; } 
    public string sourceOfFundsDescription { get; set; }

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
  }

  public class DebitOrderDays : APIModelBase
  {
    public int DayOfMonth { get; set; }
    public string Description { get; set; }
  }
}