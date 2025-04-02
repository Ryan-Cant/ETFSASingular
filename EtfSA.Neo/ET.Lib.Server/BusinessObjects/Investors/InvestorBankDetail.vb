' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()>
  Public Class InvestorBankDetail
    Inherits ETBusinessBase(Of InvestorBankDetail)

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

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorID, "Investor", Nothing)
    ''' <summary>
    ''' Gets the Investor value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property InvestorID() As Integer?
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared BankIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.BankID, "Bank", Nothing)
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
    StringLength(30, ErrorMessage:="Account No cannot be more than 30 characters"),
    Required(ErrorMessage:="Account Number Required")>
    Public Property AccountNo() As String
      Get
        Return GetProperty(AccountNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AccountNoProperty, Value)
      End Set
    End Property

    Public Shared BankAccountTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.BankAccountTypeID, "Bank Account Type", Nothing)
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
    Required(ErrorMessage:="Branch Code required"),
    StringLength(30, ErrorMessage:="Branch Code cannot be more than 30 characters")>
    Public Property BranchCode() As String
      Get
        Return GetProperty(BranchCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BranchCodeProperty, Value)
      End Set
    End Property

    '  Public Shared BranchNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BranchName, "Branch Name", "")
    '  ''' <summary>
    '  ''' Gets and sets the Branch Name value
    '  ''' </summary>
    '  <Display(Name:="Branch Name", Description:=""),
    '  StringLength(100, ErrorMessage:="Branch Name cannot be more than 100 characters")>
    'Public Property BranchName() As String
    '    Get
    '      Return GetProperty(BranchNameProperty)
    '    End Get
    '    Set(ByVal Value As String)
    '      SetProperty(BranchNameProperty, Value)
    '    End Set
    '  End Property

    Public Shared AccountNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountName, "Account Name", "")
    ''' <summary>
    ''' Gets the Account Name value
    ''' </summary>
    <Display(Name:="Account Name", Description:="")>
    Public Property AccountName() As String
      Get
        Return GetProperty(AccountNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(AccountNameProperty, Value)
      End Set
    End Property

    Public Shared FirstNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name", "")
    ''' <summary>
    ''' Gets and sets the First Name value
    ''' </summary>
    <Display(Name:="First Name", Description:="")>
    Public Property FirstName() As String
      Get
        Return GetProperty(FirstNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(FirstNameProperty, Value)
      End Set
    End Property

    Public Shared SurnameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Surname, "Surname", "")
    ''' <summary>
    ''' Gets and sets the Surname value
    ''' </summary>
    <Display(Name:="Surname", Description:="")>
    Public Property Surname() As String
      Get
        Return GetProperty(SurnameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SurnameProperty, Value)
      End Set
    End Property

    Public Shared BankDetailAuthorisedDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.BankDetailAuthorisedDate, "Bank Detail Authorised Date")
    ''' <summary>
    ''' Gets and sets the Bank Detail Authorised Date value
    ''' </summary>
    <Display(Name:="Bank Detail Authorised Date", Description:="")>
    Public Property BankDetailAuthorisedDate As DateTime?
      Get
        Return GetProperty(BankDetailAuthorisedDateProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(BankDetailAuthorisedDateProperty, Value)
      End Set
    End Property


    Public Shared OldIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.OldInd, "Old", False)
    ''' <summary>
    ''' Gets and sets the Old value
    ''' </summary>
    <Display(Name:="Old", Description:="")>
    Public ReadOnly Property OldInd() As Boolean
      Get
        Return GetProperty(OldIndProperty)
      End Get
      'Set(ByVal Value As Boolean)
      '  SetProperty(OldIndProperty, Value)
      'End Set
    End Property

    Public Shared FailedMessageProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FailedMessage, "Failed Message", "")
    ''' <summary>
    ''' Gets the Failed Message value
    ''' </summary>
    <Display(Name:="Failed Message", Description:="")>
    Public ReadOnly Property FailedMessage() As String
      Get
        Return GetProperty(FailedMessageProperty)
      End Get
      'Set(ByVal Value As String)
      '  SetProperty(AccountNameProperty, Value)
      'End Set
    End Property

    Public Shared ThirdPartyIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ThirdPartyInd)
    ''' <summary>
    ''' Gets the Failed Message value
    ''' </summary>
    <Display(Name:="Third Party?", Description:="")>
    Public ReadOnly Property ThirdPartyInd() As Boolean
      Get
        Return Not String.IsNullOrEmpty(ThirdPartyIDNo)
      End Get
    End Property

    Public Shared ThirdPartyIDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ThirdPartyIDNo, "Third Party ID No", "")
    ''' <summary>
    ''' Gets the Failed Message value
    ''' </summary>
    <Display(Name:="Third Party ID Number", Description:="")>
    Public Property ThirdPartyIDNo() As String
      Get
        Return GetProperty(ThirdPartyIDNoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(ThirdPartyIDNoProperty, Value)
      End Set
    End Property

    Public Shared VerifiedThroughKYCDDProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.VerifiedThroughKYCDD, "VerifiedThroughKYCDD", False)
    ''' <summary>
    ''' Gets and sets the Verified Through KYCDD value
    ''' </summary>
    Public Property VerifiedThroughKYCDD() As Boolean
      Get
        Return GetProperty(VerifiedThroughKYCDDProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(VerifiedThroughKYCDDProperty, Value)
      End Set
    End Property

    Public Shared InvestorBankDetailDocumentListProperty As PropertyInfo(Of InvestorBankDetailDocumentList) = RegisterProperty(Of InvestorBankDetailDocumentList)(Function(c) c.InvestorBankDetailDocumentList, "Investor Bank Detail List")
    Public ReadOnly Property InvestorBankDetailDocumentList() As InvestorBankDetailDocumentList
      Get
        If GetProperty(InvestorBankDetailDocumentListProperty) Is Nothing Then
          LoadProperty(InvestorBankDetailDocumentListProperty, Investors.InvestorBankDetailDocumentList.NewInvestorBankDetailDocumentList())
        End If
        Return GetProperty(InvestorBankDetailDocumentListProperty)
      End Get
    End Property
#End Region

#Region " Methods "

    Public Function GetParent() As Investor

      Return CType(CType(Me.Parent, InvestorBankDetailList).Parent, Investor)

    End Function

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

    Public Function ConvertToApiModel() As ET.Api.Models.Investors.InvestorBankDetail

      Dim apiModel = New ET.Api.Models.Investors.InvestorBankDetail()
      apiModel.InvestorID = Me.InvestorID
      apiModel.BankID = Me.BankID.Value
      apiModel.AccountNo = Me.AccountNo
      apiModel.BankAccountTypeID = Me.BankAccountTypeID.Value
      apiModel.BranchCode = Me.BranchCode
      apiModel.RejectedReason = Me.FailedMessage
      apiModel.FirstName = Me.FirstName
      apiModel.Surname = Me.Surname
      apiModel.ThirdPartyIDNo = Me.ThirdPartyIDNo
      apiModel.IsThirdParty = Me.ThirdPartyInd

      If Me.BankDetailAuthorisedDate IsNot Nothing Then
        apiModel.FicaStatus = CommonData.Enums.InvestorFICAStatus.Approved
      ElseIf Not String.IsNullOrEmpty(Me.FailedMessage) Then
        apiModel.FicaStatus = CommonData.Enums.InvestorFICAStatus.Rejected
      Else
        apiModel.FicaStatus = CommonData.Enums.InvestorFICAStatus.PendingApproval
      End If

      Return apiModel
    End Function


#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      With AddWebRule(AccountNoProperty)
        .ServerRuleFunction = Function(c)
                                Dim errors As String = ""
                                ' Investors.Investor.GetInvestor(Security.ETWebSecurity.CurrentIdentity.InvestorID)
                                If Not IsNothing(c.Parent) AndAlso Not Singular.Misc.IsNullNothingOrEmpty(c.AccountNo) Then
                                  Dim Investor = c.GetParent()
                                  If Not IsNothing(Investor) AndAlso c.IsDirty Then
                                    If Singular.Misc.IsNullNothingOrEmpty(Investor.IDNo) Then
                                      Return "ID Number is required before bank details can be verified."
                                    End If
                                    If Not Investor.InvestorFICAStatusIDIdentity >= CommonData.Enums.InvestorFICAStatus.PendingApproval Then
                                      Return "Your Identity Document Must be submitted before your bank details can be submitted for verified."
                                    End If
                                  End If
                                End If
                                Return ""
                              End Function
      End With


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
          LoadProperty(FirstNameProperty, .GetString(6))
          LoadProperty(SurnameProperty, .GetString(7))
          LoadProperty(BankDetailAuthorisedDateProperty, .GetValue(8))
          LoadProperty(OldIndProperty, .GetBoolean(9))
          LoadProperty(FailedMessageProperty, .GetString(10))
          LoadProperty(ThirdPartyIDNoProperty, .GetString(11))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      'AddPrimaryKeyParam(cm, InvestorBankDetailIDProperty)
      cm.Parameters.Add("@InvestorBankDetailID", SqlDbType.Int).Direction = ParameterDirection.Output

      cm.Parameters.AddWithValue("@InvestorID", Me.GetParent().InvestorID)
      cm.Parameters.AddWithValue("@BankID", GetProperty(BankIDProperty))
      cm.Parameters.AddWithValue("@AccountNo", GetProperty(AccountNoProperty))
      cm.Parameters.AddWithValue("@BankAccountTypeID", GetProperty(BankAccountTypeIDProperty))
      cm.Parameters.AddWithValue("@BranchCode", GetProperty(BranchCodeProperty))
      cm.Parameters.AddWithValue("@ThirdPartyIDNo", GetProperty(ThirdPartyIDNoProperty))
      cm.Parameters.AddWithValue("@FirstName", GetProperty(FirstNameProperty))
      cm.Parameters.AddWithValue("@Surname", GetProperty(SurnameProperty))
      cm.Parameters.AddWithValue("@BankDetailAuthorisedDate", Singular.Misc.NothingDBNull(BankDetailAuthorisedDate))
      cm.Parameters.AddWithValue("@VerifiedThroughKYCDD", GetProperty(VerifiedThroughKYCDDProperty))


      'Comment: AccountName will be the Investor's name, taken from the Investor table in the getInvestorBankDetailList proc
      'cm.Parameters.AddWithValue("@AccountName", GetProperty(AccountNameProperty))
      '
      'cm.Parameters.AddWithValue("@OldInd", GetProperty(OldIndProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorBankDetailIDProperty, cm.Parameters("@InvestorBankDetailID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      UpdateChild(InvestorBankDetailDocumentList)
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InvestorBankDetailID", GetProperty(InvestorBankDetailIDProperty))
    End Sub

    Protected Overrides Function GetSPPrefix() As String
      'Return MyBase.GetSPPrefix()
      Return "InsProcs.ins"
    End Function

#End Region

  End Class

End Namespace