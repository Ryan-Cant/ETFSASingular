Imports System.Net
Imports System.Web.Http

Public Class DocumentTypeController
  Inherits APIControllerBase(Of ETLib.Maintenance.DocumentType, ETLib.Maintenance.DocumentTypeList, Api.Models.DocumentType)


  ''' <summary>
  ''' Returns all Document Types
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetDocumentTypeList() As List(Of Api.Models.DocumentType)

    Return GetList(ETLib.Maintenance.DocumentTypeList.GetDocumentTypeList())

  End Function


End Class
