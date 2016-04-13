' Note: For instructions on enabling IIS6 or IIS7 classic mode, 
' visit http://go.microsoft.com/?LinkId=9394802
Imports System.Web.Http
Imports System.Web.Optimization


Public Class WebApiApplication
  Inherits System.Web.HttpApplication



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

    GlobalConfiguration.Configuration.Formatters.Add(New FileMediaFormatter)


    'Set Default mail credentials for email sending
    Singular.Emails.MailSettings.DefaultCredential = New Singular.Emails.SingularMailSettings.MailCredential() With {.FromServer = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailServer,
                                                                       .FromAddress = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailAddress,
                                                                       .FromPassword = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).GetDecryptedOutgoingMailPassword,
                                                                       .FromAccount = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).OutgoingMailUsername}



    Singular.SmsSending.SmsSender.SMSProvider = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).SMSGateway
    Dim Settings As New Singular.SmsSending.ClickatellSettings
    Settings.ApiID = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).SenderID
    Settings.UserName = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).UserName
    Settings.Password = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).Password
    Singular.SmsSending.SmsSender.Settings = Settings


  End Sub

  'Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
  '  Singular.Web.WebError.HandleApplicationError()
  'End Sub

  'Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)

  'End Sub
End Class