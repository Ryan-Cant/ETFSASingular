
Namespace API.ThisIsMe

  Public Class CallBacks

    Public Class Info
      Public Property update_from As String
      Public Property update_to As String
      Public Property update_type As String
      Public Property [module] As String
      Public Property tim_id As String
    End Class

    Public Class VerificationStatusChange
      Public Property info As Info
      Public Property timestamp As DateTime
      Public Property triggered_alert As String
      Public Property tim_id As String
      Public Property [module] As String
    End Class

  End Class

End Namespace