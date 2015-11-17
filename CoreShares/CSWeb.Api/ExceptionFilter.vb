Imports System.Web.Http

Public Class ExceptionFilter
  Inherits Filters.ExceptionFilterAttribute

  Public Overrides Sub OnException(actionExecutedContext As Filters.HttpActionExecutedContext)
    MyBase.OnException(actionExecutedContext)

    Dim ErrorPagePath As String = actionExecutedContext.Request.RequestUri.ToString

    Dim ErrorID = Singular.Web.WebError.LogError(actionExecutedContext.Exception, actionExecutedContext.Request.Method.ToString & " " & ErrorPagePath.Substring(ErrorPagePath.LastIndexOf("/") + 1))

    Dim Current = HttpContext.Current
    
    If Not Singular.Debug.InDebugMode Then
      If TypeOf actionExecutedContext.Exception Is HttpException Then
        actionExecutedContext.Exception = New Exception(actionExecutedContext.Exception.ToString & " ErrorID: " & ErrorID)
      Else
        actionExecutedContext.Exception = New Exception("An unhandled error occured: " & ErrorID)
      End If
    End If

    If TypeOf actionExecutedContext.Exception Is HttpException Then
      Current.Response.StatusCode = CType(actionExecutedContext.Exception, HttpException).GetHttpCode()
    Else
      Current.Response.StatusCode = 500
    End If

  End Sub

End Class
