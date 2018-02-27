' Note: For instructions on enabling IIS6 or IIS7 classic mode, 
' visit http://go.microsoft.com/?LinkId=9394802
Imports System.Web.Http
Imports System.Web.Optimization


Public Class WebApiApplication
  Inherits System.Web.HttpApplication

  Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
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

  Sub Application_Start()

    Singular.Settings.SetConnectionString(System.Configuration.ConfigurationManager.ConnectionStrings("DataAccess").ConnectionString)

    AreaRegistration.RegisterAllAreas()

    WebApiConfig.Register(GlobalConfiguration.Configuration)
    FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters) 'GlobalFilters.Filters
    RouteConfig.RegisterRoutes(RouteTable.Routes)
    BundleConfig.RegisterBundles(BundleTable.Bundles)

    Singular.Encryption.Initialise(System.Environment.MachineName)

    Singular.Web.WebError.SupportsWebError = True
    Singular.Documents.Settings.DocumentHashesEnabled = True

    GlobalConfiguration.Configuration.Formatters.Insert(0, New FileMediaFormatter)
    GlobalConfiguration.Configuration.Formatters.Insert(0, New ResponseMediaFormatter)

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


    Singular.Security.PasswordPolicy = New Singular.Security.PasswordPolicyDefinition With {.MinPasswordLength = 8,
                                                                                        .MaxPasswordLength = 100,
                                                                                        .PasswordExpiryDays = 0,
                                                                                        .MonthsPasswordNeedsToBeUnique = 0,
                                                                                        .WarningPasswordExpiresDays = 0,
                                                                                        .AllowConsecutiveCharacters = True
                                                                                        }

    Response.Cache.SetNoStore()

  End Sub

  Protected Sub Application_PreSendRequestHeaders()
    Response.Headers.Remove("Server")
    Response.Headers.Remove("X-AspNet-Version")
    Response.Headers.Remove("X-AspNetMvc-Version")
  End Sub

  'Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
  '  Singular.Web.WebError.HandleApplicationError()
  'End Sub

  'Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)

  'End Sub
End Class