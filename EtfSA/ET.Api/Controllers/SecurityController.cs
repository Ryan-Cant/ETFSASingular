namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Data;
  using System.Net;
  using System.Threading.Tasks;
  using ETLib.Security;
  using Microsoft.AspNetCore.Authorization;
  using Microsoft.AspNetCore.Mvc;
  using Microsoft.VisualBasic;
  using Microsoft.VisualBasic.CompilerServices;

  /// <summary>
  /// handles security related issues.
  /// </summary>
  public class SecurityController : Controller
  {
    public class LoginResult
    {
      public string AuthToken { get; set; }
      public DateTime ExpiryDate { get; set; }
    }

    /// <summary>
    /// Method used to get authentication token required for any requests that require authentication.
    /// </summary>
    [AllowAnonymous]
    [Route("api/[controller]/Login")]
    [HttpGet]
    public LoginResult Login([FromBody] Models.LoginDetails LoginDetails)
    {
      // Public Function Login(UserName As String, Password As String) As LoginResult

      // Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
      // APIHelpers.AddCustomResponseHeaders(HttpResponse)

      if (Singular.Misc.IsNullNothingOrEmpty(LoginDetails.UserName) || Singular.Misc.IsNullNothingOrEmpty(LoginDetails.Password))
      {
        throw Task.FromException(new Exception(HttpStatusCode.Gone.ToString())).Exception;
      }

      // Login 
      // 'Singular.Encryption.GetStringHash(Password, True)},
      if (Singular.Web.Security.WebPrinciple<ETIdentity>.Login(new Singular.Security.IdentityCriterea() { Username = LoginDetails.UserName, Password = LoginDetails.Password }, Singular.Web.Security.AuthType.HTTPHeader))
      {
        Singular.Web.Security.IWebIdentity Ident = (Singular.Web.Security.IWebIdentity)Singular.Web.Security.Security.GetPrinciple().Identity;
        var ExpiryDate = DateAndTime.Now.AddHours(1d);
        return new LoginResult() { AuthToken = Ident.GetAuthToken(ExpiryDate), ExpiryDate = ExpiryDate };
      }
      else
      {
        throw Task.FromException(new Exception(HttpStatusCode.Unauthorized.ToString())).Exception;
      }
    }

    /// <summary>
    /// Method used to request a Verification email in order to register a new Investor.
    /// A new Email will be sent if the registration is still pending confirmation.
    /// If the email address links to a registered user, the registration will fail.
    /// </summary>
    /// <param name="RegisterModel"></param>
    [AllowAnonymous]
    [Route("api/[controller]/Register")]
    [HttpPost]
    public APIResponse Register([FromBody] Models.Registration RegisterModel)
    {
      // Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
      // APIHelpers.AddCustomResponseHeaders(HttpResponse)
      try
      {
        var Reg = new Registration();
        Singular.ISingularBusinessBase argBusinessObject = Reg;
        APIHelpers.BuildObjectFromModel(ref argBusinessObject, RegisterModel);

        // With Reg
        // .Guid = RegisterModel.Guid
        // .FirstName = RegisterModel.FirstName
        // .Surname = RegisterModel.Surname
        // .EmailAddress = RegisterModel.EmailAddress
        // .Password = RegisterModel.Password
        // End With

        var Response = new APIResponse();
        Response.GUID = Reg.Guid;
        Response.ObjectType = RegisterModel.GetType().Name;
        var Save = Reg.TrySave(typeof(RegistrationList));
        Response.Success = Save.Success;
        Response.ObjectType = "Registration";
        Registration NewReg = (Registration)Save.SavedObject;
        
        if (!Save.Success)
        {
          // If .Error IsNot Nothing AndAlso (Not TypeOf .Error Is Csla.DataPortalException OrElse .ErrorText <> "") Then
          // 'Throw .Error
          // Throw New HttpException(403, "User Registration Failed")
          // End If

          var ae = new APIValidationMessage();
          ae.Detail = Save.ErrorText;
          ae.PrimaryProperty = "Registration";
          var ApiErrorList = new List<APIValidationMessage>();
          ApiErrorList.Add(ae);
          Response.APIValidationMessageList = ApiErrorList;

          if (Save.ErrorText.Contains("User already registered"))
          {
            ETLib.Integration.InvestorIntegration.SendUserAlreadyRegisteredEmail(RegisterModel.EmailAddress);
          }
        }
        else if (!ETLib.Integration.InvestorIntegration.GenerateRegistrationEmail(NewReg))
        {
          // Throw New HttpException(500, "Verification Email not sent")
          var ae = new APIValidationMessage();
          ae.Detail = "Verification Email not sent";
          ae.PrimaryProperty = "Registration";
          var ApiErrorList = new List<APIValidationMessage>();
          ApiErrorList.Add(ae);
          Response.APIValidationMessageList = ApiErrorList;
        }

        return Response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        
        if (InnerEx.InnerException is object && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw Task.FromException(new Exception($"Status Code: {(int)HttpStatusCode.InternalServerError}. A database error occured.")).Exception;
        }
        else
        {
          throw;
        }
      }
      catch (Exception)
      {
        throw;
      }
    }

    // ' PUT api/Register
    // ''' <summary>
    // ''' !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    // ''' Temporary method used to Override the Email Verification process.
    // ''' This will not be included in the final API.
    // ''' !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    // ''' </summary>
    // ''' <param name="EmailAddress"></param>
    // ''' <returns></returns>
    // ''' <remarks></remarks>
    // <AllowAnonymous>
    // Public Function ActivateRegistation(ByVal EmailAddress As String) As APIResponse


    // Dim cProc As New Singular.CommandProc("[updProcs].[updRegistration]")
    // cProc.Parameters.AddWithValue("@EmailAddress", EmailAddress)
    // cProc.CommandType = CommandType.StoredProcedure
    // cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    // cProc = cProc.Execute()

    // Dim Response As New APIResponse()
    // 'Response.GUID = guid
    // Response.ObjectType = "RegistrationActivation"

    // If cProc.DataRow(0) = 0 Then
    // Response.Success = False

    // Dim ae = New APIValidationMessage()
    // ae.Detail = cProc.DataRow(1).ToString
    // ae.PrimaryProperty = "RegistrationActivation"
    // Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
    // ApiErrorList.Add(ae)
    // Response.APIValidationMessageList = ApiErrorList

    // Else
    // Response.Success = True
    // End If

    // Return Response

    // End Function

    /// <summary>
    /// This method accepts the query string that is included in the URL that is emailed to the user.
    /// If the Query String is valid and matches a Registration request that is pending Verification, the request will be Verified.
    /// Once this step is complete, the Investor can log in.
    /// </summary>
    /// <param name="QueryString"></param>
    [AllowAnonymous]
    [Route("api/[controller]/ActivateRegistationEmail")]
    [HttpPost]
    public APIResponse ActivateRegistationEmail(string QueryString)
    {
      // Verify Email Address
      var cProc = new Singular.CommandProc("[updProcs].[updRegistration]");
      cProc.Parameters.AddWithValue("@QueryString", Uri.EscapeDataString(QueryString));
      cProc.CommandType = CommandType.StoredProcedure;
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow;
      cProc = cProc.Execute();
      var Response = new APIResponse();
      // Response.GUID = guid
      Response.ObjectType = "RegistrationActivation";
      
      if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(cProc.DataRow[0], 0, false)))
      {
        Response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = cProc.DataRow[1].ToString();
        ae.PrimaryProperty = "RegistrationActivation";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }
      else
      {
        Response.Success = true;
      }

      return Response;
    }

    /// <summary>
    /// Generates a Forgot password email to the specified email address.
    /// The email will contain a URL that will redirect the user to a page where they are able to reset their password.
    /// </summary>
    /// <param name="ForgotPasswordModel"></param>
    [AllowAnonymous]
    [Route("api/[controller]/ForgotPassword")]
    [HttpPost]
    public APIResponse ForgotPassword([FromBody] Models.ForgotPassword ForgotPasswordModel)
    {
      var Response = new APIResponse();
      
      if (!ETLib.Integration.InvestorIntegration.GenerateForgotPasswordEmail(ForgotPasswordModel.EmailAddress))
      {
        var ae = new APIValidationMessage();
        ae.Detail = "Forgot Password Email not sent";
        ae.PrimaryProperty = "ForgotPassword";
        var ApiErrorList = new List<Api.APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }
      else
      {
        Response.Success = true;
      }

      return Response;
    }

    /// <summary>
    /// Method used to reset an Investor's Password.
    /// This method requires the Query String that is included in the URL supplied in the Forgot Password Email, as well as the new Password.
    /// </summary>
    /// <param name="UpdatePasswordModel"></param>
    [AllowAnonymous]
    [Route("api/[controller]/UpdatePassword")]
    [HttpPost]
    public APIResponse UpdatePassword([FromBody] Models.UpdatePassword UpdatePasswordModel)
    {
      var Response = new Api.APIResponse();
      Response.ObjectType = "UpdatePassword";
      string Message = "";
      Singular.Security.Security.PasswordPolicy.ValidatePassword(UpdatePasswordModel.NewPassword, ref Message);
      
      if (!string.IsNullOrEmpty(Message))
      {
        var ae = new Api.APIValidationMessage();
        ae.Detail = Message;
        ae.PrimaryProperty = "UpdatePassword";
        var ApiErrorList = new List<Api.APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
        Response.Success = false;
        
        return Response;
      }

      // Verify Email Address

      var cProc = new Singular.CommandProc("[cmdProcs].[cmdUpdatePassword]");
      cProc.Parameters.AddWithValue("@QueryString", UpdatePasswordModel.QueryString);
      cProc.Parameters.AddWithValue("@NewPassword", UpdatePasswordModel.NewPassword);
      cProc.CommandType = CommandType.StoredProcedure;
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow;
      cProc = cProc.Execute();
      
      if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(cProc.DataRow[0], 0, false)))
      {
        Response.Success = false;
        var ae = new Api.APIValidationMessage();
        ae.Detail = cProc.DataRow[1].ToString();
        ae.PrimaryProperty = "UpdatePassword";
        var ApiErrorList = new List<Api.APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }
      else
      {
        Response.Success = true;
      }

      return Response;
    }

    // <AllowAnonymous>
    // Public Function ThrowException(ByVal ThrowEx As Boolean) As APIResponse

    // 'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    // 'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    // If ThrowEx Then
    // Throw New HttpResponseException(HttpStatusCode.Conflict)
    // Else
    // Return New APIResponse()
    // End If

    // End Function

    // ''' <summary>
    // ''' !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!! FOR TESTING ONLY !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    // ''' MUST BE REMOVED FROM LIVE BUILD
    // ''' </summary>
    // ''' <param name="EmailAddress"></param>
    // ''' <returns></returns>
    // ''' <remarks></remarks>
    // <AllowAnonymous>
    // Public Function ClearInvestorData(ByVal EmailAddress As String) As APIResponse

    // Dim cProc As New Singular.CommandProc("[cmdProcs].[cmdDeleteAllInvestorData]")
    // cProc.Parameters.AddWithValue("@EmailAddress", EmailAddress)
    // cProc.CommandType = CommandType.StoredProcedure
    // cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
    // cProc = cProc.Execute()

    // Dim Response As New APIResponse()
    // 'Response.GUID = guid
    // Response.ObjectType = "CleanAllInvestorData"

    // If Singular.Misc.IsNullNothingOrEmpty(cProc.DataRow(0)) OrElse cProc.DataRow(0) = 0 Then

    // Response.Success = False

    // Dim ae = New APIValidationMessage()
    // ae.Detail = "No Investor linked to Email Address: " + EmailAddress
    // ae.PrimaryProperty = "CleanAllInvestorData"
    // Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
    // ApiErrorList.Add(ae)
    // Response.APIValidationMessageList = ApiErrorList

    // Else
    // Response.Success = True
    // End If

    // 'cProc.Dispose()
    // Return Response

    // End Function
  }
}