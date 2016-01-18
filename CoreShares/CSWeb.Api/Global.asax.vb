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


  End Sub

  'Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
  '  Singular.Web.WebError.HandleApplicationError()
  'End Sub

  'Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)

  'End Sub
End Class