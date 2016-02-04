Imports System.Net
Imports System.Web.Http

Public Class InvestorDocumentController
  Inherits APIControllerBase(Of CSLib.Investors.InvestorDocument, CSLib.Investors.InvestorDocumentList, Api.Models.InvestorDocument)

  Public Function GetInvestorDocument(ByVal guidString As String) As Api.Models.InvestorDocument

    Return GetItem(CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList(Guid.Parse(guidString)).GetItem(Guid.Parse(guidString)))

  End Function

  Public Function GetInvestorDocumentList() As List(Of Api.Models.InvestorDocument)

    Return GetList(CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList())

  End Function

  Public Function PostInvestorDocument(<FromBody()> ByVal Model As Api.Models.InvestorDocument) As APIResponse

    Return Post(Model)

  End Function


  'Protected Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.InvestorDocument

  '  Dim invDocList As CSLib.Investors.InvestorDocumentList = CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList(guid)
  '  Dim invDoc As CSLib.Investors.InvestorDocument = Nothing
  '  If invDocList.Count > 0 Then
  '    invDoc = invDocList(0)
  '  End If
  '  Return invDoc

  'End Function

  'Protected Overrides Function GetListFromBusinessObject() As CSLib.Investors.InvestorDocumentList

  '  Return CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList()

  'End Function

  'Protected Overrides Function GetItemFromObjectList(ByRef List As CSLib.Investors.InvestorDocumentList, guid As Guid) As CSLib.Investors.InvestorDocument

  '  Return CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList().GetItem(guid)

  'End Function
End Class
