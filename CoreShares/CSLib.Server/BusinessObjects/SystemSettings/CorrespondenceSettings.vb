Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace SystemSettings

  <Serializable>
  Public Class CorrespondenceSettings
    Inherits Singular.SystemSettings.SettingsSection(Of CorrespondenceSettings)

    Protected Const Password_Mask As String = "********"

    <Display(Description:="Outgoing MailServer")>
    Public Property OutgoingMailServer As String = ""

    <Display(Description:="Outgoing Mail Address")>
    Public Property OutgoingMailAddress As String = ""

    <Display(Description:="Outgoing Mail Username")>
    Public Property OutgoingMailUsername As String = ""


    Private mOutgoingMailPassword As String

    <Display(Description:="Outgoing Mail Password"), PasswordPropertyText()>
    Public Property OutgoingMailPassword As String
      Get
        If Me.ReturnUnMaskedPassword Then
          Return mOutgoingMailPassword
        Else
          Return Password_Mask
        End If
      End Get
      Set(ByVal Value As String)
        If Value <> Password_Mask Then
          mOutgoingMailPassword = Value ' = Singular.Encryption.EncryptString(Value)
        End If
      End Set
    End Property

    Public Function GetDecryptedOutgoingMailPassword() As String
      Return mOutgoingMailPassword
      'Return Singular.Encryption.DecryptString(mOutgoingMailPassword)

    End Function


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
