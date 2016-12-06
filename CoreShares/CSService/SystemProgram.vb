Public Class SystemProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(1, "System")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("CoreShares System Service Started")
    WriteProgress("Scheduler Version: " & Main.SchedulerVersionNo)
    WriteProgress("Business Layer Version: " & CSLib.CommonData.VersionNo)
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    Return False
  End Function

  Protected Overrides Sub TimeUp()
    WriteProgress("CoreShares System Service running (v" & Main.SchedulerVersionNo & ")")

    Dim cProc As New Singular.CommandProc("[cmdProcs].[cmdClearOldProgramLogs]")
    cProc.CommandType = CommandType.StoredProcedure
    cProc = cProc.Execute()

    WriteProgress("Old Logs Cleared")
  End Sub
End Class
