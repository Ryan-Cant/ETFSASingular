namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class StrategyController : APIControllerBase<ET.Lib.Maintenance.Strategy, ET.Lib.Maintenance.StrategyList, Models.Strategy>
  {
    /// <summary>
    /// Returns all the Strategies
    /// </summary>
    [HttpGet]
    public List<Models.Strategy> GetStrategyList()
    {
      return GetList(ET.Lib.Maintenance.StrategyList.GetStrategyList());
    }
  }
}