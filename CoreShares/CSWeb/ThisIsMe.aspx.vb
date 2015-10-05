Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class ThisIsMe
  Inherits CSPageBase(Of ThisIsMeVM)

End Class

Public Class ThisIsMeVM
  Inherits CSViewModel(Of ThisIsMeVM)

#Region " Properties "

  Public Shared mInvestorTypeID As Csla.PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorTypeID, "Title", 0)
  Public Shared mFirstName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
  Public Shared mLastName As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.LastName, "Last Name", "")
  Public Shared mIDNo As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID Number", "")
  Public Shared mCellNo As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellNo, "Cell Number", "")
  Public Shared mEmailAddress As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "EmailAddress", "")
  Public Shared mPassword As Csla.PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Password, "Password", "")

  <DisplayName("Investor Type:"), Required(ErrorMessage:="Investor Type is Required"), Singular.DataAnnotations.DropDownWeb(GetType(CSLib.Maintenance.InvestorTypeList))> _
  Public Property InvestorTypeID As Integer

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

  Protected Overrides Sub HandleCommand(Command As String, CommandArgs As Singular.Web.CommandArgs)
    MyBase.HandleCommand(Command, CommandArgs)

    Select Command
      Case "Find"
        Dim x = CSLib.CommonData.Lists.ThisIsMe
        Debug.Write(x.IDCheck(Me.IDNo))

    End Select

  End Sub


End Class