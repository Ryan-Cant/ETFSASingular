Imports System.Web.Http
Imports System.Web.Optimization

Public Class ExceptionFilter
  Inherits Filters.ExceptionFilterAttribute

  Public Overrides Sub OnException(actionExecutedContext As Filters.HttpActionExecutedContext)
    'MyBase.OnException(actionExecutedContext)

    Dim ErrorID = Singular.Web.WebError.LogError(actionExecutedContext.Exception, actionExecutedContext.Request.RequestUri.ToString & actionExecutedContext.Request.Method.ToString)

    Dim Current = HttpContext.Current
    
    Current.Response.Clear()
    If Singular.Debug.InDebugMode Then
      Current.Response.Write(Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception))
    Else
      Current.Response.Write("An unhandled error occured: " & ErrorID)
    End If
    If TypeOf actionExecutedContext.Exception Is HttpException Then
      Current.Response.StatusCode = CType(actionExecutedContext.Exception, HttpException).GetHttpCode()
    Else
      Current.Response.StatusCode = 500
    End If

    'Current.Response.Flush()
    'Current.Response.Close()
    'Current.Response.End()

  End Sub

End Class
