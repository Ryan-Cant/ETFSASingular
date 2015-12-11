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
    Public Property EnableGlobalAPILogging As Boolean = False

  End Class

End Namespace