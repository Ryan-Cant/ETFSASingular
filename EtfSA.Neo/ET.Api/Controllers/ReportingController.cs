using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ET.Api.Models;
using ET.Api.Services;
using ET.Lib.Reporting;
using Microsoft.Ajax.Utilities;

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
    /// Returns a http response with the distribution reporting content for the given criteria
    /// </summary>
    [HttpGet]
    [Route("distribution-report")]
    public HttpResponseMessage GetDistributionReport([FromUri] StatementCriteria criteria)
    {
      List<Models.Reporting.Distribution> distributionList;

      // Get the list
      var portfolioTypeList = ET.Lib.Maintenance.PortfolioTypeList.GetPortfolioTypeList();
      var portfolioType = portfolioTypeList.GetItem(criteria.PortfolioTypeId).PortfolioTypeName;
      distributionList = GetList(RODistributionList.GetRODistributionList(portfolioType, criteria.StartDate, criteria.EndDate));

      if (distributionList.Count == 0)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, "Distribution document not available for the supplied criteria.");
      }

      var reportName = string.Format("Distributions_{0}_{1}_{2}.xlsx", portfolioType.Replace(" ", string.Empty), criteria.StartDate.ToString("dd-MMM-yyyy"), criteria.EndDate.ToString("dd-MMM-yyyy"));

      // Get byte array from list
      var distributionListArray = ExportService.ConvertListToByteArray(distributionList, reportName.SubstringUpToFirst('_'));

      // Convert the byte array into a document response
      var docResponse = DocumentController.ConvertDocumentToResponse(distributionListArray, reportName, true, false);

      return docResponse;
    }
  }
}