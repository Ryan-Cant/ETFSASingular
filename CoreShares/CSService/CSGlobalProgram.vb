Public Class CSGlobalProgram
  Inherits Singular.Service.ScheduleProgramBase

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
    WriteProgress("Global Timer up")
  End Sub

End Class
