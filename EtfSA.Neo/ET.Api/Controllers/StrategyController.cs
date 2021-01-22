namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class StrategyController : APIControllerBase<ETLib.Maintenance.Strategy, ETLib.Maintenance.StrategyList, Models.Strategy>
  {
    /// <summary>
    /// Returns all the Strategies
    /// </summary>
    [HttpGet]
    public List<Models.Strategy> GetStrategyList()
    {
      return GetList(ETLib.Maintenance.StrategyList.GetStrategyList());
    }
  }
}