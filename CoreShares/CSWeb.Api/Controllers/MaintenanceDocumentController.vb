Imports System.Net
Imports System.Web.Http

Public Class MaintenanceDocumentController
	Inherits APIControllerBase(Of CSLib.Maintenance.MaintenanceDocument, CSLib.Maintenance.MaintenanceDocumentList, Api.Models.MaintenanceDocument)

	''' <summary>
	''' Returns Document  of a specific Type ID
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetMaintenanceDocument(MaintanaceDocumentTypeID As Integer) As Api.Models.MaintenanceDocument

		Return GetItem(CSLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList(MaintanaceDocumentTypeID).FirstOrDefault)
	
	End Function


	''' <summary>
	''' Returns Document  of a specific Type ID
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetMaintenanceDocumentList() As List(Of Api.Models.MaintenanceDocument)

		Return GetList(CSLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList())

	End Function

End Class


