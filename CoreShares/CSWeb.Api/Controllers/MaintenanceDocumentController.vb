Imports System.Net
Imports System.Web.Http

Public Class MaintenanceDocumentController
	Inherits APIControllerBase(Of CSLib.Maintenance.MaintenanceDocument, CSLib.Maintenance.MaintenanceDocumentList, Api.Models.MaintenanceDocument)


	''' <summary>
  ''' Returns a list of Maintenance documents.
	''' </summary>
	''' <returns></returns>
  ''' <remarks></remarks>
  <AllowAnonymous>
  Public Function GetMaintenanceDocumentList() As List(Of Api.Models.MaintenanceDocument)

    Return GetList(CSLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList())

  End Function

End Class


