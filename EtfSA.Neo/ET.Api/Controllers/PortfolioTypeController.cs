namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class PortfolioTypeController : APIControllerBase<ET.Lib.Maintenance.PortfolioType, ET.Lib.Maintenance.PortfolioTypeList, Models.PortfolioType>
  {
    /// <summary>
    /// Returns all Portfolio Types
    /// </summary>
    [HttpGet]
    public List<Models.PortfolioType> GetPortfolioTypeList()
    {
      return GetList(ET.Lib.Maintenance.PortfolioTypeList.GetPortfolioTypeList());
    }
  }
}