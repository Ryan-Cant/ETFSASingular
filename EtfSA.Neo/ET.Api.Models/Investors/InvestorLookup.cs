namespace ET.Api.Models.Investors
{
  using System;
  using System.Collections.Generic;
  using System.Text;

  public class InvestorLookup
  {
    public int InvestorID { get; set; }

    public int InvestorStatusID { get; set; }

    public int InvestorTypeID { get; set; }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public static InvestorLookup Fetch(int investorId)
    {
      return Singular.CommandProc.GetObject<InvestorLookup>("GetProcs.getInvestorLookup", new { InvestorID = investorId });
    }
  }
}