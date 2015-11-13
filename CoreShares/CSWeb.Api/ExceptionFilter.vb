Imports System.Web.Http
Imports System.Web.Optimization

Public Class ExceptionFilter
  Inherits Filters.ExceptionFilterAttribute

  Public Overrides Sub OnException(actionExecutedContext As Filters.HttpActionExecutedContext)
    'MyBase.OnException(actionExecutedContext)

    Singular.Web.WebError.HandleApplicationError()

  End Sub

End Class
