Imports System.Net
Imports System.Web.Http

Public Class DocumentTypeController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.DocumentType, CSLib.Maintenance.DocumentTypeList, Api.Models.DocumentType)

  Public Function GetDocumentTypeList() As List(Of Api.Models.DocumentType)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.DocumentTypeList

    Return CSLib.Maintenance.DocumentTypeList.GetDocumentTypeList()

  End Function

End Class
