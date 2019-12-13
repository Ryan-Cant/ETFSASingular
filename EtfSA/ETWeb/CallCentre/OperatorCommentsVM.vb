Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class OperatorCommentsVM
  Inherits ETViewModel(Of OperatorCommentsVM)


#Region "Properties"

  Public Shared Property UserCommentListProperty As Csla.PropertyInfo(Of ETLib.CallCentre.UserCommentList) =
    RegisterProperty(Of ETLib.CallCentre.UserCommentList)(Function(c) c.UserCommentList)

  Public Property UserCommentList As ETLib.CallCentre.UserCommentList
    Get
      Return GetProperty(UserCommentListProperty)
    End Get
    Set(value As ETLib.CallCentre.UserCommentList)
      LoadProperty(UserCommentListProperty, value)
    End Set
  End Property


#End Region

  Protected Overrides Sub Setup()
    MyBase.Setup()
    UserCommentList = ETLib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today)

  End Sub

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Case Command

      Case "Save"

        Dim mUserCommentList As New ETLib.CallCentre.UserCommentList
        With TrySave(UserCommentList, True, True)
          If .Success Then
            mUserCommentList = CType(.SavedObject, ETLib.CallCentre.UserCommentList)
            LoadProperty(UserCommentListProperty, ETLib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today))
          End If

        End With

      Case "Undo"
        LoadProperty(UserCommentListProperty, ETLib.CallCentre.UserCommentList.GetUserCommentList(Singular.Security.CurrentIdentity.UserID, Date.Today))

    End Select
  End Sub


End Class
