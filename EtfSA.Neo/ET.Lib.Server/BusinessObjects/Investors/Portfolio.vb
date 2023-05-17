' Generated 17 Dec 2015 12:21 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()>
  Public Class Portfolio
    Inherits ETBusinessBase(Of Portfolio)
    Implements ITauPortfolio

#Region " Properties and Methods "

#Region " Properties "

    Public Shared PortfolioIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.PortfolioID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property PortfolioID() As Integer Implements ITauPortfolio.PortfolioID
      Get
        Return GetProperty(PortfolioIDProperty)
      End Get
    End Property

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorID, "Investor", Nothing)
    ''' <summary>
    ''' Gets and sets the Investor value
    ''' </summary>
    <Display(Name:="Investor", Description:="")>
    Public ReadOnly Property InvestorID() As Integer? Implements ITauPortfolio.InvestorID
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
      'Set(ByVal Value As Integer?)
      '  SetProperty(InvestorIDProperty, Value)
      'End Set
    End Property

    Public Shared PortfolioTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PortfolioTypeID, "Portfolio Type", Nothing)
    ''' <summary>
    ''' Gets and sets the Portfolio Type value
    ''' </summary>
    <Display(Name:="Portfolio Type", Description:=""),
    Required(ErrorMessage:="Portfolio Type required")>
    Public Property PortfolioTypeID() As Integer? Implements ITauPortfolio.PortfolioTypeID
      Get
        Return GetProperty(PortfolioTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(PortfolioTypeIDProperty, Value)
      End Set
    End Property

    'Public Shared InvestorBankDetailIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorBankDetailID, "Investor Bank Detail", Nothing)
    ' ''' <summary>
    ' ''' Gets and sets the Investor Bank Detail value
    ' ''' </summary>
    '<Display(Name:="Investor Bank Detail", Description:=""),
    'Required(ErrorMessage:="Investor Bank Detail required")>
    'Public Property InvestorBankDetailID() As Integer?
    '  Get
    '    Return GetProperty(InvestorBankDetailIDProperty)
    '  End Get
    '  Set(ByVal Value As Integer?)
    '    SetProperty(InvestorBankDetailIDProperty, Value)
    '  End Set
    'End Property

    Public Shared PrimaryIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.PrimaryInd, "Primary", False)
    ''' <summary>
    ''' Gets and sets the Primary value
    ''' </summary>
    <Display(Name:="Primary", Description:=""),
    Required(ErrorMessage:="Primary required")>
    Public Property PrimaryInd() As Boolean Implements ITauPortfolio.PrimaryInd
      Get
        Return GetProperty(PrimaryIndProperty)
      End Get
      Set(ByVal Value As Boolean)
        SetProperty(PrimaryIndProperty, Value)
      End Set
    End Property

    Public Shared TermsAcceptedDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.TermsAcceptedDate, "Terms Accepted Date")
    ''' <summary>
    ''' Gets and sets the Terms Accepted Date value
    ''' </summary>
    <Display(Name:="Terms Accepted Date", Description:="Date and Time the user accepted the terms and conditions for the portfolio.")>
    Public Property TermsAcceptedDate As DateTime? Implements ITauPortfolio.TermsAcceptedDate
      Get
        Return GetProperty(TermsAcceptedDateProperty)
      End Get
      Set(value As DateTime?)
        SetProperty(TermsAcceptedDateProperty, value)
      End Set

    End Property

    Public Shared ClosedDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.ClosedDate, "Closed Date")
    ''' <summary>
    ''' Gets and sets the Closed Date value
    ''' </summary>
    <Display(Name:="Closed Date", Description:="Date the portfolio was closed, when closing a portfolio, all instruments will be sold.")>
    Public Property ClosedDate As DateTime? Implements ITauPortfolio.ClosedDate
      Get
        Return GetProperty(ClosedDateProperty)
      End Get
      Set(value As DateTime?)
        SetProperty(ClosedDateProperty, value)
      End Set

    End Property

    Public Shared ReinvestDividendsProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ReinvestDividends, "Closed Date")
    ''' <summary>
    ''' Gets and sets the reinvest dividends indicator
    ''' </summary>
    <Display(Name:="Closed Date", Description:="Date the portfolio was closed, when closing a portfolio, all instruments will be sold.")>
    Public Property ReinvestDividends As Boolean Implements ITauPortfolio.ReinvestDividends
      Get
        Return GetProperty(ReinvestDividendsProperty)
      End Get
      Set(value As Boolean)
        SetProperty(ReinvestDividendsProperty, value)
      End Set

    End Property

    Private mCurrentTaxYearContributions As Decimal = 0D
    ''' <summary>
    ''' Gets the current tax contributions
    ''' </summary>
    <Display(Name:="Current Tax Year Contributions", Description:="")>
    Public ReadOnly Property CurrentTaxYearContributions As Decimal Implements ITauPortfolio.CurrentTaxYearContributions
      Get
        Return mCurrentTaxYearContributions
      End Get
    End Property

    Private mTotalContributions As Decimal = 0D
    ''' <summary>
    ''' Gets the total contributions to date
    ''' </summary>
    <Display(Name:="Total Contributions", Description:="")>
    Public ReadOnly Property TotalContributions As Decimal Implements ITauPortfolio.TotalContributions
      Get
        Return mTotalContributions
      End Get
    End Property

    Public Shared ContractCreatedDateProperty As PropertyInfo(Of Date?) = RegisterProperty(Of Date?)(Function(c) c.ContractCreatedDate, "Contract Created Date")
    ''' <summary>
    ''' Initially this was populated when a contract was created for onborading ComputerShare investors but this is now populated when the system detects that a contract exists in Tau. 
    ''' This feature was added in April 2023 so dates may not correlate with actual contract creation dates
    ''' </summary>
    Public ReadOnly Property ContractCreatedDate As Date? Implements ITauPortfolio.ContractCreatedDate
      Get
        Return GetProperty(ContractCreatedDateProperty)
      End Get
    End Property

    Private mCurrentTaxYearContributions As Decimal = 0D
    ''' <summary>
    ''' Gets the current tax contributions
    ''' </summary>
    <Display(Name:="Current Tax Year Contributions", Description:="")>
    Public ReadOnly Property CurrentTaxYearContributions As Decimal Implements ITauPortfolio.CurrentTaxYearContributions
      Get
        Return mCurrentTaxYearContributions
      End Get
    End Property

    Private mTotalContributions As Decimal = 0D
    ''' <summary>
    ''' Gets the total contributions to date
    ''' </summary>
    <Display(Name:="Total Contributions", Description:="")>
    Public ReadOnly Property TotalContributions As Decimal Implements ITauPortfolio.TotalContributions
      Get
        Return mTotalContributions
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(PortfolioIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.PortfolioTypeID.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Portfolio")
        Else
          Return String.Format("Blank {0}", "Portfolio")
        End If
      Else
        Return Me.PortfolioTypeID.ToString()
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
      'Set any variables here, not in the constructor or NewPortfolio() method.

    End Sub

    Public Shared Function NewPortfolio() As Portfolio

      Return DataPortal.CreateChild(Of Portfolio)()

    End Function

    Public Sub New()

    End Sub

    Friend Shared Function GetPortfolio(dr As SafeDataReader) As Portfolio

      Dim p As New Portfolio()
      p.Fetch(dr)
      Return p

    End Function

    Public Shared Function GetPortfolio(InvestorID As Integer, PortfolioID As Integer) As Portfolio

      Dim list = PortfolioList.GetPortfolioList(InvestorID, PortfolioID)
      If list.Count = 0 Then
        Return Nothing
      Else
        Return list(0)
      End If

    End Function

    Public Shared Sub MarkPortfolioContractCreated(PortfolioID As Integer)

      Dim cProc = New CommandProc("[CmdProcs].[cmdSetPortfolioContractCreated]")
      cProc.Parameters.AddWithValue("@PortfolioID", PortfolioID)
      cProc.CommandType = CommandType.StoredProcedure
      cProc.Execute()

    End Sub

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(PortfolioIDProperty, .GetInt32(0))
          LoadProperty(GuidProperty, .GetGuid(1))
          LoadProperty(InvestorIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(PortfolioTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
          LoadProperty(PrimaryIndProperty, .GetBoolean(4))
          LoadProperty(TermsAcceptedDateProperty, .GetValue(5))
          LoadProperty(ClosedDateProperty, .GetValue(6))
          LoadProperty(ReinvestDividendsProperty, .GetValue(7))
          LoadProperty(ContractCreatedDateProperty, .GetValue(8))
        End With
      End Using

      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, PortfolioIDProperty)

      If Me.IsNew Then
        cm.Parameters.AddWithValue("@RecordUID", Guid)

        If Singular.Misc.IsNullNothing(InvestorID, True) Then
          cm.Parameters.AddWithValue("@InvestorID", Security.ETWebSecurity.CurrentIdentity.InvestorID)
        Else
          cm.Parameters.AddWithValue("@InvestorID", GetProperty(InvestorIDProperty))
        End If

        cm.Parameters.AddWithValue("@PortfolioTypeID", GetProperty(PortfolioTypeIDProperty))
        cm.Parameters.AddWithValue("@PrimaryInd", GetProperty(PrimaryIndProperty))
      Else
        cm.Parameters.AddWithValue("@TermsAcceptedDate", Singular.Misc.NothingDBNull(TermsAcceptedDate))
        cm.Parameters.AddWithValue("@ClosedDate", Singular.Misc.NothingDBNull(ClosedDate))
        cm.Parameters.AddWithValue("@ReinvestDividends", GetProperty(ReinvestDividendsProperty))
      End If

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(PortfolioIDProperty, cm.Parameters("@PortfolioID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)
      MyBase.InsertUpdate(cm)

      Investor.UpdateInvestorStatusHistory()

    End Sub

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@PortfolioID", GetProperty(PortfolioIDProperty))
    End Sub

#End Region

  End Class

End Namespace