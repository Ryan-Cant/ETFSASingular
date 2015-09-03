Imports System.ComponentModel.DataAnnotations

Public Class ChangePasswordVM
  Inherits CSViewModel(Of ChangePasswordVM)

  Public Shared OldPasswordProperty As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.OldPassword)
  Public Shared NewPasswordProperty As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.NewPassword)
  Public Shared ConfirmPasswordProperty As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ConfirmPassword)

  <Required(ErrorMessage:="Old Password Required"), System.ComponentModel.PasswordPropertyText()>
  Public Property OldPassword As String
    Get
      Return GetProperty(OldPasswordProperty)
    End Get
    Set(value As String)
      SetProperty(OldPasswordProperty, value)
    End Set
  End Property

  <System.ComponentModel.PasswordPropertyText(), StringLength(100, MinimumLength:=8, ErrorMessage:="New Password must be between 8 and 100 characters.")>
  Public Property NewPassword As String
    Get
      Return GetProperty(NewPasswordProperty)
    End Get
    Set(value As String)
      SetProperty(NewPasswordProperty, value)
    End Set
  End Property

  <Required(ErrorMessage:="Confirm Password Required"), System.ComponentModel.PasswordPropertyText()>
  Public Property ConfirmPassword As String
    Get
      Return GetProperty(ConfirmPasswordProperty)
    End Get
    Set(value As String)
      SetProperty(ConfirmPasswordProperty, value)
    End Set
  End Property

  Public Shared ToStringMI As Csla.PropertyInfo(Of String) = RegisterReadOnlyProperty(Of String)(Function(c) c.ToString, Function(f) "Change Password")

  Public Overrides Function ToString() As String
    Return GetProperty(Of String)(ToStringMI)
  End Function

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    If IsValid AndAlso Command = "Save" Then

      Dim pc As New Singular.Misc.Password.PasswordChecker(8, 1, 1, 1, 0, 1)
      If pc.CheckPassword(NewPassword) Then

        Dim cProc2 As Singular.CommandProc = Nothing
        Dim cProc As New Singular.CommandProc("CmdProcs.cmdChangePassword", _
                                           New String() {"@UserID", "@OldPassword", "@NewPassword"}, _
                                           New Object() {Singular.Settings.CurrentUserID,
                                                         OldPassword,
                                                         NewPassword})
        cProc.CommandType = CommandType.StoredProcedure
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
        cProc2 = cProc.Execute()

        If cProc2.DataRow(0) = 0 Then
          AddMessage(Singular.Web.MessageType.Warning, "Change Password", "The password you entered doesn't match your current password.")
        Else
          AddMessage(Singular.Web.MessageType.Success, "Change Password", "Change Password Success.")
        End If

      Else
        AddMessage(Singular.Web.MessageType.Warning, "Change Password", pc.ErrorMessage)
      End If
    Else
      AddMessage(Singular.Web.MessageType.Validation, "Change Password", "Validation failed")
    End If

  End Sub

  Protected Overrides Sub AddBusinessRules()
    MyBase.AddBusinessRules()

    AddWebRule(ConfirmPasswordProperty,
                Function(c) c.NewPassword <> c.ConfirmPassword,
                Function(c) "Confirmed Password does not match new Password")

    AddWebRule(NewPasswordProperty,
                Function(c) c.NewPassword <> "" AndAlso c.NewPassword = c.OldPassword,
                Function(c) "New Password cannot be same as Old Password")

  End Sub

End Class
