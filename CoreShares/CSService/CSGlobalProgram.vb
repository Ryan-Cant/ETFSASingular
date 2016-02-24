Public Class CSGlobalProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(3, "Global Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    Return True
  End Function

  Protected Overrides Sub TimeUp()
    'fetch unsent trades and send them to Global
  End Sub

End Class
