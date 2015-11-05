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
    ''Singular.Encryption.GetStringHash(Password, True)},
    If Singular.Web.Security.WebPrinciple(Of CSLib.Security.CSIdentity).Login(
        New Singular.Security.IdentityCriterea With {.Username = UserName, .Password = Password},
        Singular.Web.Security.AuthType.HTTPHeader) Then

      Dim Ident As Singular.Web.Security.IWebIdentity = Singular.Web.Security.GetPrinciple.Identity

      Dim ExpiryDate As Date = Now.AddDays(7)

      Return New LoginResult() With {.AuthToken = Ident.GetAuthToken(ExpiryDate), .ExpiryDate = ExpiryDate}

    Else
      Throw New HttpResponseException(HttpStatusCode.Unauthorized)
    End If

  End Function

  ' GET api/Register
  <AllowAnonymous>
  Public Function Register(FirstName As String, Surname As String, EmailAddress As String, CellNo As String, ThrowError As Boolean) As CSLib.RegistrationResponse

    If ThrowError Then
      Try
        Dim x = Nothing
        Dim xy = x.ToString()
      Catch ex As Exception
        Throw New HttpResponseException(HttpStatusCode.Forbidden)
        'Throw New Exception("Error", ex)
      End Try
    End If

    Dim Registration As New CSLib.Register With {.FirstName = FirstName, .Surname = Surname, .EmailAddress = EmailAddress, .CellNo = CellNo}

    Dim Result = ""

    'Dim RegList As New CSLib.Security.RegistrationList()
    Dim Reg As New CSLib.Security.Registration()

    With Reg
      .FirstName = FirstName
      .Surname = Surname
      .EmailAddress = EmailAddress
      .CellNo = CellNo
    End With

    Dim RegErrorList As List(Of CSLib.RegisterError) = New List(Of CSLib.RegisterError)

    Reg.BuildErrorLists(RegErrorList)

    With Reg.TrySave(GetType(CSLib.Security.RegistrationList))
      If .Success Then
        Reg = CType(.SavedObject, CSLib.Security.Registration)
        Registration.RegistrationID = Reg.RegistrationID
      End If
    End With

    Return New CSLib.RegistrationResponse() With {.Register = Registration, .RegisterErrorList = RegErrorList}

  End Function



End Class