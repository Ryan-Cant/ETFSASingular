' Generated 17 Dec 2015 12:21 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel.DataAnnotations

#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors.ReadOnly

  <Serializable()>
  Public Class ROPortfolio
    Inherits ETReadOnlyBase(Of ROPortfolio)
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
    ''' Gets the Investor value
    ''' </summary>
    <Display(Name:="Investor", Description:="")>
    Public ReadOnly Property InvestorID() As Integer? Implements ITauPortfolio.InvestorID
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared PortfolioTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PortfolioTypeID, "Portfolio Type", Nothing)
    ''' <summary>
    ''' Gets the Portfolio Type value
    ''' </summary>
    <Display(Name:="Portfolio Type", Description:=""),
    Required(ErrorMessage:="Portfolio Type required"), DataAnnotations.DropDownWeb(GetType(Maintenance.PortfolioTypeList))>
    Public Property PortfolioTypeID() As Integer? Implements ITauPortfolio.PortfolioTypeID
      Get
        Return GetProperty(PortfolioTypeIDProperty)
      End Get
      Set(value As Integer?)
      End Set
    End Property

    Public Shared PrimaryIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.PrimaryInd, "Primary", False)
    ''' <summary>
    ''' Gets the Primary value
    ''' </summary>
    <Display(Name:="Primary", Description:=""),
    Required(ErrorMessage:="Primary required")>
    Public Property PrimaryInd() As Boolean Implements ITauPortfolio.PrimaryInd
      Get
        Return GetProperty(PrimaryIndProperty)
      End Get
      Set(value As Boolean)
      End Set
    End Property

    Public Shared TermsAcceptedDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.TermsAcceptedDate, "Terms Accepted Date")
    ''' <summary>
    ''' Gets the Terms Accepted Date value
    ''' </summary>
    <Display(Name:="Terms Accepted Date", Description:="Date and Time the user accepted the terms and conditions for the portfolio.")>
    Public Property TermsAcceptedDate As DateTime? Implements ITauPortfolio.TermsAcceptedDate
      Get
        Return GetProperty(TermsAcceptedDateProperty)
      End Get
      Set(value As DateTime?)
      End Set
    End Property

    Public Shared ClosedDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.ClosedDate, "Closed Date")
    ''' <summary>
    ''' Gets the Closed Date value
    ''' </summary>
    <Display(Name:="Closed Date", Description:="Date the portfolio was closed, when closing a portfolio, all instruments will be sold.")>
    Public Property ClosedDate As DateTime? Implements ITauPortfolio.ClosedDate
      Get
        Return GetProperty(ClosedDateProperty)
      End Get
      Set(value As DateTime?)
      End Set
    End Property

    Public Shared ReinvestDividendsProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ReinvestDividends, "Reinvest Dividends")
    ''' <summary>
    ''' Gets the reinvest dividends indicator
    ''' </summary>
    <Display(Name:="Reinvest Dividends", Description:="Indicates whether or not an investor has elected to reinvest dividends.")>
    Public Property ReinvestDividends As Boolean Implements ITauPortfolio.ReinvestDividends
      Get
        Return GetProperty(ReinvestDividendsProperty)
      End Get
      Set(value As Boolean)
      End Set
    End Property

    Public Shared AutoCreateContractProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.AutoCreateContract, "Auto Create Contract")
    ''' <summary>
    ''' Gets the Auto Create Contract value
    ''' </summary>
    <Display(Name:="Auto Create Contract", Description:="Indicates whether or not a contract should be created for this portfolio type ")>
    Public ReadOnly Property AutoCreateContract As Boolean
      Get
        Return GetProperty(AutoCreateContractProperty)
      End Get
    End Property

    Public Shared ContractCreatedDateProperty As PropertyInfo(Of Date?) = RegisterProperty(Of Date?)(Function(c) c.ContractCreatedDate, "Contract Created Date")
    ''' <summary>
    ''' Gets and sets the Contract Created Date value
    ''' </summary>
    <Display(Name:="Contract Created Date", Description:="Date the portfolio was closed, when closing a portfolio, all instruments will be sold.")>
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

      Return Me.PortfolioTypeID.ToString()

    End Function

    Public Sub SetContributions(TotalContributions As Decimal, TaxYearContributions As Decimal)
      mTotalContributions = TotalContributions
      mCurrentTaxYearContributions = TaxYearContributions
    End Sub

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Public Shared Function NewPortfolio() As Portfolio

      Return DataPortal.CreateChild(Of Portfolio)()

    End Function

    Public Sub New()

    End Sub

    Friend Shared Function GetROPortfolio(dr As SafeDataReader) As ROPortfolio

      Dim p As New ROPortfolio()
      p.Fetch(dr)
      Return p

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(PortfolioIDProperty, .GetInt32(0))
        LoadProperty(GuidProperty, .GetGuid(1))
        LoadProperty(InvestorIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
        LoadProperty(PortfolioTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
        LoadProperty(PrimaryIndProperty, .GetBoolean(4))
        LoadProperty(TermsAcceptedDateProperty, .GetValue(5))
        LoadProperty(ClosedDateProperty, .GetValue(6))
        LoadProperty(ReinvestDividendsProperty, .GetValue(7))
        LoadProperty(AutoCreateContractProperty, .GetBoolean(8))
        LoadProperty(ContractCreatedDateProperty, .GetValue(9))
      End With

    End Sub

#End Region

  End Class

End Namespace