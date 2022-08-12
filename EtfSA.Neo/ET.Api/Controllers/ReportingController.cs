using ET.Lib.Reporting;
using System.Collections.Generic;
using System.Web.Http;

namespace ET.Api.Controllers
{
  [RoutePrefix("api/reporting")]
  public class ReportingController : APIReadOnlyControllerBase<RODistribution, RODistributionList, Models.Reporting.Distribution>
  {
    /// <summary>
    /// Returns distributions
    /// </summary>
    [HttpGet()]
    [Route("distributions/{portfolioType}")]
    public List<Models.Reporting.Distribution> GetDistributionList([FromUri] string portfolioType)
    {
      return GetList(RODistributionList.GetRODistributionList(portfolioType));
    }
  }
}