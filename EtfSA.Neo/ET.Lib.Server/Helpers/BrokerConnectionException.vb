Public Class BrokerConnectionException
  Inherits Exception

  Public Sub New()
    MyBase.New()
  End Sub

  Public Sub New(Message As String)
    MyBase.New(Message)
  End Sub

  Public Sub New(Message As String, Exception As Exception)
    MyBase.New(Message, Exception)
  End Sub


End Class
