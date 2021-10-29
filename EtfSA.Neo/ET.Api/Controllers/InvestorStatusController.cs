namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  [RoutePrefix("api/investor-status")]
  public class InvestorStatusController : APIReadOnlyControllerBase<ET.Lib.Investors.ROInvestorStatus, ET.Lib.Investors.ROInvestorStatusList, Models.InvestorStatus>
  {
    /// <summary>
    /// Returns all Investor Statuses
    /// </summary>
    [HttpGet]
    public List<Models.InvestorStatus> GetInvestorStatusList()
    {
      return GetList(ET.Lib.Investors.ROInvestorStatusList.GetROInvestorStatusList());
    }
  }
}