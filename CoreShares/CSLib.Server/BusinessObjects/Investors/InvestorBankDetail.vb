' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class InvestorBankDetail
    Inherits SingularBusinessBase(Of InvestorBankDetail)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorBankDetailIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorBankDetailID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property InvestorBankDetailID() As Integer
      Get
        Return GetProperty(InvestorBankDetailIDProperty)
      End Get
    End Property

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "Investor", 0)
    ''' <summary>
    ''' Gets and sets the Investor value
    ''' </summary>
    <Display(Name:="Investor", Description:=""),
    Required(ErrorMessage:="Investor required")>
  Public Property InvestorID() As Integer?
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InvestorIDProperty, Value)
      End Set
    End Property

    Public Shared BankIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.BankID, "Bank", 0)
    ''' <summary>
    ''' Gets and sets the Bank value
    ''' </summary>
    <Display(Name:="Bank", Description:=""),
    Required(ErrorMessage:="Bank required")>
  Public Property BankID() As Integer?
      Get
        Return GetProperty(BankIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(BankIDProperty, Value)
      End Set
    End Property

    Public Shared AccountNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountNo, "Account No", "")
    ''' <summary>
    ''' Gets and sets the Account No value
    ''' </summary>
    <Display(Name:="Account No", Description:=""),
    StringLength(30, ErrorMessage:="Account No cannot be more than 30 characters")>
  Public Property AccountNo() As String
      Get
        Return GetProperty(AccountNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AccountNoProperty, Value)
      End Set
    End Property

    Public Shared BankAccountTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.BankAccountTypeID, "Bank Account Type", 0)
    ''' <summary>
    ''' Gets and sets the Bank Account Type value
    ''' </summary>
    <Display(Name:="Bank Account Type", Description:=""),
    Required(ErrorMessage:="Bank Account Type required")>
  Public Property BankAccountTypeID() As Integer?
      Get
        Return GetProperty(BankAccountTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(BankAccountTypeIDProperty, Value)
      End Set
    End Property

    Public Shared BranchCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BranchCode, "Branch Code", "")
    ''' <summary>
    ''' Gets and sets the Branch Code value
    ''' </summary>
    <Display(Name:="Branch Code", Description:=""),
    StringLength(30, ErrorMessage:="Branch Code cannot be more than 30 characters")>
  Public Property BranchCode() As String
      Get
        Return GetProperty(BranchCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BranchCodeProperty, Value)
      End Set
    End Property

    Public Shared BranchNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BranchName, "Branch Name", "")
    ''' <summary>
    ''' Gets and sets the Branch Name value
    ''' </summary>
    <Display(Name:="Branch Name", Description:=""),
    StringLength(100, ErrorMessage:="Branch Name cannot be more than 100 characters")>
  Public Property BranchName() As String
      Get
        Return GetProperty(BranchNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BranchNameProperty, Value)
      End Set
    End Property

    Public Shared AccountNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountName, "Account Name", "")
    ''' <summary>
    ''' Gets and sets the Account Name value
    ''' </summary>
    <Display(Name:="Account Name", Description:=""),
    StringLength(100, ErrorMessage:="Account Name cannot be more than 100 characters")>
  Public Property AccountName() As String
      Get
        Return GetProperty(AccountNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AccountNameProperty, Value)
      End Set
    End Property

    Public Shared BankDetailAuthorisedDateProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.BankDetailAuthorisedDate, "Bank Detail Authorised Date")
    ''' <summary>
    ''' Gets and sets the Bank Detail Authorised Date value
    ''' </summary>
    <Display(Name:="Bank Detail Authorised Date", Description:="")>
  Public Property BankDetailAuthorisedDate As Object
      Get
        If GetProperty(BankDetailAuthorisedDateProperty).IsEmpty Then
          Return Nothing
        Else
          Return GetProperty(BankDetailAuthorisedDateProperty).Date
        End If
      End Get
      Set(ByVal Value As Object)
        If Not Singular.Misc.SmartDateEqualsValue(GetProperty(BankDetailAuthorisedDateProperty), Value) Then
          If IsDBNull(Value) Then
            SetProperty(BankDetailAuthorisedDateProperty, Nothing)
          Else
            SetProperty(BankDetailAuthorisedDateProperty, Value)
          End If
        End If
      End Set
    End Property

    Public Shared OldIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.OldInd, "Old", False)
    ''' <summary>
    ''' Gets and sets the Old value
    ''' </summary>
    <Display(Name:="Old", Description:=""),
    Required(ErrorMessage:="Old required")>
  Public Property OldInd() As Boolean
      Get
        Return GetProperty(OldIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(OldIndProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorBankDetailIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.AccountNo.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Investor Bank Detail")
        Else
          Return String.Format("Blank {0}", "Investor Bank Detail")
        End If
      Else
        Return Me.AccountNo
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewInvestorBankDetail() method.

    End Sub

    Public Shared Function NewInvestorBankDetail() As InvestorBankDetail

      Return DataPortal.CreateChild(Of InvestorBankDetail)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetInvestorBankDetail(dr As SafeDataReader) As InvestorBankDetail

      Dim i As New InvestorBankDetail()
      i.Fetch(dr)
      Return i

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(InvestorBankDetailIDProperty, .GetInt32(0))
          LoadProperty(InvestorIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(BankIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(AccountNoProperty, .GetString(3))
          LoadProperty(BankAccountTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
          LoadProperty(BranchCodeProperty, .GetString(5))
          LoadProperty(BranchNameProperty, .GetString(6))
          LoadProperty(AccountNameProperty, .GetString(7))
          LoadProperty(BankDetailAuthorisedDateProperty, .GetValue(8))
          LoadProperty(OldIndProperty, .GetBoolean(9))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorBankDetailIDProperty)

      cm.Parameters.AddWithValue("@InvestorID", GetProperty(InvestorIDProperty))
      cm.Parameters.AddWithValue("@BankID", GetProperty(BankIDProperty))
      cm.Parameters.AddWithValue("@AccountNo", GetProperty(AccountNoProperty))
      cm.Parameters.AddWithValue("@BankAccountTypeID", GetProperty(BankAccountTypeIDProperty))
      cm.Parameters.AddWithValue("@BranchCode", GetProperty(BranchCodeProperty))
      cm.Parameters.AddWithValue("@BranchName", GetProperty(BranchNameProperty))
      cm.Parameters.AddWithValue("@AccountName", GetProperty(AccountNameProperty))
      cm.Parameters.AddWithValue("@BankDetailAuthorisedDate", Singular.Misc.NothingDBNull(BankDetailAuthorisedDate))
      cm.Parameters.AddWithValue("@OldInd", GetProperty(OldIndProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorBankDetailIDProperty, cm.Parameters("@InvestorBankDetailID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InvestorBankDetailID", GetProperty(InvestorBankDetailIDProperty))
    End Sub

#End Region

  End Class

End Namespace