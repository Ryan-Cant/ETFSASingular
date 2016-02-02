Public Class IdentityCheckHandler2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    'Me.Request.Form("")

    If String.IsNullOrEmpty(Request.QueryString("response")) Then
      Dim cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", "response empty")
      cmd.Execute()

    Else

      Dim cmd As Singular.CommandProc
      Try

        Context.Response.ContentType = "text/plain"

        'context.Response.Write("Hello World!")
        Using resp As IO.Stream = Context.Request.InputStream
          Using sr As New IO.StreamReader(resp)
            cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", Request.QueryString("response"))
            cmd.Execute()
          End Using
        End Using
        cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", "Done in handler")
        cmd.Execute()
      Catch ex As Exception
        cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", ex.ToString & vbCrLf & ex.Message)
        cmd.Execute()
      End Try
    End If

  End Sub

End Class