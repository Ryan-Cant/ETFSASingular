namespace ET.Api.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using System.Collections.Generic;

  public class RegionController : APIControllerBase<ETLib.Maintenance.Region, ETLib.Maintenance.RegionList, Models.Region>
  {
    /// <summary>
    /// Returns all the Regions
    /// </summary>
    [Route("api/[controller]/GetRegionList")]
    [HttpGet]
    public List<Models.Region> GetRegionList()
    {
      return this.GetList(ETLib.Maintenance.RegionList.GetRegionList());
    }
  }
}