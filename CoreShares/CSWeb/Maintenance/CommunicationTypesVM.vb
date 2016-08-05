Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Csla

Public Class CommunicationTypesVM
  Inherits CSViewModel(Of CommunicationTypesVM)


#Region "Properties"


  Public Shared CommunicationTypeListProperty As PropertyInfo(Of CSLib.Maintenance.CommunicationTypeList) = RegisterProperty(Of CSLib.Maintenance.CommunicationTypeList)(Function(c) c.CommunicationTypeList)

  Public Property CommunicationTypeList() As CSLib.Maintenance.CommunicationTypeList
    Get
      Return GetProperty(CommunicationTypeListProperty)
    End Get
    Set(value As CSLib.Maintenance.CommunicationTypeList)
      SetProperty(CommunicationTypeListProperty, value)
    End Set
  End Property

#End Region



  Protected Overrides Sub Setup()
    MyBase.Setup()
    CommunicationTypeList = CSLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList
  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      Case "Save"
        'Dim mCommunicationTypeList As New CSLib.Maintenance.CommunicationTypeList
        If CommunicationTypeList Is Nothing Then
          CommunicationTypeList = CSLib.Maintenance.CommunicationTypeList.NewCommunicationTypeList
        End If
        With TrySave(CommunicationTypeList, True, True)
          If .Success Then
            'mCommunicationTypeList = CType(.SavedObject, CSLib.Maintenance.CommunicationTypeList)
            LoadProperty(CommunicationTypeListProperty, CSLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList)
          End If
        End With

      Case "Undo"
        LoadProperty(CommunicationTypeListProperty, CSLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList)

    End Select

  End Sub

End Class
