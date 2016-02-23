Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Csla.Core
Imports System.Data.SqlClient

Namespace Security

  <Serializable()> _
  Public Class ChangePassword
    Inherits CSBusinessBase(Of ChangePassword)

    Public Shared OldPasswordProperty As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.OldPassword)
    Public Shared NewPasswordProperty As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.NewPassword)
    'Public Shared ConfirmPasswordProperty As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ConfirmPassword)

      <Required(ErrorMessage:="Old Password Required"), System.ComponentModel.PasswordPropertyText()>
      Public Property OldPassword As String
        Get
          Return GetProperty(OldPasswordProperty)
        End Get
        Set(value As String)
          SetProperty(OldPasswordProperty, value)
        End Set
      End Property

    <System.ComponentModel.PasswordPropertyText(), StringLength(100, MinimumLength:=1, ErrorMessage:="New Password must be between 1 and 100 characters.")>
    Public Property NewPassword As String
      Get
        Return GetProperty(NewPasswordProperty)
      End Get
      Set(value As String)
        SetProperty(NewPasswordProperty, value)
      End Set
    End Property

    '<Required(ErrorMessage:="Confirm Password Required"), System.ComponentModel.PasswordPropertyText()>
    'Public Property ConfirmPassword As String
    '  Get
    '    Return GetProperty(ConfirmPasswordProperty)
    '  End Get
    '  Set(value As String)
    '    SetProperty(ConfirmPasswordProperty, value)
    '  End Set
    'End Property

      Public Shared ToStringMI As Csla.PropertyInfo(Of String) = RegisterReadOnlyProperty(Of String)(Function(c) c.ToString, Function(f) "Change Password")

      Public Overrides Function ToString() As String
        Return GetProperty(Of String)(ToStringMI)
      End Function

    Public Function SaveNewPassword() As String


      ' Returns an emptry string on Success

      ' Dim pc As New Singular.Misc.Password.PasswordChecker(8, 1, 1, 1, 0, 1)
      Dim pc As New Singular.Misc.Password.PasswordChecker(1, 0, 0, 0, 0, 0)
      If pc.CheckPassword(NewPassword) Then

        Dim cProc2 As Singular.CommandProc = Nothing
        Dim cProc As New Singular.CommandProc("CmdProcs.cmdChangePassword", _
                                           New String() {"@UserID", "@OldPassword", "@NewPassword"}, _
                                           New Object() {CSLib.Security.CSWebSecurity.CurrentIdentity.UserID,
                                                         OldPassword,
                                                         NewPassword})
        cProc.CommandType = CommandType.StoredProcedure
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
        cProc2 = cProc.Execute()

        If cProc2.DataRow(0) = 0 Then
          Return "The password you entered doesn't match your current password."
        Else
          ' Success
          Return ""
        End If

      Else
        Return pc.ErrorMessage
      End If

      Return "Validation failed"


    End Function

      Protected Overrides Sub AddBusinessRules()
        MyBase.AddBusinessRules()


      'AddWebRule(ConfirmPasswordProperty,
      '            Function(c) c.NewPassword <> c.ConfirmPassword,
      '            Function(c) "Confirmed Password does not match new Password")

        AddWebRule(NewPasswordProperty,
                    Function(c) c.NewPassword <> "" AndAlso c.NewPassword = c.OldPassword,
                    Function(c) "New Password cannot be same as Old Password")

      End Sub


    End Class
End Namespace


