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

  Public Shared mInvestorTypeID As Csla.PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorTypeID, "Title", 0)
  Public Shared mTitle As Csla.PropertyInfo(Of TitleType) = RegisterProperty(Of TitleType)(Function(c) c.Title, "Title", TitleType.Mr)
  Public Shared mFirstName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
  Public Shared mLastName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.LastName, "Last Name", "")
  Public Shared mIDNo As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID Number", "")
  Public Shared mCellNo As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellNo, "Cell Number", "")
  Public Shared mEmailAddress As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "EmailAddress", "")
  Public Shared mPassword As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Password, "Password", "")

  <DisplayName("Investor Type:"), Required(ErrorMessage:="Investor Type is Required"), Singular.DataAnnotations.DropDownWeb(GetType(CSLib.Maintenance.InvestorTypeList))> _
  Public Property InvestorTypeID As Integer

  <DisplayName("Title:"), Required(ErrorMessage:="Title is Required"), Singular.DataAnnotations.DropDownWeb(GetType(TitleType))> _
  Public Property Title As TitleType

  <DisplayName("First Name:"), Required(ErrorMessage:="First Name is Required")> _
  Public Property FirstName As String = ""

  <DisplayName("Last Name:"), Required(ErrorMessage:="Last Name is Required")> _
  Public Property LastName As String = ""

  <DisplayName("ID Number:"), Required(ErrorMessage:="ID number is Required")> _
  Public Property IDNo As String = ""

  <DisplayName("Cell Number:")> _
  Public Property CellNo As String = ""

  <DisplayName("Email Address:"), Required(ErrorMessage:="Email Address is Required")> _
  Public Property EmailAddress As String = ""

  <DisplayName("Password:"), Required(ErrorMessage:="Password is Required")> _
  Public Property Password As String = ""

#End Region

#Region " Methods "

  Public Shared ToStringMI As Csla.PropertyInfo(Of String) = RegisterReadOnlyProperty(Of String)(Function(c) c.ToString, Function(f) If(f.FirstName = "", "New User", f.FirstName))

  Public Overrides Function ToString() As String
    Return GetProperty(ToStringMI)
  End Function

#End Region
  
  Protected Overrides Sub HandleCommand(Command As String, Argument As Singular.Web.CommandArgs)
    'Implement Register Logic here.

    Select Case Command
      Case "Register"
        Dim UserList As CSLib.Security.UserList = CSLib.Security.UserList.NewUserList
        Dim User As CSLib.Security.User = UserList.AddNew 'CSLib.Security.User.NewUser

        With User
          .LoginName = Me.EmailAddress
          .FirstName = Me.FirstName
          .Surname = Me.LastName
          .EmailAddress = Me.EmailAddress
          .Password = Me.Password
        End With
        If Not UserList.IsValid Then
          AddMessage(Singular.Web.MessageType.Warning, "Register Error", User.GetErrorsAsString)
          Exit Sub
        End If
        UserList = UserList.Save()

        ''  No longer used, registration happens on the client website (API)
        'Dim InvestorList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.NewInvestorList
        'Dim Investor As CSLib.Investors.Investor = InvestorList.AddNew
        'With Investor
        '  .InvestorTypeID = Me.InvestorTypeID
        '  .FirstName = Me.FirstName
        '  .Surname = Me.LastName
        '  .IDNo = Me.IDNo
        '  .CellNo = Me.CellNo
        '  .EmailAddress = Me.EmailAddress
        '  .UserID = User.UserID
        'End With
        'InvestorList = InvestorList.Save()

    End Select

    'AddMessage(Singular.Web.MessageType.Warning, "Register", "Registration not yet supported.")

  End Sub

  Protected Overrides Sub Setup()
    MyBase.Setup()

    ValidationMode = Singular.Web.ValidationMode.OnLoad

  End Sub

End Class
