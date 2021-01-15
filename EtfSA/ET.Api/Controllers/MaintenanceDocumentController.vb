Imports System.Net
Imports System.Web.Http

Public Class MaintenanceDocumentController
  Inherits APIControllerBase(Of ETLib.Maintenance.MaintenanceDocument, ETLib.Maintenance.MaintenanceDocumentList, Api.Models.MaintenanceDocument)


  ''' <summary>
  ''' Returns a list of Maintenance documents.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <AllowAnonymous>
  Public Function GetMaintenanceDocumentList() As List(Of Api.Models.MaintenanceDocument)

    Return GetList(ETLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList())

  End Function

End Class


