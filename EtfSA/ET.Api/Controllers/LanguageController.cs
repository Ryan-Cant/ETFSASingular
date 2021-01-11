namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using Microsoft.AspNetCore.Mvc;

  public class LanguageController : APIControllerBase<ETLib.Maintenance.Language, ETLib.Maintenance.LanguageList, Models.Language>
  {
    /// <summary>
    /// Returns all Language Types
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.Language> GetLanguageList()
    {
      return this.GetList(ETLib.Maintenance.LanguageList.GetLanguageList());
    }
  }
}