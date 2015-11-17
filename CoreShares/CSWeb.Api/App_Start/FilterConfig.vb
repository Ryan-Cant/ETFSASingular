Imports System.Web
Imports System.Web.Mvc

Public Class FilterConfig
  Public Shared Sub RegisterGlobalFilters(ByVal filters As Http.Filters.HttpFilterCollection)
    'filters.Add(New HandleErrorAttribute())
    filters.Add(New AuthorisationFilter())
    filters.Add(New ExceptionFilter())
    filters.Add(New ActionFilter())
  End Sub
End Class