Public Class frmGlobalAPITest

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    CSLib.API.GlobalAPI.GetInvestor()
    'CSLib.API.GlobalAPI.PostPerson()

  End Sub

End Class