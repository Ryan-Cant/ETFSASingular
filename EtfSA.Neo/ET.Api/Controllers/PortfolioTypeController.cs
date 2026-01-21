namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;
  using ET.Api.Models.Base.Portfolio;

  public class PortfolioTypeController : APIControllerBase<ET.Lib.Maintenance.PortfolioType, ET.Lib.Maintenance.PortfolioTypeList, PortfolioType>
  {
    /// <summary>
    /// Returns all Portfolio Types
    /// </summary>
    [HttpGet]
    public List<PortfolioType> GetPortfolioTypeList()
    {
      return this.GetList(ET.Lib.Maintenance.PortfolioTypeList.GetPortfolioTypeList());
    }
  }
}