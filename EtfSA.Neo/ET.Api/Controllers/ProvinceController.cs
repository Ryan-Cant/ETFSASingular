namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  [RoutePrefix("api/province")]
  public class ProvinceController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROProvince, ET.Lib.Maintenance.ROProvinceList, Models.Province>
  {
    /// <summary>
    /// Returns all Provinces
    /// </summary>
    [HttpGet]
    [Route("get-province")]
    public List<Models.Province> GetProvinceList()
    {
      return GetList(ET.Lib.Maintenance.ROProvinceList.GetROProvinceList());
    }
  }
}