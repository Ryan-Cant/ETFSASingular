namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  public class RegionController : APIControllerBase<ET.Lib.Maintenance.Region, ET.Lib.Maintenance.RegionList, Models.Region>
  {
    /// <summary>
    /// Returns all the Regions
    /// </summary>
    [HttpGet]
    public List<Models.Region> GetRegionList()
    {
      return GetList(ET.Lib.Maintenance.RegionList.GetRegionList());
    }
  }
}