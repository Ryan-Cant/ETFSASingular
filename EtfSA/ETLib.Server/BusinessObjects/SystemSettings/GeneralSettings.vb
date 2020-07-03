Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Namespace SystemSettings

  <Serializable>
  Public Class GeneralSettings
    Inherits Singular.SystemSettings.SettingsSection(Of GeneralSettings)

    Public Shared Function TauConnectionString() As String
      Return "server=singsqljhbdev\SQL17;Integrated Security=true;database=EtfSA_Tau_Dev"
    End Function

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

#End Region

#Region " MySQL Replication database settings "

    <Category("MySQL Replication"), Display(Name:="Server")>
    Public Property MySQLReplicationServer As String

    <Category("MySQL Replication"), Display(Name:="Port")>
    Public Property MySQLReplicationPort As String

    <Category("MySQL Replication"), Display(Name:="Username")>
    Public Property MySQLReplicationUsername As String

    <Category("MySQL Replication"), Display(Name:="Password"), PasswordPropertyText(True)>
    Public Property MySQLReplicationPassword As String

    <Category("MySQL Replication"), Display(Name:="Database")>
    Public Property MySQLReplicationDatabase As String

    <Category("MySQL Replication"), Display(Name:="Connection String")>
    Public ReadOnly Property MySQLReplicationDatabaseConnectionString As String
      Get
        Return Singular.Data.MySQL.ConnectionString(MySQLReplicationServer, MySQLReplicationDatabase, MySQLReplicationUsername, MySQLReplicationPassword, MySQLReplicationPort)
      End Get
    End Property

#End Region

  End Class

End Namespace