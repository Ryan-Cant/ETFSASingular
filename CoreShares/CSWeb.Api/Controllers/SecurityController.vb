Imports System.Net
Imports System.Web.Http


Public Class SecurityController
  Inherits ApiController

  Public Class LoginResult
    Public Property AuthToken As String
    Public Property ExpiryDate As Date
  End Class

  <AllowAnonymous>
  Public Function Login(UserName As String, Password As String) As LoginResult

    If Singular.Misc.IsNullNothingOrEmpty(UserName) OrElse Singular.Misc.IsNullNothingOrEmpty(Password) Then
      Throw New HttpResponseException(HttpStatusCode.BadRequest)
    End If

    'Login 

    If Singular.Web.Security.WebPrinciple(Of CSIdentity).Login(
        New Singular.Security.IdentityCriterea With {.Username = UserName, .Password = Singular.Encryption.GetStringHash(Password, True)},
        Singular.Web.Security.AuthType.HTTPHeader) Then

      Dim Ident As Singular.Web.Security.IWebIdentity = Singular.Web.Security.GetPrinciple.Identity

      Dim ExpiryDate As Date = Now.AddDays(7)

      Return New LoginResult() With {.AuthToken = Ident.GetAuthToken(ExpiryDate), .ExpiryDate = ExpiryDate}

    Else
      Throw New HttpResponseException(HttpStatusCode.Unauthorized)
    End If

  End Function

  '' GET api/investordetails
  '<AllowAnonymous>
  'Public Function GetValues(UserName As String, Password As String) As test
  '  Return New test With {.Name = "wer", .LastName = "asd"}
  'End Function

End Class