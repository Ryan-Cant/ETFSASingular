Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Csla

Public Class CommunicationTypesVM
  Inherits ETViewModel(Of CommunicationTypesVM)


#Region "Properties"


  Public Shared CommunicationTypeListProperty As PropertyInfo(Of ETLib.Maintenance.CommunicationTypeList) = RegisterProperty(Of ETLib.Maintenance.CommunicationTypeList)(Function(c) c.CommunicationTypeList)

  Public Property CommunicationTypeList() As ETLib.Maintenance.CommunicationTypeList
    Get
      Return GetProperty(CommunicationTypeListProperty)
    End Get
    Set(value As ETLib.Maintenance.CommunicationTypeList)
      SetProperty(CommunicationTypeListProperty, value)
    End Set
  End Property

#End Region



  Protected Overrides Sub Setup()
    MyBase.Setup()
    CommunicationTypeList = ETLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList
  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      Case "Save"
        'Dim mCommunicationTypeList As New ETLib.Maintenance.CommunicationTypeList
        If CommunicationTypeList Is Nothing Then
          CommunicationTypeList = ETLib.Maintenance.CommunicationTypeList.NewCommunicationTypeList
        End If
        With TrySave(CommunicationTypeList, True, True)
          If .Success Then
            'mCommunicationTypeList = CType(.SavedObject, ETLib.Maintenance.CommunicationTypeList)
            LoadProperty(CommunicationTypeListProperty, ETLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList)
          End If
        End With

      Case "Undo"
        LoadProperty(CommunicationTypeListProperty, ETLib.Maintenance.CommunicationTypeList.GetCommunicationTypeList)

    End Select

  End Sub

End Class
