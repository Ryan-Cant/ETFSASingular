Public Class Login
  Inherits ETPageBase(Of ETEmptyViewModel)

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
    RegisterHyperLink.NavigateUrl = "Register.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.QueryString("ReturnUrl"))
    Singular.Reporting.Dynamic.Settings.DropDowns.DatabaseSchema = "DropDowns"
  End Sub

End Class
