namespace ET.Api.Controllers
{
    using System.Web.Http;
    using System.Collections.Generic;
    using ET.Api.Models.Catalogue;

    public class StrategyController : APIControllerBase<ET.Lib.Maintenance.Strategy, ET.Lib.Maintenance.StrategyList, Strategy>
  {
    /// <summary>
    /// Returns all the Strategies
    /// </summary>
    [HttpGet]
    public List<Strategy> GetStrategyList()
    {
      return GetList(ET.Lib.Maintenance.StrategyList.GetStrategyList());
    }
  }
}