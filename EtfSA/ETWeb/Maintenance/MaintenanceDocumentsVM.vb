Imports Csla.Properties
Public Class MaintenanceDocumentsVM
  Inherits Singular.Web.StatelessViewModel(Of MaintenanceDocumentsVM)
  'Inherits CSViewModel(Of MaintenanceDocumentsVM)






  Public Shared MaintenanceDocumentListProperty As Csla.PropertyInfo(Of ETLib.Maintenance.MaintenanceDocumentList) = RegisterProperty(Of ETLib.Maintenance.MaintenanceDocumentList)(Function(c) c.MaintenanceDocumentList)

  Public Property MaintenanceDocumentList As ETLib.Maintenance.MaintenanceDocumentList
    Get
      Return GetProperty(MaintenanceDocumentListProperty)
    End Get
    Set(value As ETLib.Maintenance.MaintenanceDocumentList)
      SetProperty(MaintenanceDocumentListProperty, value)
    End Set
  End Property


  Protected Overrides Sub Setup()
    MyBase.Setup()

    MaintenanceDocumentList = ETLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList()

  End Sub

  <Singular.Web.WebCallable>
  Public Shared Function SaveMaintenanceDocumentList(mMaintenanceDocumentList As ETLib.Maintenance.MaintenanceDocumentList) As Singular.Web.SaveResult
    mMaintenanceDocumentList.CheckAllRules()
    Return New Singular.Web.SaveResult(mMaintenanceDocumentList.TrySave())

  End Function


  <Singular.Web.WebCallable>
  Public Shared Function UnDoMaintenanceDocumentList(mMaintenanceDocumentList As ETLib.Maintenance.MaintenanceDocumentList) As Singular.Web.Result
    Return New Singular.Web.Result(Function()
                                     Return ETLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList()
                                   End Function)

  End Function
  'Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
  '  MyBase.HandleCommand(Command, CommandArgs)
  '  Select Case Command
  '    Case "GetDocument"
  '      Dim DocInfo = ETLib.CallCentre.Documents.RODocument.GetDocument(CommandArgs.ClientArgs)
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
