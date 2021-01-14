namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class FAQController : APIControllerBase<ETLib.Maintenance.FAQ, ETLib.Maintenance.FAQList, Models.FAQ>
  {
    /// <summary>
    /// Returns all Frequently asked questions
    /// </summary>
    [HttpGet]
    public List<Models.FAQ> GetFAQList()
    {
      return GetList(ETLib.Maintenance.FAQList.GetFAQList());
    }
  }
}