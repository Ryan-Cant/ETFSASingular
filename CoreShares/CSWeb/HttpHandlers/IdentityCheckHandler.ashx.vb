Imports System.Web
Imports System.Web.Services

Public Class IdentityCheckHandler
  Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

    context.Response.ContentType = "text/plain"
    context.Response.WriteFile("log.txt")
    'context.Response.Write("Hello World!")


  End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class