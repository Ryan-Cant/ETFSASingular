// Note: For instructions on enabling IIS6 or IIS7 classic mode, 
// visit http://go.microsoft.com/?LinkId=9394802
namespace ET.Api
{
  using System;
  using System.Configuration;
  using System.Web;
  using System.Web.Mvc;
  using System.Web.Routing;
  using global::System.Web.Http;
  using global::System.Web.Optimization;
  using Newtonsoft.Json;
  using Newtonsoft.Json.Serialization;

  public class WebApiApplication : HttpApplication
  {
    public void Application_BeginRequest(object sender, EventArgs e)
    {
      System.Globalization.CultureInfo newCI = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentCulture.Clone();
      newCI.NumberFormat.CurrencyDecimalSeparator = ".";
      newCI.NumberFormat.NumberDecimalSeparator = ".";
      newCI.NumberFormat.PercentDecimalSeparator = ".";
      newCI.NumberFormat.NumberGroupSeparator = " ";

      System.Threading.Thread.CurrentThread.CurrentCulture = newCI;

      newCI = (System.Globalization.CultureInfo)System.Threading.Thread.CurrentThread.CurrentUICulture.Clone();
      newCI.NumberFormat.CurrencyDecimalSeparator = ".";
      newCI.NumberFormat.NumberDecimalSeparator = ".";
      newCI.NumberFormat.PercentDecimalSeparator = ".";
      newCI.NumberFormat.NumberGroupSeparator = " ";
    }

    public void Application_Start()
    {
      Singular.Settings.SetConnectionString(ConfigurationManager.ConnectionStrings["DataAccess"].ConnectionString);

      AreaRegistration.RegisterAllAreas();

      GlobalConfiguration.Configure(WebApiConfig.Register);
      FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters); // GlobalFilters.Filters
      RouteConfig.RegisterRoutes(RouteTable.Routes);
      BundleConfig.RegisterBundles(BundleTable.Bundles);

      Singular.Encryption.Initialise(Environment.MachineName);

      Singular.Web.WebError.SupportsWebError = true;
      Singular.Documents.Settings.DocumentHashesEnabled = true;
      Lib.Documents.DocumentHelper.Setup();

      GlobalConfiguration.Configuration.Formatters.Insert(0, new Api.FileMediaFormatter());
      GlobalConfiguration.Configuration.Formatters.Insert(0, new Api.ResponseMediaFormatter());

      var json = GlobalConfiguration.Configuration.Formatters.JsonFormatter;
      //json.UseDataContractJsonSerializer = true;
      json.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
      json.SerializerSettings.PreserveReferencesHandling = PreserveReferencesHandling.Objects;
      json.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Serialize;

      // Set Default mail credentials for email sending
      Singular.Emails.MailSettingsModule.MailSettings.DefaultCredential = new Singular.Emails.SingularMailSettings.MailCredential()
      {
        FromServer = Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CorrespondenceSettings>().OutgoingMailServer,
        FromAddress = Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CorrespondenceSettings>().OutgoingMailAddress,
        FromPassword = Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CorrespondenceSettings>().GetDecryptedOutgoingMailPassword(),
        FromAccount = Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CorrespondenceSettings>().OutgoingMailUsername
      };

      Singular.SmsSending.SmsSender.SMSProvider = Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CorrespondenceSettings>().SMSGateway;
      var smsSettings = (Singular.SmsSending.CellfindSettings)Singular.SmsSending.SmsSender.Settings;
      var correspondenceSettings = Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CorrespondenceSettings>();

      smsSettings.UserName = correspondenceSettings.UserName;
      smsSettings.Password = correspondenceSettings.Password;
      smsSettings.ClientReference = correspondenceSettings.SMSClientReference;
      smsSettings.From = correspondenceSettings.SMSFrom;
      smsSettings.CallbackURL = correspondenceSettings.SMSCallbackURL;
      smsSettings.ReportMask = correspondenceSettings.SMSReportMask;

      Singular.Security.Security.PasswordPolicy = new Singular.Security.PasswordPolicyDefinition()
      {
        MinPasswordLength = 8,
        MaxPasswordLength = 100,
        PasswordExpiryDays = 0,
        MonthsPasswordNeedsToBeUnique = 0,
        WarningPasswordExpiresDays = 0,
        AllowConsecutiveCharacters = true
      };

      Singular.CSLALib.CSLALib.ContextInfo.SetContextInfo = true;
    }

    protected void Application_PreSendRequestHeaders()
    {
      this.Response.Headers.Remove("Server");
      this.Response.Headers.Remove("X-AspNet-Version");
      this.Response.Headers.Remove("X-AspNetMvc-Version");
    }

    protected void Application_AuthenticateRequest()
    {
      Singular.Web.Security.WebPrinciple<Lib.Security.ETIdentity>.InitialiseRequest(this.Context);
    }

    // Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
    // Singular.Web.WebError.HandleApplicationError()
    // End Sub

    // Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)

    // End Sub
  }
}