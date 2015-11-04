Public Class Register

  Public Property RegistrationID As String
  Public Property FirstName As String
  Public Property Surname As String
  Public Property EmailAddress As String
  Public Property CellNo As String
  'Public Property Password As String

End Class

Public Class RegistrationResponse

  Public Property Register As Register
  Public Property RegisterErrorList As List(Of RegisterError)

End Class

Public Class RegisterError

  Public Property Rule As String
  Public Property Description As String
  Public Property RegisterProperty As String

End Class
