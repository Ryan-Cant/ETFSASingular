Imports CSLib.HyphenVerification

Public Class StatementScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(6, "Statement Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Statement Service Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Statement Service Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()

    WriteProgress("Statement Email TimeUp")
    Try

      Dim Success = CSLib.Integration.InvestorIntegration.GenerateStatementEmails()
      If Success Then
        WriteProgress("Statements Generated.")
      Else
        WriteProgress("Statements Generation Failed.")
      End If


    Catch ex As Exception
      WriteProgress(String.Format("Error during Statement Generation: {0}", Singular.Debug.RecurseExceptionMessage(ex)))
    End Try


  End Sub

End Class
