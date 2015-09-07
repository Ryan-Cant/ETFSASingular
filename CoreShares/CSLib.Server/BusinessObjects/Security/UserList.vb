Namespace Security

  <Serializable>
  Public Class UserList
    Inherits Singular.Security.UserListBase(Of UserList, User)

    Public Shared Function NewUserList() As UserList

      Return DataPortal.Create(Of UserList)()

    End Function

  End Class

End Namespace


