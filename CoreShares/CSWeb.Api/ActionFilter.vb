Imports System.Web.Http

Public Class ActionFilter
  Inherits Filters.ActionFilterAttribute

  Public Overrides Sub OnActionExecuting(actionContext As Controllers.HttpActionContext)
    MyBase.OnActionExecuting(actionContext)

    'LogEvent(actionContext.ActionDescriptor.ToString)

  End Sub


  Public Shared Sub LogEvent(RequestUrl As String) 'As Integer

    ' ToDo: Finish this Sub

    Dim UserID As Integer?
    If Singular.Security.CurrentIdentity IsNot Nothing Then
      UserID = Singular.Security.CurrentIdentity.UserID
    End If

    Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdInsWebError]")
    cProc.Parameters.AddWithValue("@UserID", UserID)
    cProc.Parameters.AddWithValue("@RequestUrl", RequestUrl)
    'cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    cProc = cProc.Execute()

    'Return cProc.DataRowValue

  End Sub

End Class
