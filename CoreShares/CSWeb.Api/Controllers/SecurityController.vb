Imports System.Net
Imports System.Web.Http
Imports CSLib.Security

''' <summary>
''' handles security related issues.
''' </summary>
''' <remarks></remarks>
Public Class SecurityController
  Inherits ApiController

  Public Class LoginResult
    Public Property AuthToken As String
    Public Property ExpiryDate As Date
  End Class

  ''' <summary>
  ''' Method used to get authentication token
  ''' </summary>
  ''' <param name="UserName"></param>
  ''' <param name="Password"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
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

      Dim ExpiryDate As Date = Now.AddHours(1)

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
    Try

      Dim Reg As New CSLib.Security.Registration()

      APIHelpers.BuildObjectFromModel(Reg, RegisterModel)

      'With Reg
      '  .Guid = RegisterModel.Guid
      '  .FirstName = RegisterModel.FirstName
      '  .Surname = RegisterModel.Surname
      '  .EmailAddress = RegisterModel.EmailAddress
      '  .Password = RegisterModel.Password
      'End With

      Dim Response As New APIResponse()
      Response.GUID = Reg.Guid
      Response.ObjectType = RegisterModel.GetType.Name
      
      Dim Save As Singular.SaveHelper = Reg.TrySave(GetType(CSLib.Security.RegistrationList))

      With Save
        Response.Success = .Success
        Response.ObjectType = "Registration"
        Dim NewReg As CSLib.Security.Registration = Save.SavedObject
        If Not .Success Then

          'If .Error IsNot Nothing AndAlso (Not TypeOf .Error Is Csla.DataPortalException OrElse .ErrorText <> "") Then
          '  'Throw .Error
          '  Throw New HttpException(403, "User Registration Failed")
          'End If

          Dim ae = New APIValidationMessage()
          ae.Detail = .ErrorText
          ae.PrimaryProperty = "Registration"
          Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
          ApiErrorList.Add(ae)
          Response.APIValidationMessageList = ApiErrorList
        Else

          If Not CSLib.Integration.InvestorIntegration.GenerateRegistrationEmail(NewReg) Then

            ' Throw New HttpException(500, "Verification Email not sent")
            Dim ae = New APIValidationMessage()
            ae.Detail = "Verification Email not sent"
            ae.PrimaryProperty = "Registration"
            Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
            ApiErrorList.Add(ae)
            Response.APIValidationMessageList = ApiErrorList

          End If

        End If
      End With

      Return Response

    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Function

  ' PUT api/Register
  <AllowAnonymous>
  Public Function ActivateRegistation(ByVal EmailAddress As String) As APIResponse


    Dim cProc As New Singular.CommandProc("[updProcs].[updRegistration]")
    cProc.Parameters.AddWithValue("@EmailAddress", EmailAddress)
    cProc.CommandType = CommandType.StoredProcedure
    cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    cProc = cProc.Execute()

    Dim Response As New APIResponse()
    'Response.GUID = guid
    Response.ObjectType = "RegistrationActivation"

    If cProc.DataRow(0) = 0 Then
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = cProc.DataRow(1).ToString
      ae.PrimaryProperty = "RegistrationActivation"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList

    Else
      Response.Success = True
    End If

    Return Response

  End Function


  <AllowAnonymous>
  Public Function ActivateRegistationEmail(ByVal QueryString As String) As APIResponse

    ' Verify Email Address

    Dim cProc As New Singular.CommandProc("[updProcs].[updRegistration]")
    cProc.Parameters.AddWithValue("@QueryString", Uri.EscapeDataString(QueryString))
    cProc.CommandType = CommandType.StoredProcedure
    cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    cProc = cProc.Execute()

    Dim Response As New APIResponse()
    'Response.GUID = guid
    Response.ObjectType = "RegistrationActivation"

    If cProc.DataRow(0) = 0 Then
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = cProc.DataRow(1).ToString
      ae.PrimaryProperty = "RegistrationActivation"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList

    Else
      Response.Success = True
    End If

    Return Response

  End Function


  <AllowAnonymous>
  Public Function ForgotPassword(<FromBody> ByVal ForgotPasswordModel As Api.Models.ForgotPassword) As APIResponse


    Dim Response As New APIResponse()

    If Not CSLib.Integration.InvestorIntegration.GenerateForgotPasswordEmail(ForgotPasswordModel.EmailAddress) Then
      Dim ae = New APIValidationMessage()
      ae.Detail = "Forgot Password Email not sent"
      ae.PrimaryProperty = "ForgotPassword"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
    Else
      Response.Success = True
    End If

    Return Response

  End Function

  <AllowAnonymous>
  Public Function UpdatePassword(<FromBody> ByVal UpdatePasswordModel As Api.Models.UpdatePassword) As APIResponse

    ' Verify Email Address

    Dim cProc As New Singular.CommandProc("[cmdProcs].[cmdUpdatePassword]")
    cProc.Parameters.AddWithValue("@QueryString", UpdatePasswordModel.QueryString)
    cProc.Parameters.AddWithValue("@NewPassword", UpdatePasswordModel.NewPassword)
    cProc.CommandType = CommandType.StoredProcedure
    cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    cProc = cProc.Execute()

    Dim Response As New APIResponse()
    'Response.GUID = guid
    Response.ObjectType = "UpdatePassword"

    If cProc.DataRow(0) = 0 Then
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = cProc.DataRow(1).ToString
      ae.PrimaryProperty = "UpdatePassword"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList

    Else
      Response.Success = True
    End If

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