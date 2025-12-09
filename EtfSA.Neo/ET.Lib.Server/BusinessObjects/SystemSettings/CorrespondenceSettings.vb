Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Namespace SystemSettings

  <Serializable>
  Public Class CorrespondenceSettings
    Inherits Singular.SystemSettings.SettingsSection(Of CorrespondenceSettings)

#Region " E-Mail settings "

    Protected Const Password_Mask As String = "********"

    <Category("Email Settings"), Display(Description:="Outgoing MailServer")>
    Public Property OutgoingMailServer As String = ""

    <Category("Email Settings"), Display(Description:="Outgoing Mail Address")>
    Public Property OutgoingMailAddress As String = ""

    <Category("Email Settings"), Display(Description:="Outgoing Mail Username")>
    Public Property OutgoingMailUsername As String = ""

    Private mOutgoingMailPassword As String

    <Category("Email Settings"), Display(Description:="Outgoing Mail Password"), PasswordPropertyText(True)>
    Public Property OutgoingMailPassword As String
      Get
        If Me.ReturnUnMaskedPassword Then
          Return Me.mOutgoingMailPassword
        Else
          Return Password_Mask
        End If
      End Get
      Set(ByVal Value As String)
        If Value <> Password_Mask Then
          Me.mOutgoingMailPassword = Value ' = Singular.Encryption.EncryptString(Value)
        End If
      End Set
    End Property

    <Category("Email Settings"), Display(Description:="Enable SSL")>
    Public Property EnableSSL As Boolean = False

    Public Function GetDecryptedOutgoingMailPassword() As String
      Return Me.mOutgoingMailPassword
      'Return Singular.Encryption.DecryptString(mOutgoingMailPassword)

    End Function

#End Region

#Region " SMS settings "

    <Category("SMS Settings"), Display(Description:="Sender ID")>
    Public Property SenderID As String = ""

    <Category("SMS Settings"), Display(Description:="User Name")>
    Public Property UserName As String = ""

    <Category("SMS Settings"), Display(Description:="Password"), PasswordPropertyText(True)>
    Public Property Password As String = ""

    <Category("SMS Settings"), Display(Description:="Gateway"), Singular.DataAnnotations.DropDownWeb(GetType(Singular.SmsSending.SMSProviderType))>
    Public Property SMSGateway As Singular.SmsSending.SMSProviderType = Singular.SmsSending.SMSProviderType.CellFind

    <Category("SMS Settings"), Display(Description:="The Client Reference is used to distinguish SMSs sent from here to other clients")>
    Public Property SMSClientReference As String

    <Category("SMS Settings"), Display(Description:="The number SMS is sent from")>
    Public Property SMSFrom As String

    <Category("SMS Settings"), Display(Description:="The URL where the updates to SMSs will be sent in the case the status of the message changes")>
    Public Property SMSCallbackURL As String

    <Category("SMS Settings"), Display(Description:="Determines the responses we can receive")>
    Public Property SMSReportMask As Integer

#End Region

#Region "System Checks"

    <Category("System Checks"), Display(Description:="Check Query Email Address")>
    Public Property EmailAddress As String = ""

#End Region

    Public Overrides ReadOnly Property Description As String
      Get
        Return "Correspondence Settings"
      End Get
    End Property

    Public Overrides ReadOnly Property Name As String
      Get
        Return "Correspondence Settings"
      End Get
    End Property

  End Class

End Namespace
