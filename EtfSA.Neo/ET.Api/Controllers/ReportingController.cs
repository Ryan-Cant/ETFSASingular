using ET.Api.Models;
using ET.Lib.Reporting;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net;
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

    /// <summary>
    /// Requests a statement from Global and returns the Statement as a Byte Array.
    /// </summary>
    [HttpGet]
    [Route("distribution-report")]
    public HttpResponseMessage GetDistributionReport([FromUri] StatementCriteria criteria)
    {
      Singular.Documents.Document DetailedStatement;
      List<Models.Reporting.Distribution> DistributionList;

      try
      {
        var portfolioTypeList = ET.Lib.Maintenance.PortfolioTypeList.GetPortfolioTypeList();
        var portfolioType = portfolioTypeList.GetItem(criteria.PortfolioTypeId).PortfolioTypeName;
        DistributionList = GetList(RODistributionList.GetRODistributionList(portfolioType, criteria.StartDate, criteria.EndDate));
      }
      catch (Exception)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Statement not Found");
      }

      if (DistributionList is null)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, "Statement document not available for the supplied criteria.");
      }

      return Request.CreateResponse(HttpStatusCode.OK, DetailedStatement, new FileMediaFormatter());
    }
  }
}