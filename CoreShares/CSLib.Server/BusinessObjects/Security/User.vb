Namespace Security

  <Serializable>
  Public Class User
    Inherits Singular.Security.UserBase(Of User)

    Protected Overrides ReadOnly Property UserNameParamName As String
      Get
        Return "@UserName"
      End Get
    End Property

    Protected Overrides ReadOnly Property SurnameParamName As String
      Get
        Return "@LastName"
      End Get
    End Property

    'Protected Overrides Sub AddCustomPasswordRule()
    '  'Add custom password rule.
    '  BusinessRules.AddRule(New PasswordRule(PasswordProperty, UserIDProperty))
    'End Sub

    Public Shared Function NewUser() As User

      Return DataPortal.CreateChild(Of User)()

    End Function

  End Class


End Namespace

