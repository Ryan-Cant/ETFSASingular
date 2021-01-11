namespace ET.Api.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using System.Collections.Generic;

  public class ProvinceController : APIReadOnlyControllerBase<ETLib.Maintenance.ROProvince, ETLib.Maintenance.ROProvinceList, Models.Province>
  {
    /// <summary>
    /// Returns all Provinces
    /// </summary>
    [Route("api/[controller]/GetProvinceList")]
    [HttpGet]
    public List<Models.Province> GetProvinceList()
    {
      return this.GetList(ETLib.Maintenance.ROProvinceList.GetROProvinceList());
    }
  }
}