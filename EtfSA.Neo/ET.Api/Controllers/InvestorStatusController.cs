namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InvestorStatusController : APIReadOnlyControllerBase<ETLib.Investors.ROInvestorStatus, ETLib.Investors.ROInvestorStatusList, Models.InvestorStatus>
  {
    /// <summary>
    /// Returns all Investor Statuses
    /// </summary>
    [HttpGet]
    public List<Models.InvestorStatus> GetInvestorStatusList()
    {
      return GetList(ETLib.Investors.ROInvestorStatusList.GetROInvestorStatusList());
    }
  }
}