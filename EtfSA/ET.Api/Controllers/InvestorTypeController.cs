namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InvestorTypeController : APIControllerBase<ETLib.Maintenance.InvestorType, ETLib.Maintenance.InvestorTypeList, Models.InvestorType>
  {
    /// <summary>
    /// Returns all Investor Types
    /// </summary>
    [HttpGet]
    public List<Models.InvestorType> GetInvestorTypeList()
    {
      return GetList(ETLib.Maintenance.InvestorTypeList.GetInvestorTypeList());
    }
  }
}