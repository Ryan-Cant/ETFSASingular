Public Class Users
  Inherits Singular.Web.PageBase(Of UsersVM)

End Class

Public Class UsersVM
  Inherits Singular.Web.Security.UsersVM(Of UsersVM, CSLib.Security.UserList, CSLib.Security.User)

  Protected Overrides Function GetUserList() As CSLib.Security.UserList
    Return Csla.DataPortal.Fetch(Of CSLib.Security.UserList)(New CSLib.Security.UserList.BaseCriteria)
  End Function

 

End Class
