Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace SystemSettings

	<Serializable>
	Public Class APISettings
		Inherits Singular.SystemSettings.SettingsSection(Of APISettings)

		Public Overrides ReadOnly Property Description As String
			Get
				Return "API Settings"
			End Get
		End Property

		Public Overrides ReadOnly Property Name As String
			Get
				Return "API Settings"
			End Get
		End Property

#Region " Global API "

		<Category("Global API Settings"), Display(Description:="Global API Domain")>
		Public Property API_Domain As String

		<Category("Global API Settings"), Display(Description:="Global API UserName")>
		Public Property API_UserName As String

		<Category("Global API Settings"), Display(Description:="Global API Password"), PasswordPropertyText()>
		Public Property API_Password As String

		<Category("Global API Settings"), Display(Description:="Enable Global API Logging of JSON requests/responses")>
		Public Property EnableGlobalAPILogging As Boolean = False

		<Category("Global API Settings"), Display(Description:="Constant Agency Name")>
		Public Property AgencyName As String

		<Category("Global API Settings"), Display(Description:="Constant IFA Name")>
		Public Property IFAName As String

		<Category("Global API Settings"), Display(Description:="Constant Fee Split Name")>
		Public Property FeeSplitName As String

		<Category("Global API Settings"), Display(Description:="Constant Fee Split OID")>
		Public Property FeeSplitOID As String

		<Category("Global API Settings"), Display(Description:="Constant Fee Structure Name")>
		Public Property FeeStructureName As String

		<Category("Global API Settings"), Display(Description:="Constant Normal Investment Plan Name")>
		Public Property NormalInvestmentPlanName As String

    <Category("Global API Settings"), Display(Description:="Constant Tax Free Savings Plan Name")>
    Public Property TaxFreeSavingsPlanName As String

    <Category("Global API Settings"), Display(Description:="Constant Retirement Annuity Plan Name")>
    Public Property RetirementAnnuityPlanName As String

    <Category("Global API Settings"), Display(Description:="Auto Approve Contract")>
		Public Property AutoApproveContract As Boolean

		<Category("Global API Settings"), Display(Description:="Auto Approve Person")>
		Public Property AutoApprovePerson As Boolean

		<Category("Global API Settings"), Display(Description:="Withdrawal Type OID")>
		Public Property WithdrawalTypeOID As String

    <Category("Global API Settings"), Display(Description:="Instruments Portfolio OID")>
    Public Property InstrumentsPortfolioOID As String

    <Category("Global API Settings"), Display(Description:="Instrument Limit (max number of instruments to fetch)")>
    Public Property InstrumentLimit As Integer

		<Category("Global API Settings"), Display(Description:="Default Brand")>
		Public Property BrandName As String

    <Category("Global API Settings"), Display(Description:="Password protect investor documents.")>
    Public Property PasswordProtectInvestorDocuments As Boolean

    <Category("Global API Settings"), Display(Description:="Set to true if statements must me attached to the statement program.")>
    Public Property AttachStatementsToStatementProgram As Boolean

#End Region

#Region " ThisIsMe API "

    <Category("ThisIsMe API Settings"), Display(Description:="API Domain")>
		Public Property ThiIsMeAPI_Domain As String

		<Category("ThisIsMe API Settings"), Display(Description:="Certificate FileName")>
		Public Property ThiIsMeAPI_CertificateFileName As String

		<Category("ThisIsMe API Settings"), Display(Description:="CertificatePath")>
		Public Property ThiIsMeAPI_CertificatePath As String

#End Region

#Region " Hyphen Settings "
    <Category("Hyphen Settings"), Display(Description:="Hyphen Access Key")>
    Public Property HyphenAccessKey As String

    <Display(Description:="Hyphen RESTful Secret Key"), CategoryAttribute("Hyphen Settings")>
    Public Property HyphenSecretKey As String

#End Region

  End Class

End Namespace