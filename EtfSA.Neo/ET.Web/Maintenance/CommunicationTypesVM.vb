Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Csla

Public Class CommunicationTypesVM
  Inherits ETViewModel(Of CommunicationTypesVM)


#Region "Properties"


  Public Shared CommunicationTypeListProperty As PropertyInfo(Of ET.Lib.Maintenance.CommunicationTypeList) = RegisterProperty(Of ET.Lib.Maintenance.CommunicationTypeList)(Function(c) c.CommunicationTypeList)

  Public Property CommunicationTypeList() As ET.Lib.Maintenance.CommunicationTypeList
    Get
      Return GetProperty(CommunicationTypeListProperty)
    End Get
    Set(value As ET.Lib.Maintenance.CommunicationTypeList)
      SetProperty(CommunicationTypeListProperty, value)
    End Set
  End Property

#End Region



  Protected Overrides Sub Setup()
    MyBase.Setup()
    CommunicationTypeList = ET.Lib.Maintenance.CommunicationTypeList.GetCommunicationTypeList
  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command
      Case "Save"
        'Dim mCommunicationTypeList As New ET.Lib.Maintenance.CommunicationTypeList
        If CommunicationTypeList Is Nothing Then
          CommunicationTypeList = ET.Lib.Maintenance.CommunicationTypeList.NewCommunicationTypeList
        End If
        With TrySave(CommunicationTypeList, True, True)
          If .Success Then
            'mCommunicationTypeList = CType(.SavedObject, ET.Lib.Maintenance.CommunicationTypeList)
            LoadProperty(CommunicationTypeListProperty, ET.Lib.Maintenance.CommunicationTypeList.GetCommunicationTypeList)
          End If
        End With

      Case "Undo"
        LoadProperty(CommunicationTypeListProperty, ET.Lib.Maintenance.CommunicationTypeList.GetCommunicationTypeList)

    End Select

  End Sub

End Class
