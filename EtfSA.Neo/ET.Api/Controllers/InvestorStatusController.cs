namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Investors;

    [RoutePrefix("api/investor-status")]
  public class InvestorStatusController : APIReadOnlyControllerBase<ET.Lib.Investors.ROInvestorStatus, ET.Lib.Investors.ROInvestorStatusList, InvestorStatus>
  {
    /// <summary>
    /// Returns all Investor Statuses
    /// </summary>
    [HttpGet]
    public List<InvestorStatus> GetInvestorStatusList()
    {
      return GetList(ET.Lib.Investors.ROInvestorStatusList.GetROInvestorStatusList());
    }
  }
}