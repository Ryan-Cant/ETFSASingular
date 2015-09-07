Public Class _Default
  Inherits CSPageBase(Of CSEmptyViewModel)

  Public Sub New()

    Dim x As CSLib.ThisIsMe.AuthenticationResponse = CSLib.ThisIsMe.Authenticate

  End Sub

End Class
