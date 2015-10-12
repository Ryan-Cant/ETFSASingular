Imports Csla
Public Class CSIdentity
  Inherits Singular.Web.Security.WebIdentity(Of CSIdentity)

  Protected Overrides Sub SetupSqlCommand(cmd As SqlClient.SqlCommand, Criteria As Singular.Security.IdentityCriterea)

    Dim wp As New System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent())

    cmd.CommandText = "CmdProcs.WebLogin"


  End Sub


End Class
