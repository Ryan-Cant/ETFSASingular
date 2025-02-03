Public Class Global_asax
  Inherits Singular.Web.ApplicationSettings(Of ET.Lib.Security.ETIdentity)

  Overrides Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
    ' Fires at the beginning of each request
    Dim newCI As System.Globalization.CultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture.Clone()
    newCI.NumberFormat.CurrencyDecimalSeparator = "."
    newCI.NumberFormat.NumberDecimalSeparator = "."
    newCI.NumberFormat.PercentDecimalSeparator = "."
    newCI.NumberFormat.NumberGroupSeparator = " "

    System.Threading.Thread.CurrentThread.CurrentCulture = newCI

    newCI = System.Threading.Thread.CurrentThread.CurrentUICulture.Clone()
    newCI.NumberFormat.CurrencyDecimalSeparator = "."
    newCI.NumberFormat.NumberDecimalSeparator = "."
    newCI.NumberFormat.PercentDecimalSeparator = "."
    newCI.NumberFormat.NumberGroupSeparator = " "

  End Sub

  Protected Overrides Sub ApplicationSetup()

    'Set the Common Data Reset Time
    ET.Lib.CommonData.DefaultLifeTime = New TimeSpan(1, 0, 0)
    'Initialise Common Data Application Scope Lists
    ET.Lib.CommonData.GetCachedLists()

    Dim newCI As System.Globalization.CultureInfo = System.Threading.Thread.CurrentThread.CurrentCulture.Clone()
    newCI.NumberFormat.CurrencyDecimalSeparator = "."
    newCI.NumberFormat.NumberDecimalSeparator = "."
    newCI.NumberFormat.PercentDecimalSeparator = "."
    newCI.NumberFormat.NumberGroupSeparator = " "

    System.Threading.Thread.CurrentThread.CurrentCulture = newCI

    newCI = System.Threading.Thread.CurrentThread.CurrentUICulture.Clone()
    newCI.NumberFormat.CurrencyDecimalSeparator = "."
    newCI.NumberFormat.NumberDecimalSeparator = "."
    newCI.NumberFormat.PercentDecimalSeparator = "."
    newCI.NumberFormat.NumberGroupSeparator = " "

    System.Threading.Thread.CurrentThread.CurrentUICulture = newCI

    Singular.Web.Controls.DefaultButtonStyle = Singular.Web.ButtonStyle.Bootstrap
    Singular.Web.Controls.DefaultButtonPostBackType = Singular.Web.PostBackType.Ajax
    Singular.Web.Controls.DefaultDropDownType = Singular.DataAnnotations.DropDownWeb.SelectType.Combo
    Singular.SystemSettings.RegisterSettingsClass(Of ET.Lib.SystemSettings.GeneralSettings)()
    Singular.SystemSettings.RegisterSettingsClass(Of ET.Lib.SystemSettings.APISettings)()
    Singular.SystemSettings.RegisterSettingsClass(Of ET.Lib.SystemSettings.CorrespondenceSettings)()
    Singular.SystemSettings.RegisterSettingsClass(Of ET.Lib.SystemSettings.CodeFuncAPISettings)()
    Singular.Documents.Settings.DocumentHashesEnabled = True
    ET.Lib.Documents.DocumentHelper.Setup()

    'Set Default mail credentials for email sending
    Singular.Emails.MailSettings.DefaultCredential = New Singular.Emails.SingularMailSettings.MailCredential() With {.FromServer = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).OutgoingMailServer,
                                                                       .FromAddress = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).OutgoingMailAddress,
                                                                       .FromPassword = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).GetDecryptedOutgoingMailPassword,
                                                                       .FromAccount = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername}

    Singular.SmsSending.SmsSender.SMSProvider = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings).SMSGateway

    Dim cellFindSettings As Singular.SmsSending.CellfindSettings = CType(Singular.SmsSending.SmsSender.Settings, Singular.SmsSending.CellfindSettings)
    Dim correspondenceSettings = Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.CorrespondenceSettings)

    cellFindSettings.UserName = correspondenceSettings.UserName
    cellFindSettings.Password = correspondenceSettings.Password
    cellFindSettings.ClientReference = correspondenceSettings.SMSClientReference
    cellFindSettings.From = correspondenceSettings.SMSFrom
    cellFindSettings.CallbackURL = correspondenceSettings.SMSCallbackURL
    cellFindSettings.ReportMask = correspondenceSettings.SMSReportMask

    Singular.Security.PasswordPolicy = New Singular.Security.PasswordPolicyDefinition With {.MinPasswordLength = 8,
                                                                                            .MaxPasswordLength = 100,
                                                                                            .PasswordExpiryDays = 0,
                                                                                            .MonthsPasswordNeedsToBeUnique = 0,
                                                                                            .WarningPasswordExpiresDays = 0,
                                                                                            .AllowConsecutiveCharacters = True
                                                                                            }

    'Singular.Security.PasswordPolicy.MinPasswordLength = 8

    Singular.Reporting.Dynamic.Settings.DropDowns.DatabaseSchema = "DropDowns"

    Singular.CSLALib.ContextInfo.SetContextInfo = True
  End Sub

  Public Overrides Sub Application_Start(sender As Object, e As EventArgs)
    MyBase.Application_Start(sender, e)
    Singular.Reporting.ProjectReportHierarchy = New ET.Reports.ETReportHierarchy

  End Sub
  Overrides Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
    MyBase.Session_Start(sender, e)

    'Initialise Common Data Session Scope Lists
    ET.Lib.CommonData.InitialiseSessionLists()
  End Sub

  Protected Sub Application_PreSendRequestHeaders()
    Response.Headers.Remove("Server")
    Response.Headers.Remove("X-AspNet-Version")
    Response.Headers.Remove("X-AspNetMvc-Version")
  End Sub

End Class
