namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class RegionController : APIControllerBase<ETLib.Maintenance.Region, ETLib.Maintenance.RegionList, Models.Region>
  {
    /// <summary>
    /// Returns all the Regions
    /// </summary>
    [HttpGet]
    public List<Models.Region> GetRegionList()
    {
      return GetList(ETLib.Maintenance.RegionList.GetRegionList());
    }
  }
}