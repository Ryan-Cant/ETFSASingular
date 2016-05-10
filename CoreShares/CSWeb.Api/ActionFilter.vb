Imports System.Web.Http

Public Class ActionFilter
  Inherits Filters.ActionFilterAttribute

  Public Overrides Sub OnActionExecuted(actionExecutedContext As Filters.HttpActionExecutedContext)
    MyBase.OnActionExecuted(actionExecutedContext)

    Dim ResponseString As String = ""
    ResponseString = actionExecutedContext.Response.Content.ReadAsStringAsync.Status.ToString + "; " + actionExecutedContext.Response.Content.ReadAsStringAsync.Result.ToString

    LogEvent(actionExecutedContext.Request.RequestUri.ToString, actionExecutedContext.Request.Method.ToString, ResponseString)

  End Sub

  Public Overrides Sub OnActionExecuting(actionContext As Controllers.HttpActionContext)
    MyBase.OnActionExecuting(actionContext)

    LogEvent(actionContext.Request.RequestUri.ToString, actionContext.Request.Method.ToString, actionContext.ActionDescriptor.ActionName)

  End Sub


  Public Shared Sub LogEvent(RequestUrl As String, Method As String, OtherData As String) 'As Integer

    ' ToDo: Finish this Sub

    Dim UserID As Integer?
    If Singular.Security.CurrentIdentity IsNot Nothing Then
      UserID = Singular.Security.CurrentIdentity.UserID
    End If

    Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdInsAPIEvent]")
    cProc.Parameters.AddWithValue("@UserID", UserID)
    cProc.Parameters.AddWithValue("@RequestUrl", RequestUrl)
    cProc.Parameters.AddWithValue("@Method", Method)
    cProc.Parameters.AddWithValue("@OtherData", OtherData)
    'cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    cProc = cProc.Execute()

    'Return cProc.DataRowValue

  End Sub

End Class
