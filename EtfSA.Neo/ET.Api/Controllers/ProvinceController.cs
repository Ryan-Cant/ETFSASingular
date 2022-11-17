namespace ET.Api.Controllers
{
    using System.Web.Http;
    using System.Collections.Generic;
    using ET.Api.Models.Catalogue;

    [Route("api/province")]
  public class ProvinceController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROProvince, ET.Lib.Maintenance.ROProvinceList, Province>
  {
    /// <summary>
    /// Returns all Provinces
    /// </summary>
    [HttpGet]
    public List<Province> GetProvinceList()
    {
      return GetList(ET.Lib.Maintenance.ROProvinceList.GetROProvinceList());
    }
  }
}