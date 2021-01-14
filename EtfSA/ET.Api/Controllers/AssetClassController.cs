namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class AssetClassController : APIControllerBase<ETLib.Maintenance.AssetClass, ETLib.Maintenance.AssetClassList, Models.AssetClass>
  {
    /// <summary>
    /// Returns all the Asset Classes
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public List<Models.AssetClass> GetAssetClassList()
    {
     return GetList(ETLib.Maintenance.AssetClassList.GetAssetClassList());
    }
  }
}
