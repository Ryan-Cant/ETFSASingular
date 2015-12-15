Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Namespace SystemSettings

  <Serializable>
  Public Class GlobalAPISettings
    Inherits Singular.SystemSettings.SettingsSection(Of GeneralSettings)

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

    <Display(Description:="Constant Fee Structure Name")>
    Public Property FeeStructureName As String

  End Class

End Namespace