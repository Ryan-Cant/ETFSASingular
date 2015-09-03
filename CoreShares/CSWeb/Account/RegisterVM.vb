Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class RegisterVM
  Inherits CSViewModel(Of RegisterVM)

  Public Enum TitleType
    Mr = 1
    Mrs = 2
    Miss = 3
  End Enum

#Region " Properties "

  Public Shared mTitle As Csla.PropertyInfo(Of TitleType) = RegisterProperty(Of TitleType)(Function(c) c.Title, "Title", TitleType.Mr)
  Public Shared mFirstName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
  Public Shared mLastName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.LastName, "Last Name", "")
  Public Shared mEmailAddress As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "EmailAddress", "")

  <DisplayName("Title:"), Required(ErrorMessage:="Title is Required"), Singular.DataAnnotations.DropDownWeb(GetType(TitleType))> _
  Public Property Title As TitleType

  <DisplayName("First Name:"), Required(ErrorMessage:="First Name is Required")> _
  Public Property FirstName As String = ""

  <DisplayName("Last Name:"), Required(ErrorMessage:="Last Name is Required")> _
  Public Property LastName As String = ""

  <DisplayName("Email Address:"), Required(ErrorMessage:="Email Address is Required")> _
  Public Property EmailAddress As String = ""

#End Region

#Region " Methods "

  Public Shared ToStringMI As Csla.PropertyInfo(Of String) = RegisterReadOnlyProperty(Of String)(Function(c) c.ToString, Function(f) If(f.FirstName = "", "New User", f.FirstName))

  Public Overrides Function ToString() As String
    Return GetProperty(ToStringMI)
  End Function

#End Region
  
  Protected Overrides Sub HandleCommand(Command As String, Argument As Singular.Web.CommandArgs)
    'Implement Register Logic here.
    AddMessage(Singular.Web.MessageType.Warning, "Register", "Registration not yet supported.")

  End Sub

End Class
