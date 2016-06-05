Imports System.Net
Imports System.Web.Http
Imports System.Net.Http

Public Class StatementController
  Inherits ApiController


	''' <summary>
  ''' Requests a statement from Global and returns the Statement as a Byte Array.
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Function RequestStatement(<FromBody()> ByVal Model As Api.Models.GetStatement) As System.Net.Http.HttpResponseMessage 'Singular.Documents.Document

    ' --------------For testing --------------------------
    'CSLib.Integration.InvestorIntegration.GenerateStatementEmails()
    ' --------------For testing --------------------------
    Dim DetailedStatement As Singular.Documents.Document

    Try
      Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
      DetailedStatement = CSLib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, Model.PortfolioTypeID, Model.StartDate, Model.EndDate)
    Catch ex As Exception
      'Throw New HttpException(500, "Internal Server error: " + ex.Message)
      Throw New HttpException(HttpStatusCode.InternalServerError, "Statement not Found")
      'Throw New HttpResponseException(HttpStatusCode.InternalServerError)
    End Try

    Return Request.CreateResponse(HttpStatusCode.OK, DetailedStatement, New FileMediaFormatter())

  End Function


	''' <summary>
  ''' Requests a Tax Certificate from Global and returns as a Byte Array.
  ''' Currently not Functioning as there is no functionality for this at Global.
  ''' A notification should be displayed to the user to contact the call centre.
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Function RequestTaxCertificate(<FromBody()> ByVal Model As Api.Models.GetStatement) As System.Net.Http.HttpResponseMessage 'Singular.Documents.Document

    ' --------------For testing --------------------------
    'CSLib.Integration.InvestorIntegration.GenerateStatementEmails()
    ' --------------For testing --------------------------
    'Dim DetailedStatement As Singular.Documents.Document
    Dim DetailedStatement = Singular.Documents.Document.NewDocument

    ''DetailedStatement = Singular.Documents.Document.GetDocument(21)

    'Try
    '  Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    '  DetailedStatement = CSLib.Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, Model.PortfolioGuid.ToString, Model.StartDate, Model.EndDate)
    'Catch ex As Exception
    '  'Throw New HttpException(500, "Internal Server error: " + ex.Message)
    '  Throw New HttpException(HttpStatusCode.InternalServerError, "Statement not Found")
    '  'Throw New HttpResponseException(HttpStatusCode.InternalServerError)
    'End Try

    Return Request.CreateResponse(HttpStatusCode.OK, DetailedStatement, New FileMediaFormatter())
    'Return DetailedStatement

  End Function



End Class
