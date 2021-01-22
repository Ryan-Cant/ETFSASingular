namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class LanguageController : APIControllerBase<ETLib.Maintenance.Language, ETLib.Maintenance.LanguageList, Models.Language>
  {
    /// <summary>
    /// Returns all Language Types
    /// </summary>
    [HttpGet]
    public List<Models.Language> GetLanguageList()
    {
      return GetList(ETLib.Maintenance.LanguageList.GetLanguageList());
    }
  }
}