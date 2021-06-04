namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System;
  using System.Net;
  using System.Net.Http;

  public class StatementController : System.Web.Http.ApiController
  {
    /// <summary>
    /// Requests a statement from Global and returns the Statement as a Byte Array.
    /// </summary>
    [HttpGet]
    public HttpResponseMessage GetStatementDocument(int PortfolioTypeID, string StartDate, string EndDate)
    {
      Singular.Documents.Document DetailedStatement;
      DateTime mStartDate;
      DateTime mEndDate;

      try
      {
        mStartDate = DateTime.Parse(StartDate).Date;
        mEndDate = DateTime.Parse(EndDate).Date;
      }
      catch (Exception)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Invalid Date Format");
      }

      try
      {
        var Investor = ET.Lib.Investors.Investor.GetInvestor();
        DetailedStatement = ET.Lib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, PortfolioTypeID, mStartDate, mEndDate);
      }
      catch (Exception)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Statement not Found");
      }

      if (DetailedStatement is null)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, "Statement document not available for the supplied criteria.");
      }

      return Request.CreateResponse(HttpStatusCode.OK, DetailedStatement, new FileMediaFormatter());
    }
  }
}