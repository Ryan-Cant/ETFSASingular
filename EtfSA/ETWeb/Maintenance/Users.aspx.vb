Public Class Users
  Inherits Singular.Web.PageBase(Of UsersVM)

End Class

Public Class UsersVM
  Inherits Singular.Web.Security.UsersVM(Of UsersVM, ETLib.Security.UserList, ETLib.Security.User)

  Protected Overrides Function GetUserList() As ETLib.Security.UserList
    Return Csla.DataPortal.Fetch(Of ETLib.Security.UserList)(New ETLib.Security.UserList.BaseCriteria)
  End Function

 

End Class
