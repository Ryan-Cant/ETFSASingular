Public Class CSGlobalProgram
  Inherits Singular.Service.ScheduleProgramBase

  Dim WriteNowAction As Action(Of String) = AddressOf WriteProgress

  Public Sub New()
    MyBase.New(3, "Global Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Global Service Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Global Service Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()
    'fetch unsent trades and send them to Global

    Try
      Dim sender = CSLib.Scheduler.SchedulerTradeRequestList.NewSchedulerTradeRequestList
      sender.SubmitTradesToGlobal(WriteNowAction)
    Catch ex As Exception
      WriteProgress(String.Format("Error during submitting trades: {0}", Singular.Debug.RecurseExceptionMessage(ex)), ProgressType.Failure)
    End Try


  End Sub

End Class
