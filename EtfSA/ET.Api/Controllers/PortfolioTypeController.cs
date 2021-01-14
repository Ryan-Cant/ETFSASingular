namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class PortfolioTypeController : APIControllerBase<ETLib.Maintenance.PortfolioType, ETLib.Maintenance.PortfolioTypeList, Models.PortfolioType>
  {
    /// <summary>
    /// Returns all Portfolio Types
    /// </summary>
    [HttpGet]
    public List<Models.PortfolioType> GetPortfolioTypeList()
    {
      return GetList(ETLib.Maintenance.PortfolioTypeList.GetPortfolioTypeList());
    }
  }
}