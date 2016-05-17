Imports System.Net
Imports System.Web.Http

Public Class MaintenanceDocumentController
	Inherits APIControllerBase(Of CSLib.Maintenance.MaintenanceDocument, CSLib.Maintenance.MaintenanceDocumentList, Api.Models.MaintenanceDocument)

	''' <summary>
	''' Returns Document  of a specific Type ID
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetMaintenanceDocumentList(MaintanaceDocumentTypeID As Integer) As Api.Models.MaintenanceDocument

		Dim MaintenanceDocumentList = CSLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList()
		Dim Doc = MaintenanceDocumentList.GetItemByMaintenanceDocumentTypeID(MaintanaceDocumentTypeID)

		If Doc Is Nothing Then
			Throw New HttpException(410, "Maintenance document not found for MaintenanceDocumentTypeID " & MaintanaceDocumentTypeID & ".")
		End If

		Return GetItem(Doc)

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


