Public Class IdentityCheckHandler2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    If Not String.IsNullOrEmpty(Request.QueryString("response")) Then
      Dim cmd = New Singular.CommandProc("CmdProcs.cmdStoreHTTPResponse", "@Response", Request.QueryString("response"))
      cmd.Execute()
    End If

  End Sub

End Class