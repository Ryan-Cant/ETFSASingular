Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace SystemSettings

  <Serializable>
  Public Class CodeFuncAPISettings
    Inherits Singular.SystemSettings.SettingsSection(Of CodeFuncAPISettings)


    <Display(Description:="Website Base URL")>
    Public Property WebsiteBaseURL As String = ""

    <Display(Description:="Registration Verification URL")>
    Public Property RegistrationVerificationURL As String = ""

    <Display(Description:="Forgot Password URL")>
    Public Property ForgotPasswordURL As String = ""

    <Display(Description:="Registration Verification OTP")>
    Public Property RegistrationVerificationOTP As String = ""

    '<Display(Description:="Bypass Fica Verification")>
    'Public Property BypassFicaVerification As Boolean = False

    <Display(Description:="Bypass submitting Fica information")>
    Public Property BypassFicaSubmit As Boolean = True

    <Display(Description:="Do applicable balance checks before submitting trades")>
    Public Property ProcessBalanceCheck As Boolean = True


    Public Overrides ReadOnly Property Description As String
      Get
        Return "CodeFunc API Settings"
      End Get
    End Property

    Public Overrides ReadOnly Property Name As String
      Get
        Return "CodeFunc API Settings"
      End Get
    End Property


  End Class

End Namespace
