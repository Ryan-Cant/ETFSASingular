namespace ET.Api.Controllers
{
  using System.Web.Mvc;
  using System.Collections.Generic;

  public class StrategyController : APIControllerBase<ETLib.Maintenance.Strategy, ETLib.Maintenance.StrategyList, Models.Strategy>
  {
    /// <summary>
    /// Returns all the Strategies
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.Strategy> GetStrategyList()
    {
      return GetList(ETLib.Maintenance.StrategyList.GetStrategyList());
    }
  }
}