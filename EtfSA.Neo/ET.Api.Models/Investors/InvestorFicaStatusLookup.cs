namespace ET.Api.Models.Investors
{
  using System;
  using System.Collections.Generic;
  using System.Text;

  public class InvestorFicaStatusLookup
  {
    public int InvestorID { get; set; }

    public int IdentityStatus { get; set; }

    public int AddressStatus { get; set; }

    public int TaxStatus { get; set; }

    public int? BankDetailsStatus { get; set; }

    public int? ThirdPartyBankDetailsStatus { get; set; }

    public string IdentityFailedReason { get; set; }

    public string AddressFailedReason { get; set; }

    public string TaxFailedReason { get; set; }

    public static InvestorFicaStatusLookup Fetch(int investorId)
    {
      return Singular.CommandProc.GetObject<InvestorFicaStatusLookup>("GetProcs.getInvestorFicaStatusLookup", new { InvestorID = investorId });
    }
  }
}
