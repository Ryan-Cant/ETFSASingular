namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  [Route("api/country")]
  public class CountryController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROCountry, ET.Lib.Maintenance.ROCountryList, Models.Country>
  {
    /// <summary>
    /// Returns all the Countries
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public List<Models.Country> GetCountryList()
    {
      return GetList(ET.Lib.Maintenance.ROCountryList.GetROCountryList());
    }
  }
}