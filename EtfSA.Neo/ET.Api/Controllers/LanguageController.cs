namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Catalogue;

    public class LanguageController : APIControllerBase<ET.Lib.Maintenance.Language, ET.Lib.Maintenance.LanguageList, Language>
  {
    /// <summary>
    /// Returns all Language Types
    /// </summary>
    [HttpGet]
    public List<Language> GetLanguageList()
    {
      return GetList(ET.Lib.Maintenance.LanguageList.GetLanguageList());
    }
  }
}