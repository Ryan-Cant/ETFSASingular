namespace ET.Api.Models.Reporting
{
  using System;

  public class Distribution : APIModelBase
  {
    public string PolicyNo { get; set; }
    public string TransactionType { get; set; }
    public DateTime SettlementDate { get; set; }
    public string InstrumentName { get; set; }
    public string InstrumentCode { get; set; }
    public decimal Amount { get; set; }
    public decimal WithholdingTax { get; set; }
  }
}
