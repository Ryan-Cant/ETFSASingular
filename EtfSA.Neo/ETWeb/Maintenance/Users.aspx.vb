Public Class Users
  Inherits Singular.Web.PageBase(Of UsersVM)

End Class

Public Class UsersVM
  Inherits Singular.Web.Security.UsersVM(Of UsersVM, ET.Lib.Security.UserList, ET.Lib.Security.User)

  Protected Overrides Function GetUserList() As ET.Lib.Security.UserList
    Return Csla.DataPortal.Fetch(Of ET.Lib.Security.UserList)(New ET.Lib.Security.UserList.BaseCriteria)
  End Function

 

End Class
