namespace ET.Api.Services
{
  using ET.Api.Models.Investors;

  public class InvestorQueryService
  {
    public static InvestorLookup GetInvestorLookup(int investorId)
    {
      var lookup = new InvestorLookup();

      var cProc = new Singular.CommandProc("GetProcs.getInvestorLookup", "@InvestorID", investorId);
      cProc.ExecuteReaderLocal(sdr =>
      {
        sdr.Read();
        Singular.Data.DataFunctions.PopulateObject(lookup, sdr);

        sdr.NextResult();
        Singular.Data.DataFunctions.PopulateList<InvestorLinkedPortfolioLookup>(lookup.PortfolioList, sdr);

        sdr.NextResult();
        Singular.Data.DataFunctions.PopulateList<LinkedInvestorLookup>(lookup.LinkedInvestorList, sdr);
      });

      return lookup;
    }
  }
}