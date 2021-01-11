namespace ET.Api.Controllers
{
  using Microsoft.AspNetCore.Http;
  using Microsoft.AspNetCore.Mvc;
  using System;
  using System.Net;
  using System.Net.Http;

  public class StatementController : Controller
  {
    /// <summary>
    /// Requests a statement from Global and returns the Statement as a Byte Array.
    /// </summary>
    [Route("api/[controller]/GetStatementDocument")]
    [HttpGet]
    public HttpResponseMessage GetStatementDocument(int PortfolioTypeID, string StartDate, string EndDate)// Singular.Documents.Document
    {
      // Public Function GetStatementDocument(PortfolioTypeID As Integer) As System.Net.Http.HttpResponseMessage 'Singular.Documents.Document
      // --------------For testing --------------------------
      // ETLib.Integration.InvestorIntegration.GenerateStatementEmails()
      // --------------For testing --------------------------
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
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.InternalServerError}. Invalid Date Format");
      }

      try
      {
        var Investor = ETLib.Investors.Investor.GetInvestorFromIdentity();
        DetailedStatement = ETLib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, PortfolioTypeID, mStartDate, mEndDate);
      }
      catch (Exception)
      {
        // Throw New HttpException(500, "Internal Server error: " + ex.Message)
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.InternalServerError}. Statement not Found");
        // Throw New HttpResponseException(HttpStatusCode.InternalServerError)
      }

      if (DetailedStatement is null)
      {
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.Gone}. Statement document not available for the supplied criteria.");
      }

      HttpResponseMessage response = null;
      return response.Content.ReadAsHttpRequestMessageAsync(Helpers.SerializeJSON(DetailedStatement)).Result.CreateResponse(HttpStatusCode.OK);
    }

    // ''' <summary>
    // ''' Requests a Tax Certificate from Global and returns as a Byte Array.
    // ''' Currently not Functioning as there is no functionality for this at Global.
    // ''' A notification should be displayed to the user to contact the call centre.
    // ''' </summary>
    // ''' <returns></returns>
    // ''' <remarks></remarks>
    // Public Function RequestTaxCertificate(<FromBody()> ByVal Model As Api.Models.GetStatement) As System.Net.Http.HttpResponseMessage 'Singular.Documents.Document

    // ' --------------For testing --------------------------
    // 'ETLib.Integration.InvestorIntegration.GenerateStatementEmails()
    // ' --------------For testing --------------------------
    // 'Dim DetailedStatement As Singular.Documents.Document
    // Dim DetailedStatement = Singular.Documents.Document.NewDocument

    // ''DetailedStatement = Singular.Documents.Document.GetDocument(21)

    // 'Try
    // '  Dim Investor = ETLib.Investors.Investor.GetInvestor(ETLib.Security.ETWebSecurity.CurrentIdentity.InvestorID)
    // '  DetailedStatement = ETLib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, Model.PortfolioGuid.ToString, Model.StartDate, Model.EndDate)
    // 'Catch ex As Exception
    // '  'Throw New HttpException(500, "Internal Server error: " + ex.Message)
    // '  Throw New HttpException(HttpStatusCode.InternalServerError, "Statement not Found")
    // '  'Throw New HttpResponseException(HttpStatusCode.InternalServerError)
    // 'End Try

    // Return Request.CreateResponse(HttpStatusCode.OK, DetailedStatement, New FileMediaFormatter())
    // 'Return DetailedStatement

    // End Function
  }
}