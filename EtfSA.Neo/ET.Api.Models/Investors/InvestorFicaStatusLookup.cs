namespace ET.Api.Models.Investors
{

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

    /// <summary>
    /// Retrieves the FICA status lookup for a specified investor.
    /// </summary>
    /// <param name="investorId">The unique identifier of the investor.</param>
    /// <returns>An <see cref="InvestorFicaStatusLookup"/> containing the investor's FICA statuses.</returns>
    public static InvestorFicaStatusLookup Fetch(int investorId)
    {
      return Singular.CommandProc.GetObject<InvestorFicaStatusLookup>("GetProcs.getInvestorFicaStatusLookup", new { InvestorID = investorId });
    }
  }
}
