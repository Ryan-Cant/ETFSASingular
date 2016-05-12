Imports System.Net
Imports System.Web.Http

Public Class MaintenanceDocumentController
  Inherits APIReadOnlyControllerBase(Of CSLib.Maintenance.ROMaintenanceDocument, CSLib.Maintenance.ROMaintenanceDocumentList, Api.Models.MaintenanceDocument)

  'Public Function GetMaintenanceDocumentList() As List(Of Api.Models.MaintenanceDocument)

  '  Return GetList(CSLib.Maintenance.ROMaintenanceDocumentList.GetROMaintenanceDocumentList())

  'End Function

End Class
