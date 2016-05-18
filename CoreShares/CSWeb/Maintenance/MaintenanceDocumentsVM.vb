Imports Csla.Properties
Public Class MaintenanceDocumentsVM
  Inherits Singular.Web.StatelessViewModel(Of MaintenanceDocumentsVM)
  'Inherits CSViewModel(Of MaintenanceDocumentsVM)






  Public Shared MaintenanceDocumentListProperty As Csla.PropertyInfo(Of CSLib.Maintenance.MaintenanceDocumentList) = RegisterProperty(Of CSLib.Maintenance.MaintenanceDocumentList)(Function(c) c.MaintenanceDocumentList)

  Public Property MaintenanceDocumentList As CSLib.Maintenance.MaintenanceDocumentList
    Get
      Return GetProperty(MaintenanceDocumentListProperty)
    End Get
    Set(value As CSLib.Maintenance.MaintenanceDocumentList)
      SetProperty(MaintenanceDocumentListProperty, value)
    End Set
  End Property


  Protected Overrides Sub Setup()
    MyBase.Setup()

    MaintenanceDocumentList = CSLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList()

  End Sub

  <Singular.Web.WebCallable>
  Public Shared Function SaveMaintenanceDocumentList(mMaintenanceDocumentList As CSLib.Maintenance.MaintenanceDocumentList) As Singular.Web.SaveResult
    mMaintenanceDocumentList.CheckAllRules()
    Return New Singular.Web.SaveResult(mMaintenanceDocumentList.TrySave())

  End Function


  <Singular.Web.WebCallable>
  Public Shared Function UnDoMaintenanceDocumentList(mMaintenanceDocumentList As CSLib.Maintenance.MaintenanceDocumentList) As Singular.Web.Result
    Return New Singular.Web.Result(Function()
                                     Return CSLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList()
                                   End Function)

  End Function
  'Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
  '  MyBase.HandleCommand(Command, CommandArgs)
  '  Select Case Command
  '    Case "GetDocument"
  '      Dim DocInfo = CSLib.CallCentre.Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
  '      SendFile(DocInfo(0), DocInfo(1), True)
  '    Case "Save"
  '      With TrySave(MaintenanceDocumentList, True, True)
  '        If .Success Then
  '          LoadProperty(MaintenanceDocumentListProperty, .SavedObject)
  '          AddMessage(Singular.Web.MessageType.Success, "Save", "Client saved successfully")
  '        End If
  '      End With

  '  End Select
  'End Sub
End Class
