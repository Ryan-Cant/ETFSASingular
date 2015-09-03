Namespace Security

  Public Class User
    Inherits Singular.Security.UserBase(Of User)

    Protected Overrides ReadOnly Property UserNameParamName As String
      Get
        Return "@UserName"
      End Get
    End Property

    Protected Overrides Sub AddCustomPasswordRule()
      'Add custom password rule.
    End Sub

  End Class


End Namespace

