Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class StatementController
  Inherits ApiController


  Public Function RequestStatement(<FromBody()> ByVal Model As Api.Models.GetStatement) As Singular.Documents.Document

    ' --------------For testing --------------------------
    'CSLib.Integration.InvestorIntegration.GenerateStatementEmails()
    ' --------------For testing --------------------------
    Dim DetailedStatement As Singular.Documents.Document

    Try
      Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
      DetailedStatement = CSLib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, Model.PortfolioGuid.ToString, Model.StartDate, Model.EndDate)
    Catch ex As Exception
      'Throw New HttpException(500, "Internal Server error: " + ex.Message)
      Throw New HttpException(HttpStatusCode.InternalServerError, "Statement not Found")
      'Throw New HttpResponseException(HttpStatusCode.InternalServerError)
    End Try

    Return DetailedStatement

  End Function

  Public Function RequestTaxCertificate(<FromBody()> ByVal Model As Api.Models.GetStatement) As Singular.Documents.Document

    ' --------------For testing --------------------------
    'CSLib.Integration.InvestorIntegration.GenerateStatementEmails()
    ' --------------For testing --------------------------
    Dim DetailedStatement As Singular.Documents.Document

    Try
      Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
      DetailedStatement = CSLib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, Model.PortfolioGuid.ToString, Model.StartDate, Model.EndDate)
    Catch ex As Exception
      'Throw New HttpException(500, "Internal Server error: " + ex.Message)
      Throw New HttpException(HttpStatusCode.InternalServerError, "Statement not Found")
      'Throw New HttpResponseException(HttpStatusCode.InternalServerError)
    End Try

    Return DetailedStatement

  End Function



End Class
