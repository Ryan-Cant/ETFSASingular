Imports System.Web.Http
Imports System.Net.Http

Public Class ExceptionFilter
  Inherits Filters.ExceptionFilterAttribute

  Public Overrides Sub OnException(actionExecutedContext As Filters.HttpActionExecutedContext)
    MyBase.OnException(actionExecutedContext)

    'If Not Singular.Debug.InDebugMode Then

    Dim ErrorPagePath As String = actionExecutedContext.Request.RequestUri.ToString
    Dim ErrorID = Singular.Web.WebError.LogError(actionExecutedContext.Exception, actionExecutedContext.Request.Method.ToString & " " & ErrorPagePath.Substring(ErrorPagePath.LastIndexOf("/") + 1), Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception))

    If TypeOf actionExecutedContext.Exception Is HttpException Then
      actionExecutedContext.Exception = New HttpResponseException(New HttpResponseMessage(CType(actionExecutedContext.Exception, HttpException).GetHttpCode()) With
                                                                  {
                                                                    .Content = New StringContent(CSWeb.Api.Models.Helpers.Serialize(Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception) & " ErrorID: " & ErrorID))
                                                                  })
    Else

      actionExecutedContext.Exception = New HttpResponseException(New HttpResponseMessage(500) With
                                                            {
                                                              .Content = New StringContent("An unhandled error occured. ErrorID: (" & ErrorID & ") : " & Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception))
                                                            })


      'actionExecutedContext.Exception = New Exception("An unhandled error occured (" & ErrorID & ") : " & Singular.Debug.RecurseExceptionMessage(actionExecutedContext.Exception))
    End If

    'End If

    'If TypeOf actionExecutedContext.Exception Is HttpException Then
    'Dim ResponseMessage As New System.Net.Http.HttpResponseMessage(CType(actionExecutedContext.Exception, HttpException).GetHttpCode())
    'actionExecutedContext.Response = ResponseMessage
    '  actionExecutedContext.Exception = New HttpResponseException(New System.Net.Http.HttpResponseMessage(CType(actionExecutedContext.Exception, HttpException).GetHttpCode()) With {.ReasonPhrase = ExceptionMessage})
    'Else
    '  actionExecutedContext.Exception = New Exception(ExceptionMessage)
    'End If

  End Sub

End Class
