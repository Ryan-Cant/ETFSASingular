namespace ET.Api.Controllers
{
  using System.Web.Mvc;
  using System.Collections.Generic;

  public class ProvinceController : APIReadOnlyControllerBase<ETLib.Maintenance.ROProvince, ETLib.Maintenance.ROProvinceList, Models.Province>
  {
    /// <summary>
    /// Returns all Provinces
    /// </summary>
    [HttpGet]
    public List<Models.Province> GetProvinceList()
    {
      return GetList(ETLib.Maintenance.ROProvinceList.GetROProvinceList());
    }
  }
}