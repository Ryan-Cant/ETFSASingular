namespace ET.Api.Models.Investors
{
  public class InvestorFicaStatus : APIModelBase
  {
    /// <summary>
    /// Unique Identifier used to identify an Investor FICA Status
    /// </summary>
    public int InvestorFICAStatusID { get; set; }

    /// <summary>
    /// The name of the Investor FICA Status
    /// </summary>
    public string InvestorFICAStatus { get; set; }
  }
}