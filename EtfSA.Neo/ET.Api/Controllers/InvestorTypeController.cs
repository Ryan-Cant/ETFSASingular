namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InvestorTypeController : APIControllerBase<ET.Lib.Maintenance.InvestorType, ET.Lib.Maintenance.InvestorTypeList, Models.InvestorType>
  {
    /// <summary>
    /// Returns all Investor Types
    /// </summary>
    [HttpGet]
    public List<Models.InvestorType> GetInvestorTypeList()
    {
      return this.GetList(ET.Lib.Maintenance.InvestorTypeList.GetInvestorTypeList());
    }
  }
}