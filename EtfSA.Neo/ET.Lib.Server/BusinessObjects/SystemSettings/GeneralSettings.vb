Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Namespace SystemSettings

  <Serializable>
  Public Class GeneralSettings
    Inherits Singular.SystemSettings.SettingsSection(Of GeneralSettings)

    Public Overrides ReadOnly Property Description As String
      Get
        Return "General Apllications Settings"
      End Get
    End Property

    Public Overrides ReadOnly Property Name As String
      Get
        Return "General Settings"
      End Get
    End Property

#Region "3rd Party Banking Settings"

    <Category("3rd Party Banking Settings"), Display(Description:="Alert Email Addresses")>
    Public Property AlertEmailAddresses As String = ""

    <Category("Documents Settings"), Display(Description:="The location where investor documents tp be imported are stored locally.")>
    Public Property InvestorDocumentsLocalLocation As String = ""

#End Region

#Region " Hyphen Settings "

    <Category("Hyphen Settings"), Display(Description:="User Profile")>
    Public Property HyphenUserProfile As String = ""

    <Category("Hyphen Settings"), Display(Description:="Key")>
    Public Property HyphenKey As String = ""

#End Region

#Region " Trade Cost "

    <Category("Trade Cost"), Display(Description:="Strate Cost Percentage")>
    Public Property StrateCostPercentage As Decimal

    <Category("Trade Cost"), Display(Description:="Minimum Strate Cost")>
    Public Property StrateCostMin As Decimal

    <Category("Trade Cost"), Display(Description:="Maximum Strate Cost")>
    Public Property StrateCostMax As Decimal

    <Category("Trade Cost"), Display(Description:="Investor Protection Levy")>
    Public Property InvestorProtectionLevy As Decimal

    <Category("Trade Cost"), Display(Description:="VAT")>
    Public Property Vat As Decimal

    <Category("Trade Cost"), Display(Description:="STT")>
    Public Property STT As Decimal

    <Category("Trade Cost"), Display(Description:="CSDP Cost")>
    Public Property CSDPCost As Decimal

    <Category("Trade Cost"), Display(Description:="Brokerage")>
    Public Property Brokerage As Decimal

    <Category("Trade Cost"), Display(Description:="Money Marked Rate")>
    Public Property MoneyMarkedRate As Decimal

    <Category("Trade Cost"), Display(Description:="Min Lump Sum Trade Amount")>
    Public Property MinLumpSumAmount As Decimal

    <Category("Trade Cost"), Display(Description:="Limit of annual contributions to tax free account")>
    Public Property AnnualContributionLimit As Decimal

    <Category("Trade Cost"), Display(Description:="Financial Advise Fee Percentage")>
    Public Property FinancialAdviseFeePercentage As Decimal

    <Category("Trade Cost"), Display(Description:="The minimum value a model portfolio can be traded for.")>
    Public Property ModelPortfolioMinimumTradeValue As Integer

    <Category("Trade Cost"), Display(Description:="The minimum value a etf instrument can be traded for.")>
    Public Property InstrumentMinimumTradeValue As Integer

    <Category("Trade Cost"), Display(Description:="The maximum value a etf instrument/model portfolio can be traded for.")>
    Public Property MaximumTradeValue As Integer

#End Region

#Region " Tau Settings "

    <Category("Tau"), Display(Name:="Connection String")>
    Public Property TauDatabaseConnectionString As String

    <Category("Tau"), Display(Name:="Sell Fee Funding Strategy", Description:="This is what Tau calls 'Ongoing Fee Payment' funding strategy and affects how fees are funded during a withdrawal/sell"),
      Singular.DataAnnotations.DropDownWeb(GetType(CommonData.Enums.FundRaisingStrategyType))>
    Public Property SellFeeFundingStrategy As String

    <Category("Tau"), Display(Name:="Sell Fee Nominated Instrument")>
    Public Property SellFeeNominatedInstrument As String

#End Region

  End Class

End Namespace