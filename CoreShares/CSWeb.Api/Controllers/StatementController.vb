Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class StatementController
  Inherits ApiController


  Public Function GetStatement(PortfolioGuidString As String) As Singular.Documents.Document


    'Dim SummaryStatement As Byte()
    Dim StartDate As Date = Singular.Misc.Dates.DateMonthStart(Now)
    Dim EndDate As Date = Singular.Misc.Dates.DateMonthEnd(Now)
    Dim DetailedStatement = New Singular.Documents.Document
    DetailedStatement = Singular.Documents.Document.GetDocument(15)

    CSLib.Integration.InvestorIntegration.GenerateStatementEmails()

    If DetailedStatement Is Nothing Then
      Try
        Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
        Dim Portfolio = CSLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioGuidString)

        With Portfolio
          Dim TaxFree = CSLib.CommonData.Lists.PortFolioTypeList.GetItem(Portfolio.PortfolioTypeID).TaxFree
          DetailedStatement.Document = CSLib.API.GlobalAPI.Statement.GetDetailedStatement(Investor.IDNo, TaxFree, StartDate, EndDate)
          '
          ' TODO: Remove or create seperate method, using for testing...
          'SummaryStatement = CSLib.API.GlobalAPI.Statement.GetSummaryStatement(Investor.IDNo, TaxFree, StartDate, EndDate)

        End With

      Catch ex As Exception
        'Throw New HttpException(500, "Internal Server error: " + ex.Message)
        Throw New HttpResponseException(HttpStatusCode.InternalServerError)
      End Try
    End If

    Return DetailedStatement

  End Function


End Class
