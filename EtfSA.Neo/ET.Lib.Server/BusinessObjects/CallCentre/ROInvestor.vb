' Generated 23 Jul 2014 13:06 - Singular Systems Object Generator Version 2.1.661
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Singular.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre.Documents

  <Serializable()>
  Public Class ROInvestor
    Inherits ETBusinessBase(Of ROInvestor)

#Region "  Properties and Methods  "

#Region "  Properties  "

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "ID")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Browsable(True)>
    Public Property InvestorID() As Integer?
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
      Set(value As Integer?)

      End Set
    End Property

    Public Shared InvestorBankDetailIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorBankDetailID, "ID")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Browsable(True)>
    Public Property InvestorBankDetailID() As Integer?
      Get
        Return GetProperty(InvestorBankDetailIDProperty)
      End Get
      Set(value As Integer?)
        'only editable on client
      End Set
    End Property

    Public Shared InvestorNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestorName, "Investor Name")
    ''' <summary>
    ''' Gets the Investor Name value
    ''' </summary>
    <Display(Name:="Investor Name", Description:="")>
    Public ReadOnly Property InvestorName() As String
      Get
        Return GetProperty(InvestorNameProperty)
      End Get
    End Property

    Public Shared IDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID No")
    ''' <summary>
    ''' Gets the ID No value
    ''' </summary>
    <Display(Name:="ID No", Description:="")>
    Public Property IDNo() As String
      Get
        Return GetProperty(IDNoProperty)
      End Get
      Set(value As String)
        'only editable on client
      End Set
    End Property

    Public Shared IDTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.IDTypeID, 0)
    ''' <summary>
    ''' Gets the ID Type ID value
    ''' </summary>
    <Display(Name:="ID Type", Description:="Determines what type of ID the investor has"), DropDownWeb(GetType(ET.Api.Models.Enums.IDType))>
    Public ReadOnly Property IDTypeID() As Integer
      Get
        Return GetProperty(IDTypeIDProperty)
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

    Public Shared TaxNumberProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TaxNumber, "Tax Number")
    ''' <summary>
    ''' Gets the Tax Ref No value
    ''' </summary>
    <Display(Name:="Tax Ref No", Description:="")>
    Public ReadOnly Property TaxNumber() As String
      Get
        Return GetProperty(TaxNumberProperty)
      End Get
    End Property

    Public Shared ResidentialAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ResidentialAddress, "Residential Address")
    ''' <summary>
    ''' Gets the Residential Address value
    ''' </summary>
    <Display(Name:="Residential Address", Description:="")>
    Public ReadOnly Property ResidentialAddress() As String
      Get
        Return GetProperty(ResidentialAddressProperty).Trim
      End Get
    End Property

    Public Shared PostalCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.PostalCode, "Postal Code")
    ''' <summary>
    ''' Gets the Address Postal Code value
    ''' </summary>
    <Display(Name:="Address Postal Code", Description:="")>
    Public ReadOnly Property PostalCode() As String
      Get
        Return GetProperty(PostalCodeProperty)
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

    <Display(Name:="Bank"), Singular.DataAnnotations.DropDownWeb("ClientData.BankList", ValueMember:="BankID", DisplayMember:="Bank", AutoSetFromProperties:={"DefaultBranchCode"}, AutoSetProperties:={"BranchCode"})>
    Public Property BankID As Integer

    Public Shared BranchCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BranchCode, "Branch Code")
    ''' <summary>
    ''' Gets the Branch Code value
    ''' </summary>
    <Display(Name:="Branch Code", Description:="")>
    Public Property BranchCode() As String
      Get
        Return GetProperty(BranchCodeProperty)
      End Get
      Set(value As String)
        'only editable on client
      End Set
    End Property

    Public Shared AccountNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountNo, "Account No")
    ''' <summary>
    ''' Gets the Acc No value
    ''' </summary>
    <Display(Name:="Acc No", Description:="")>
    Public Property AccountNo() As String
      Get
        Return GetProperty(AccountNoProperty)
      End Get
      Set(value As String)
        'only editable on client
      End Set
    End Property

    Public Shared ChildListIndentifierIndProperty As Csla.PropertyInfo(Of Boolean) = RegisterReadOnlyProperty(Of Boolean)(Function(c) c.ChildListIndentifierInd, "")
    Public ReadOnly Property ChildListIndentifierInd As Boolean
      Get
        Return GetProperty(ChildListIndentifierIndProperty)
      End Get
    End Property

    Public Shared FailedMessageProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FailedMessage, "Failed Message")
    ''' <summary>
    ''' Gets the Acc No value
    ''' </summary>
    <Display(Name:="Failed Message", Description:="")>
    Public Property FailedMessage() As String
      Get
        Return GetProperty(FailedMessageProperty)
      End Get
      Set(value As String)
        'only editable on client
      End Set
    End Property

    Public Shared CanCreateTAUProfileIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.CanCreateTAUProfileInd, "Bank Name", False)
    ''' <summary>
    ''' Gets the value which determines if the profile can be created
    ''' </summary>
    <Display(Name:="Can Create TAU Profile", Description:="")>
    Public ReadOnly Property CanCreateTAUProfileInd() As Boolean
      Get
        Return GetProperty(CanCreateTAUProfileIndProperty)
      End Get
    End Property

    Public Shared OldIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.OldInd, "Old Indicator", False)
    ''' <summary>
    ''' Indicates whether the bank details being viewed are Old or Current
    ''' </summary>
    <Display(Name:="Old Bank Account", Description:="")>
    Public ReadOnly Property OldInd() As Boolean
      Get
        Return GetProperty(OldIndProperty)
      End Get
    End Property

    Public Shared ThirdPartyIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ThirdPartyInd, "Third Party", False)
    ''' <summary>
    ''' Indicates whether the bank details are for the primary or third party account
    ''' </summary>
    <Display(Name:="Third Party", Description:="")>
    Public ReadOnly Property ThirdPartyInd() As Boolean
      Get
        Return Not String.IsNullOrEmpty(ThirdPartyIDNo)
      End Get
    End Property

    Public Shared ThirdPartyIDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.ThirdPartyIDNo, "Third Party ID No", "")
    ''' <summary>
    ''' Shows the third party's account name
    ''' </summary>
    <Display(Name:="Third Party ID No", Description:="")>
    Public Property ThirdPartyIDNo() As String
      Get
        Return GetProperty(ThirdPartyIDNoProperty)
      End Get
      Set(value As String)
        'only editable on client
      End Set
    End Property

    Public Shared AccountNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountName, "Account Name", "")
    ''' <summary>
    ''' Shows the third party's account name
    ''' </summary>
    <Display(Name:="Third Party Account Name", Description:="")>
    Public ReadOnly Property AccountName() As String
      Get
        Return GetProperty(AccountNameProperty)
      End Get
    End Property

    Public Shared UserNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.UserName, "User Name", "")
    ''' <summary>
    ''' Shows the Username
    ''' </summary>
    <Display(Name:="Username", Description:="")>
    Public ReadOnly Property UserName() As String
      Get
        Return GetProperty(UserNameProperty)
      End Get
    End Property

    <AlwaysClean>
    Public Property IsExpanded As Boolean = True

    Public Shared DoneProperty As Csla.PropertyInfo(Of Boolean) = RegisterReadOnlyProperty(Of Boolean)(Function(c) c.Done, "return AllDone(self)")

    Public Property Done As Boolean = False

#End Region

#Region "  Child Lists  "

    Public Shared RODocumentListProperty As PropertyInfo(Of RODocumentList) = RegisterProperty(Of RODocumentList)(Function(c) c.RODocumentList, "RO Document List")

    Public ReadOnly Property RODocumentList() As RODocumentList
      Get
        If GetProperty(RODocumentListProperty) Is Nothing Then
          LoadProperty(RODocumentListProperty, Documents.RODocumentList.NewRODocumentList())
        End If
        Return GetProperty(RODocumentListProperty)
      End Get
    End Property

    Public Shared InvestorBankDetailDocumentListProperty As PropertyInfo(Of Investors.InvestorBankDetailDocumentList) = RegisterProperty(Of Investors.InvestorBankDetailDocumentList)(Function(c) c.InvestorBankDetailDocumentList, "ROInvestorBankDetailDocumentList")

    Public ReadOnly Property InvestorBankDetailDocumentList() As Investors.InvestorBankDetailDocumentList
      Get
        If GetProperty(InvestorBankDetailDocumentListProperty) Is Nothing Then
          LoadProperty(InvestorBankDetailDocumentListProperty, Investors.InvestorBankDetailDocumentList.NewInvestorBankDetailDocumentList())
        End If
        Return GetProperty(InvestorBankDetailDocumentListProperty)
      End Get
      'Set(value As Investors.InvestorBankDetailDocumentList)
      '  LoadProperty(InvestorBankDetailDocumentListProperty, value)
      'End Set
    End Property

#End Region

#Region "  Methods  "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.InvestorName

    End Function

    Public Shared Function NewROInvestor() As ROInvestor

      Return DataPortal.CreateChild(Of ROInvestor)()

    End Function

    Public Shared Function NewRODocument() As RODocument

      Return DataPortal.CreateChild(Of RODocument)()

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

    Friend Shared Function GetROInvestor(dr As SafeDataReader) As ROInvestor

      Dim r As New ROInvestor()
      r.Fetch(dr)
      Return r

    End Function

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewInvestor() method.

    End Sub

    Public Sub New()

      MarkAsChild()

    End Sub

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InvestorIDProperty, .GetInt32(0))
        LoadProperty(InvestorNameProperty, .GetString(1))
        LoadProperty(IDNoProperty, .GetString(2))
        LoadProperty(CellPhoneProperty, .GetString(3))
        LoadProperty(EmailAddressProperty, .GetString(4))
        LoadProperty(TaxNumberProperty, .GetString(5))
        LoadProperty(ResidentialAddressProperty, .GetString(6))
        LoadProperty(PostalCodeProperty, .GetString(7))
        LoadProperty(BankNameProperty, .GetString(8))
        LoadProperty(BranchCodeProperty, .GetString(9))
        LoadProperty(AccountNoProperty, .GetString(10))
        BankID = .GetInt32(11)
        LoadProperty(ChildListIndentifierIndProperty, .GetBoolean(12))
        LoadProperty(FailedMessageProperty, .GetString(13))
        LoadProperty(CanCreateTAUProfileIndProperty, .GetBoolean(14))
        LoadProperty(OldIndProperty, .GetBoolean(15))
        LoadProperty(IDTypeIDProperty, .GetInt32(16))
        LoadProperty(ThirdPartyIndProperty, .GetBoolean(17))
        LoadProperty(ThirdPartyIDNoProperty, .GetString(18))
        LoadProperty(AccountNameProperty, .GetString(19))
        LoadProperty(InvestorBankDetailIDProperty, .GetInt32(20))
        LoadProperty(UserNameProperty, .GetString(21))

      End With

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)
      'no save command for ROInvestor
#Disable Warning BC42105 ' Function doesn't return a value on all code paths
    End Function
#Enable Warning BC42105 ' Function doesn't return a value on all code paths

    Protected Overrides Sub SaveChildren()

      If Me.RODocumentList IsNot Nothing AndAlso Me.RODocumentList.IsDirty Then
        UpdateChild(GetProperty(RODocumentListProperty))
      End If

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace