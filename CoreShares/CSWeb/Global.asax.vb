Imports System.Web.SessionState

Public Class Global_asax
  Inherits Singular.Web.ApplicationSettings(Of CSLib.Security.CSIdentity)

  Protected Overrides Sub ApplicationSetup()

    'Set the Common Data Reset Time
    CSLib.CommonData.DefaultLifeTime = New TimeSpan(1, 0, 0)
    'Initialise Common Data Application Scope Lists
    CSLib.CommonData.GetCachedLists()

    Singular.Web.Controls.DefaultButtonStyle = Singular.Web.ButtonStyle.Bootstrap
    Singular.Web.Controls.DefaultButtonPostBackType = Singular.Web.PostBackType.Ajax
    Singular.Web.Controls.DefaultDropDownType = Singular.DataAnnotations.DropDownWeb.SelectType.Combo
    Singular.SystemSettings.RegisterSettingsClass(Of CSLib.SystemSettings.GeneralSettings)()
    Singular.SystemSettings.RegisterSettingsClass(Of CSLib.SystemSettings.APISettings)()
    Singular.SystemSettings.RegisterSettingsClass(Of CSLib.SystemSettings.CorrespondenceSettings)()
    Singular.SystemSettings.RegisterSettingsClass(Of CSLib.SystemSettings.CodeFuncAPISettings)()
    Singular.Documents.Settings.DocumentHashesEnabled = True


    'Set Default mail credentials for email sending
    Singular.Emails.MailSettings.DefaultCredential = New Singular.Emails.SingularMailSettings.MailCredential() With {.FromServer = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailServer,
                                                                       .FromAddress = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailAddress,
                                                                       .FromPassword = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).GetDecryptedOutgoingMailPassword,
                                                                       .FromAccount = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername}

    Singular.SmsSending.SmsSender.SMSProvider = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).SMSGateway
    Select Case Singular.SmsSending.SmsSender.SMSProvider
      Case Singular.SmsSending.SMSProviderType.Clickatell
        CType(Singular.SmsSending.SmsSender.Settings, Singular.SmsSending.ClickatellSettings).ApiID = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).SenderID
    End Select
    Singular.SmsSending.SmsSender.Settings.UserName = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).UserName
    Singular.SmsSending.SmsSender.Settings.Password = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).Password

  End Sub

  Public Overrides Sub Application_Start(sender As Object, e As EventArgs)
    MyBase.Application_Start(sender, e)
    Singular.Reporting.ProjectReportHierarchy = New CSReports.CSReportHierarchy

  End Sub
  Overrides Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
    MyBase.Session_Start(sender, e)

    'Initialise Common Data Session Scope Lists
    CSLib.CommonData.InitialiseSessionLists()
  End Sub

End Class
