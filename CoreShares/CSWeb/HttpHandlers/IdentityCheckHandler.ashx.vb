Imports System.Web
Imports System.Web.Services

Public Class IdentityCheckHandler
  Implements System.Web.IHttpHandler

    Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

    context.Response.ContentType = "text/plain"

    'context.Response.Write("Hello World!")
    Using resp As IO.Stream = context.Request.InputStream
      Using sr As New IO.StreamReader(resp)
        Dim cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", sr.ReadToEnd())
        cmd.Execute()
      End Using
    End Using

  End Sub

    ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class