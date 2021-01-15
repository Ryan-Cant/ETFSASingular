Imports System.Net
Imports System.Web.Http

Public Class MaintenanceDocTypeController
  Inherits APIControllerBase(Of ETLib.Maintenance.MaintenanceDocType, ETLib.Maintenance.MaintenanceDocTypeList, Api.Models.MaintenanceDocType)


  ''' <summary>
  ''' Returns all the Maintenance Document Types
  ''' <returns></returns>
  ''' <remarks></remarks>
  ''' </summary>
  <AllowAnonymous>
  Public Function GetMaintenanceDocumentTypeList() As List(Of Api.Models.MaintenanceDocType)

    Return GetList(ETLib.Maintenance.MaintenanceDocTypeList.GetMaintenanceDocTypeList())

  End Function

	
End Class