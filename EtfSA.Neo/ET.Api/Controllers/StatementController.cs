namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System;
  using System.Net;
  using System.Net.Http;
  using ET.Api.Models;

  [RoutePrefix("api/statement")]
  public class StatementController : System.Web.Http.ApiController
  {
    /// <summary>
    /// Requests a statement from Global and returns the Statement as a Byte Array.
    /// </summary>
    [HttpGet]
    [Route("")]
    public HttpResponseMessage GetStatementDocument([FromUri] StatementCriteria criteria)
    {
      var investorInfo = ET.Lib.Security.ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(criteria.InvestorId);
      Singular.Documents.Document DetailedStatement;

      try
      {
        DetailedStatement = ET.Lib.Integration.InvestorIntegration.GetDetailedStatementForInvestorFromGlobal(investorInfo.IDNo, criteria.PortfolioTypeId, criteria.StartDate, criteria.EndDate);
      }
      catch (Exception)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Statement not Found");
      }

      if (DetailedStatement is null)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, "Statement document not available for the supplied criteria.");
      }

      return this.Request.CreateResponse(HttpStatusCode.OK, DetailedStatement, new FileMediaFormatter());
    }
  }
}