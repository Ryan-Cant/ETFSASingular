Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class StatementController
  Inherits ApiController


  Public Function GetStatement(PortfolioGuidString As String) As Singular.Documents.Document

    ' --------------For testing --------------------------
    CSLib.Integration.InvestorIntegration.GenerateStatementEmails()
    ' --------------For testing --------------------------
    Dim DetailedStatement = New Singular.Documents.Document

    Try
      Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
      DetailedStatement = CSLib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, PortfolioGuidString)
    Catch ex As Exception
      'Throw New HttpException(500, "Internal Server error: " + ex.Message)
      Throw New HttpResponseException(HttpStatusCode.InternalServerError)
    End Try

    Return DetailedStatement

  End Function


End Class
