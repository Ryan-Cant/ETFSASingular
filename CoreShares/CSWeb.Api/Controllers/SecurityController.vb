Imports System.Net
Imports System.Web.Http
Imports CSLib.Security
Imports System.Net.Http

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
  ''' Method used to get authentication token required for any requests that require authentication.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <AllowAnonymous>
  Public Function Login(<FromBody> ByVal LoginDetails As Api.Models.LoginDetails) As LoginResult

    'Public Function Login(UserName As String, Password As String) As LoginResult

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    If Singular.Misc.IsNullNothingOrEmpty(LoginDetails.UserName) OrElse Singular.Misc.IsNullNothingOrEmpty(LoginDetails.Password) Then
      Throw New HttpResponseException(HttpStatusCode.BadRequest)
    End If

    'Login 
    ''Singular.Encryption.GetStringHash(Password, True)},
    If Singular.Web.Security.WebPrinciple(Of CSLib.Security.CSIdentity).Login(
        New Singular.Security.IdentityCriterea With {.Username = LoginDetails.UserName, .Password = LoginDetails.Password},
        Singular.Web.Security.AuthType.HTTPHeader) Then

      Dim Ident As Singular.Web.Security.IWebIdentity = Singular.Web.Security.GetPrinciple.Identity

      Dim ExpiryDate As Date = Now.AddHours(1)

      Return New LoginResult() With {.AuthToken = Ident.GetAuthToken(ExpiryDate), .ExpiryDate = ExpiryDate}

    Else
      Throw New HttpResponseException(HttpStatusCode.Unauthorized)

    End If

  End Function

  ''' <summary>
  ''' Method used to request a Verification email in order to register a new Investor.
  ''' A new Email will be sent if the registration is still pending confirmation.
  ''' If the email address links to a registered user, the registration will fail.
  ''' </summary>
  ''' <param name="RegisterModel"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <AllowAnonymous, HttpPost()>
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
          If .ErrorText.Contains("User already registered") Then
            CSLib.Integration.InvestorIntegration.SendUserAlreadyRegisteredEmail(RegisterModel.EmailAddress)
          End If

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

  '' PUT api/Register
  ' ''' <summary>
  ' ''' !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
  ' ''' Temporary method used to Override the Email Verification process.
  ' ''' This will not be included in the final API.
  ' ''' !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
  ' ''' </summary>
  ' ''' <param name="EmailAddress"></param>
  ' ''' <returns></returns>
  ' ''' <remarks></remarks>
  '<AllowAnonymous>
  'Public Function ActivateRegistation(ByVal EmailAddress As String) As APIResponse


  '  Dim cProc As New Singular.CommandProc("[updProcs].[updRegistration]")
  '  cProc.Parameters.AddWithValue("@EmailAddress", EmailAddress)
  '  cProc.CommandType = CommandType.StoredProcedure
  '  cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
  '  cProc = cProc.Execute()

  '  Dim Response As New APIResponse()
  '  'Response.GUID = guid
  '  Response.ObjectType = "RegistrationActivation"

  '  If cProc.DataRow(0) = 0 Then
  '    Response.Success = False

  '    Dim ae = New APIValidationMessage()
  '    ae.Detail = cProc.DataRow(1).ToString
  '    ae.PrimaryProperty = "RegistrationActivation"
  '    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
  '    ApiErrorList.Add(ae)
  '    Response.APIValidationMessageList = ApiErrorList

  '  Else
  '    Response.Success = True
  '  End If

  '  Return Response

  'End Function

  ''' <summary>
  ''' This method accepts the query string that is included in the URL that is emailed to the user.
  ''' If the Query String is valid and matches a Registration request that is pending Verification, the request will be Verified.
  ''' Once this step is complete, the Investor can log in.
  ''' </summary>
  ''' <param name="QueryString"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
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

  ''' <summary>
  ''' Generates a Forgot password email to the specified email address.
  ''' The email will contain a URL that will redirect the user to a page where they are able to reset their password.
  ''' </summary>
  ''' <param name="ForgotPasswordModel"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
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

  ''' <summary>
  ''' Method used to reset an Investor's Password.
  ''' This method requires the Query String that is included in the URL supplied in the Forgot Password Email, as well as the new Password.
  ''' </summary>
  ''' <param name="UpdatePasswordModel"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <AllowAnonymous>
  Public Function UpdatePassword(<FromBody> ByVal UpdatePasswordModel As Api.Models.UpdatePassword) As APIResponse

    Dim Response As New APIResponse()
    Response.ObjectType = "UpdatePassword"
    Dim Message As String = ""
    Singular.Security.PasswordPolicy.ValidatePassword(UpdatePasswordModel.NewPassword, Message)
    If Message <> "" Then
      Dim ae = New APIValidationMessage()
      ae.Detail = Message
      ae.PrimaryProperty = "UpdatePassword"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
      Response.Success = False
      Return Response
    End If

    ' Verify Email Address

    Dim cProc As New Singular.CommandProc("[cmdProcs].[cmdUpdatePassword]")
    cProc.Parameters.AddWithValue("@QueryString", UpdatePasswordModel.QueryString)
    cProc.Parameters.AddWithValue("@NewPassword", UpdatePasswordModel.NewPassword)
    cProc.CommandType = CommandType.StoredProcedure
    cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    cProc = cProc.Execute()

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



  '<AllowAnonymous>
  'Public Function ThrowException(ByVal ThrowEx As Boolean) As APIResponse

  '  'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
  '  'APIHelpers.AddCustomResponseHeaders(HttpResponse)

  '  If ThrowEx Then
  '    Throw New HttpResponseException(HttpStatusCode.Conflict)
  '  Else
  '    Return New APIResponse()
  '  End If

  'End Function



  ' ''' <summary>
  ' ''' !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! FOR TESTING ONLY !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
  ' ''' MUST BE REMOVED FROM LIVE BUILD
  ' ''' </summary>
  ' ''' <param name="EmailAddress"></param>
  ' ''' <returns></returns>
  ' ''' <remarks></remarks>
  '<AllowAnonymous>
  'Public Function ClearInvestorData(ByVal EmailAddress As String) As APIResponse


  '  Dim cProc As New Singular.CommandProc("[cmdProcs].[cmdDeleteAllInvestorData]")
  '  cProc.Parameters.AddWithValue("@EmailAddress", EmailAddress)
  '  cProc.CommandType = CommandType.StoredProcedure
  '  cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
  '  cProc = cProc.Execute()

  '  Dim Response As New APIResponse()
  '  'Response.GUID = guid
  '  Response.ObjectType = "CleanAllInvestorData"

  '  If Singular.Misc.IsNullNothingOrEmpty(cProc.DataRow(0)) OrElse cProc.DataRow(0) = 0 Then

  '    Response.Success = False

  '    Dim ae = New APIValidationMessage()
  '    ae.Detail = "No Investor linked to Email Address: " + EmailAddress
  '    ae.PrimaryProperty = "CleanAllInvestorData"
  '    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
  '    ApiErrorList.Add(ae)
  '    Response.APIValidationMessageList = ApiErrorList

  '  Else
  '    Response.Success = True
  '  End If

  '  'cProc.Dispose()
  '  Return Response

  'End Function


End Class