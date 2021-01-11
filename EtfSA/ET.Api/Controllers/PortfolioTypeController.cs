namespace ET.Api.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using System.Collections.Generic;

  public class PortfolioTypeController : APIControllerBase<ETLib.Maintenance.PortfolioType, ETLib.Maintenance.PortfolioTypeList, Models.PortfolioType>
  {
    /// <summary>
    /// Returns all Portfolio Types
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.PortfolioType> GetPortfolioTypeList()
    {
      return this.GetList(ETLib.Maintenance.PortfolioTypeList.GetPortfolioTypeList());
    }
  }
}