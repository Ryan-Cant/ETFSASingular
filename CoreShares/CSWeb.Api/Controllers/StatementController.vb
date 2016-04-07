Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class StatementController
  Inherits ApiController

  '<HttpPost>
  'Public Function InsertDocument(Document As Singular.Documents.Document) As Integer

  '  Return Document.Save.DocumentID

  'End Function

  Public Function GetStatement(PortfolioGuidString As String) As Byte()

    Dim DetailedStatement As Byte()
    Dim SummaryStatement As Byte()
    Dim StartDate As Date = Singular.Misc.Dates.DateMonthStart(Now)
    Dim EndDate As Date = Singular.Misc.Dates.DateMonthEnd(Now)

    Return Singular.Documents.Document.GetDocument(18).Document

    'Try
    '  Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    '  Dim Portfolio = CSLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioGuidString)

    '  With Portfolio
    '    Dim TaxFree = CSLib.CommonData.Lists.PortFolioTypeList.GetItem(Portfolio.PortfolioTypeID).TaxFree
    'DetailedStatement = CSLib.API.GlobalAPI.Statement.GetDetailedStatement(Investor.IDNo, TaxFree, StartDate, EndDate)

    '    ' TODO: Remove or create seperate method, using for testing...
    '    SummaryStatement = CSLib.API.GlobalAPI.Statement.GetSummaryStatement(Investor.IDNo, TaxFree, StartDate, EndDate)

    '  End With

    'Catch ex As Exception
    '  Throw New HttpResponseException(HttpStatusCode.Unauthorized)
    'End Try

    'Return DetailedStatement

  End Function


End Class
