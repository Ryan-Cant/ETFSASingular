namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class LanguageController : APIControllerBase<ET.Lib.Maintenance.Language, ET.Lib.Maintenance.LanguageList, Models.Language>
  {
    /// <summary>
    /// Returns all Language Types
    /// </summary>
    [HttpGet]
    public List<Models.Language> GetLanguageList()
    {
      return GetList(ET.Lib.Maintenance.LanguageList.GetLanguageList());
    }
  }
}