using System;
namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  [RoutePrefix("api/reporting")]
  public class ReportingController : APIReadOnlyControllerBase<ET.Lib.Reporting.RODistribution, ET.Lib.Reporting.RODistributionList, Models.Reporting.Distribution>
  {
    /// <summary>
    /// Returns distributions
    /// </summary>
    [HttpGet()]
    [Route("policyNumber")]
    public List<Models.Reporting.Distribution> GetDistributionList([FromUri] string PolicyNumber)
    {
      return GetList(ET.Lib.Reporting.RODistributionList.GetRODistributionList(PolicyNumber));
    }
  }
}