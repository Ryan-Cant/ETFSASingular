namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  [RoutePrefix("api/country")]
  public class CountryController : APIControllerBase<ET.Lib.Maintenance.Country, ET.Lib.Maintenance.CountryList, Models.Country>
  {
    /// <summary>
    /// Returns all the Countries
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Route("get-country-list")]
    public List<Models.Country> GetCountryList()
    {
      return GetList(ET.Lib.Maintenance.CountryList.GetCountryList());
    }
  }
}