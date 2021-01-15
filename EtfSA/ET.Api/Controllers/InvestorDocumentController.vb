Imports System.Net
Imports System.Web.Http

Public Class InvestorDocumentController
  Inherits APIControllerBase(Of ETLib.Investors.InvestorDocument, ETLib.Investors.InvestorDocumentList, Api.Models.InvestorDocument)

  ''' <summary>
  ''' This method returns the Investor document based  on the guiString passed as a parameter
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInvestorDocument(ByVal guidString As String) As Api.Models.InvestorDocument

    Return GetItem(ETLib.Investors.InvestorDocumentList.GetInvestorDocumentList(Guid.Parse(guidString)).FirstOrDefault)

  End Function


  ''' <summary>
  ''' Returns all Investor Documents
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInvestorDocumentList() As List(Of Api.Models.InvestorDocument)

    Return GetList(ETLib.Investors.InvestorDocumentList.GetInvestorDocumentList())

  End Function


End Class
