Public Class frmMainMenu

  Private Sub btnUITest_Click(sender As Object, e As EventArgs) Handles btnUITest.Click

    Form1.Show()

  End Sub

  Private Sub btnGlobalAPITest_Click(sender As Object, e As EventArgs) Handles btnGlobalAPITest.Click

    frmGlobalAPITest.Show()

  End Sub

  Private Sub btnSchedulerTest_Click(sender As Object, e As EventArgs) Handles btnSchedulerTest.Click

    Singular.Settings.SetConnectionString("server=singularjhbdev2\sql2012;Integrated Security=true;database=CoreShares;uid=acronwright;password=cronwright")
    Dim x As New CoreShares.Service.CSSMSScheduledProgram()
    x.TestStartSchedule()
    x.TestTimeUp()

  End Sub

End Class