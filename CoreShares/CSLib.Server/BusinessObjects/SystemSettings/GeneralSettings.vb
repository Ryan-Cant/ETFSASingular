Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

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

    <Display(Description:="Enable Global API Logging of JSON requests/responses")>
    Public Property Test As Boolean = False

    <Category("Hyphen Settings"), Display(Description:="User Profile")>
    Public Property HyphenUserProfile As String = ""

    <Category("Hyphen Settings"), Display(Description:="Key")>
    Public Property HyphenKey As String = ""

    <Category("Trade Cost"), Display(description:="Strate Cost Percentage")>
    Public Property StrateCostPercentage As Decimal

    <Category("Trade Cost"), Display(description:="Minimum Strate Cost")>
    Public Property StrateCostMin As Decimal

    <Category("Trade Cost"), Display(description:="Maximum Strate Cost")>
    Public Property StrateCostMax As Decimal

    <Category("Trade Cost"), Display(description:="Investor Protection Levy")>
    Public Property InvestorProtectionLevy As Decimal

    <Category("Trade Cost"), Display(description:="VAT")>
    Public Property Vat As Decimal

    <Category("Trade Cost"), Display(description:="STT")>
    Public Property STT As Decimal

    <Category("Trade Cost"), Display(description:="CSDP Cost")>
    Public Property CSDPCost As Decimal

    <Category("Trade Cost"), Display(description:="Brokerage")>
    Public Property Brokerage As Decimal



  End Class

End Namespace