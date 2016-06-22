' Generated 28 Jul 2014 13:49 - Singular Systems Object Generator Version 2.1.661
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre.Documents

  Public Enum AuthTypes
    Authorised = 1
    Rejected = 2
  End Enum

  Public Class Authorisable(Of C As SingularBusinessBase(Of C))
    Inherits SingularBusinessBase(Of C)

    <Singular.DataAnnotations.DropDownWeb(GetType(AuthTypes))>
    Public Property AuthType As Integer

    Public Property Done As Integer = 0 '0=No, 1=Busy, 2=Yes

    <Display(name:="Document Rejection Reason"), Singular.DataAnnotations.DropDownWeb(GetType(CSLib.Maintenance.RODocumentRejectionReasonList), AutosetProperties:={"RejectReason"}, AutoSetFromProperties:={"DocumentRejectionReason"})>
    Public Property DocumentRejectionReasonID As Integer

    Public Property RejectReason As String

  End Class


  <Serializable()> _
  Public Class ROBankDetail
    Inherits Authorisable(Of ROBankDetail)

#Region "  Properties and Methods  "

#Region "  Properties  "

    Public Shared EmployeeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.EmployeeID, "ID")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property EmployeeID() As Integer?
      Get
        Return GetProperty(EmployeeIDProperty)
      End Get
    End Property

    Public Shared EmployeeNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmployeeName, "Employee Name")
    ''' <summary>
    ''' Gets the Employee Name value
    ''' </summary>
    <Display(Name:="Employee Name", Description:="")>
    Public ReadOnly Property EmployeeName() As String
      Get
        Return GetProperty(EmployeeNameProperty)
      End Get
    End Property

    Public Shared IDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID No")
    ''' <summary>
    ''' Gets the ID No value
    ''' </summary>
    <Display(Name:="ID No", Description:="")>
    Public ReadOnly Property IDNo() As String
      Get
        Return GetProperty(IDNoProperty)
      End Get
    End Property

    Public Shared CellPhoneProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellPhone, "Cell Phone")
    ''' <summary>
    ''' Gets the Cell Phone value
    ''' </summary>
    <Display(Name:="Cell Phone", Description:="")>
    Public ReadOnly Property CellPhone() As String
      Get
        Return GetProperty(CellPhoneProperty)
      End Get
    End Property

    Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address")
    ''' <summary>
    ''' Gets the Email Address value
    ''' </summary>
    <Display(Name:="Email Address", Description:="")>
    Public ReadOnly Property EmailAddress() As String
      Get
        Return GetProperty(EmailAddressProperty)
      End Get
    End Property

    Public Shared BankNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BankName, "Bank Name")
    ''' <summary>
    ''' Gets the Bank Name value
    ''' </summary>
    <Display(Name:="Bank Name", Description:="")>
    Public ReadOnly Property BankName() As String
      Get
        Return GetProperty(BankNameProperty)
      End Get
    End Property

    Public Shared BranchCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BranchCode, "Branch Code")
    ''' <summary>
    ''' Gets the Branch Code value
    ''' </summary>
    <Display(Name:="Branch Code", Description:="")>
    Public ReadOnly Property BranchCode() As String
      Get
        Return GetProperty(BranchCodeProperty)
      End Get
    End Property

    Public Shared AccNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccNo, "Acc No")
    ''' <summary>
    ''' Gets the Acc No value
    ''' </summary>
    <Display(Name:="Acc No", Description:="")>
    Public ReadOnly Property AccNo() As String
      Get
        Return GetProperty(AccNoProperty)
      End Get
    End Property

    Public Shared DocumentNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentName, "Document Name")
    ''' <summary>
    ''' Gets the Document Name value
    ''' </summary>
    <Display(Name:="Document Name", Description:="")>
    Public ReadOnly Property DocumentName() As String
      Get
        Return GetProperty(DocumentNameProperty)
      End Get
    End Property

    Public Shared DocumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.DocumentID, "Document", Nothing)
    ''' <summary>
    ''' Gets the Document value
    ''' </summary>
    <Display(Name:="Document", Description:="")>
    Public ReadOnly Property DocumentID() As Integer?
      Get
        Return GetProperty(DocumentIDProperty)
      End Get
    End Property

    Public Shared EmployeeBEEDocumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.EmployeeBEEDocumentID, "Employee BEE Document", Nothing)
    ''' <summary>
    ''' Gets the Employee BEE Document value
    ''' </summary>
    <Display(Name:="Employee BEE Document", Description:="")>
    Public ReadOnly Property EmployeeBEEDocumentID() As Integer?
      Get
        Return GetProperty(EmployeeBEEDocumentIDProperty)
      End Get
    End Property

#End Region

#Region "  Methods  "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(EmployeeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.EmployeeName

    End Function

#End Region

#End Region

#Region "  Data Access & Factory Methods  "

#Region "  Silverlight  "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region "  .Net Data Access  "

    Friend Shared Function GetROBankDetail(dr As SafeDataReader) As ROBankDetail

      Dim r As New ROBankDetail()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(EmployeeIDProperty, .GetInt32(0))
        LoadProperty(EmployeeNameProperty, .GetString(1))
        LoadProperty(IDNoProperty, .GetString(2))
        LoadProperty(CellPhoneProperty, .GetString(3))
        LoadProperty(EmailAddressProperty, .GetString(4))
        LoadProperty(BankNameProperty, .GetString(5))
        LoadProperty(BranchCodeProperty, .GetString(6))
        LoadProperty(AccNoProperty, .GetString(7))
        LoadProperty(DocumentNameProperty, .GetString(8))
        LoadProperty(DocumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(9)))
        LoadProperty(EmployeeBEEDocumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(10)))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace