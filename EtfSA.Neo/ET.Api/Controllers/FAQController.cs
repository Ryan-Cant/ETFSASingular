namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  [RoutePrefix("api/FAQ")]
  public class FAQController : APIControllerBase<ET.Lib.Maintenance.FAQ, ET.Lib.Maintenance.FAQList, Models.FAQ>
  {
    /// <summary>
    /// Returns all Frequently asked questions
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [Route("")]
    public List<Models.FAQ> GetFAQList()
    {
      return this.GetList(ET.Lib.Maintenance.FAQList.GetFAQList());
    }
  }
}