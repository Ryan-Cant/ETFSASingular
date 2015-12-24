Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace SystemSettings

  <Serializable>
  Public Class GlobalAPISettings
    Inherits Singular.SystemSettings.SettingsSection(Of GlobalAPISettings)

    Public Overrides ReadOnly Property Description As String
      Get
        Return "Global API Settings"
      End Get
    End Property

    Public Overrides ReadOnly Property Name As String
      Get
        Return "Global API Settings"
      End Get
    End Property

    <Display(Description:="Enable Global API Logging of JSON requests/responses")>
    Public Property EnableGlobalAPILogging As Boolean = False

    <Display(Description:="Constant Agency Name")>
    Public Property AgencyName As String

    <Display(Description:="Constant IFA Name")>
    Public Property IFAName As String

    <Display(Description:="Constant Fee Split Name")>
    Public Property FeeSplitName As String

    <Display(Description:="Constant Fee Structure Name")>
    Public Property FeeStructureName As String

    <Display(Description:="Constant Normal Investment Plan Name")>
    Public Property NormalInvestmentPlanName As String

    <Display(Description:="Constant Tax Free Savings Plan Name")>
    Public Property TaxFreeSavingsPlanName As String

    <Display(Description:="Auto Approve Contract")>
    Public Property AutoApproveContract As Boolean

    <Display(Description:="Auto Approve Person")>
    Public Property AutoApprovePerson As Boolean

  End Class

End Namespace