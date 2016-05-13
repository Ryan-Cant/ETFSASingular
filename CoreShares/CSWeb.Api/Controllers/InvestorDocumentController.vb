Imports System.Net
Imports System.Web.Http

Public Class InvestorDocumentController
  Inherits APIControllerBase(Of CSLib.Investors.InvestorDocument, CSLib.Investors.InvestorDocumentList, Api.Models.InvestorDocument)

    ''' <summary>
    ''' This method returns the Investor document based  on the guiString passed as a parameter
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
  Public Function GetInvestorDocument(ByVal guidString As String) As Api.Models.InvestorDocument

    Return GetItem(CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList(Guid.Parse(guidString)).FirstOrDefault)

  End Function


    ''' <summary>
    ''' Returns all Investor Documents
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
  Public Function GetInvestorDocumentList() As List(Of Api.Models.InvestorDocument)

    Return GetList(CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList())

  End Function

  'Public Function PostInvestorDocument(<FromBody()> ByVal Model As Api.Models.InvestorDocument) As APIResponse

  '  Return Post(Model)

  'End Function

End Class
