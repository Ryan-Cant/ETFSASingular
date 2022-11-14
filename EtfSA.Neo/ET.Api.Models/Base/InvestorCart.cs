namespace ET.Api.Models
{
  using System;
  using System.Collections.Generic;
  using System.Linq;

  public class InvestorCart : APIModelBase
  {
    public int InvestorCartID { get; set; }
    public int PortfolioID { get; set; }
    public int SourceOfFundsID { get; set; }
    public string SourceOfFundsDescription { get; set; }
    public int InstrumentType { get; set; }
    public int PaymentType { get; set; }
    public int DebitOrderDay { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public List<InvestorCartDetails> InvestorCartDetail { get; set; }
  }

  public class InvestorCartDetails : APIModelBase
  {
    public int InvestorCartDetailID { get; set; }
    public int InvestorCartID { get; set; }
    public int InstrumentID { get; set; }
    public decimal Amount { get; set; }
  }
}