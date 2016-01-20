Imports System.Net
Imports System.Web.Http

Public Class InvestorDocumentController
  Inherits APIControllerBase(Of CSLib.Investors.InvestorDocument, CSLib.Investors.InvestorDocumentList, Api.Models.InvestorDocument)

  Public Function GetInvestorDocument(ByVal guidString As String) As Api.Models.InvestorDocument

    Return GetItem(guidString)

  End Function

  Public Function GetInvestorDocumentList() As List(Of Api.Models.InvestorDocument)

    Return GetList()

  End Function

  Public Function PostInvestorDocument(<FromBody()> ByVal Model As Api.Models.InvestorDocument) As APIResponse

    Return Post(Model)

  End Function

  Public Function PutInvestorDocument(ByVal guidString As String, <FromBody()> ByVal Model As Api.Models.InvestorDocument) As APIResponse

    Return Put(guidString, Model)

  End Function

  Public Sub DeleteInvestorDocument(ByVal guidString As String)

    Delete(guidString)

  End Sub

  Protected Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.InvestorDocumentList

    Return CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList(guid)

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Investors.InvestorDocumentList

    Return CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList()

  End Function

  Protected Overrides Function GetItemFromObjectList(ByRef List As CSLib.Investors.InvestorDocumentList, guid As Guid) As CSLib.Investors.InvestorDocument

    Return CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList().GetItem(guid)

  End Function
End Class
