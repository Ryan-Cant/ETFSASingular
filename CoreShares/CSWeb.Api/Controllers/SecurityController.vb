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

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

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

  ' POST api/Register
  <AllowAnonymous>
  Public Function Register(<FromBody> ByVal RegisterModel As Api.Models.Registration) As APIResponse

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Dim Reg As New CSLib.Security.Registration()

    With Reg
      .Guid = RegisterModel.Guid
      .FirstName = RegisterModel.FirstName
      .Surname = RegisterModel.Surname
      .EmailAddress = RegisterModel.EmailAddress
      .Password = RegisterModel.Password
    End With

    Dim Response As New APIResponse()

    With Reg.TrySave(GetType(CSLib.Security.RegistrationList))
      Response.GUID = Reg.Guid
      Response.ObjectType = RegisterModel.GetType.Name
      Response.Success = .Success
      If Not .Success Then

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
        APIHelpers.BuildErrorLists(ApiErrorList, Reg)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With

    Return Response

  End Function

  ' PUT api/Register
  <AllowAnonymous>
  Public Function ActivateRegistation(ByVal guidString As String) As APIResponse

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Dim guid As Guid = guid.Parse(guidString)
    Dim RegistrationList As CSLib.Security.RegistrationList = CSLib.Security.RegistrationList.GetRegistrationList(guid)
    Dim Registration As CSLib.Security.Registration

    Registration = RegistrationList(0)

    'APIHelpers.BuildObjectFromModel(Registration, RegisterModel)

    Dim Response As New APIResponse()

    Dim Save As Singular.SaveHelper = Registration.TrySave(GetType(CSLib.Security.RegistrationList))
    With Save
      Response.GUID = Registration.Guid
      Response.ObjectType = Registration.GetType.Name
      Response.Success = .Success
      If Not .Success Then

        If .Error IsNot Nothing Then
          Throw .Error
        End If

        Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
        APIHelpers.BuildErrorLists(ApiErrorList, Registration)

        Response.APIValidationMessageList = ApiErrorList
      End If
    End With

    Return Response

  End Function

  <AllowAnonymous>
  Public Function ThrowException(ByVal ThrowEx As Boolean) As APIResponse

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    If ThrowEx Then
      Throw New HttpResponseException(HttpStatusCode.Conflict)
    Else
      Return New APIResponse()
    End If

  End Function


End Class