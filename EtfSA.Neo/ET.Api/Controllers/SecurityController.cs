namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Data;
  using System.Net;
  using System.Web.Http;
  using ET.Lib.Investors;
  using ET.Lib.Security;
    
  /// <summary>
  /// handles security related issues.
  /// </summary>
  [Route("api/[controller]")]
  public class SecurityController : System.Web.Http.ApiController
  {
    public class LoginResult
    {
      public string authToken { get; set; }
      public DateTime expiryDate { get; set; }
      public int userID { get; set; }
      public string userName { get; set; }
      public string fullName { get; set; }
      public bool administrator { get; set; }
      public DateTime passwordChangeDate { get; set; }
      public string emailAddress { get; set; }
      public bool firstTimeLogin { get; set; }
      public int investorID { get; set; }
    }

    /// <summary>
    /// Method used to get authentication token required for any requests that require authentication.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    [Route("Login/{LoginDetails}")]
    public LoginResult Login([System.Web.Http.FromUri] Models.LoginDetails LoginDetails)
    {
      if (Singular.Misc.IsNullNothingOrEmpty(LoginDetails.UserName) || Singular.Misc.IsNullNothingOrEmpty(LoginDetails.Password))
      {
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      if (Singular.Web.Security.WebPrinciple<ETIdentity>.Login(
              new Singular.Security.IdentityCriterea() { Username = LoginDetails.UserName, Password = LoginDetails.Password },
              Singular.Web.Security.AuthType.HTTPHeader))
      {
        Singular.Web.Security.IWebIdentity Ident = (Singular.Web.Security.IWebIdentity)Singular.Web.Security.Security.GetPrinciple().Identity;
        var ExpiryDate = DateTime.Now.AddHours(1);
        return new LoginResult()
        {
          authToken = Ident.GetAuthToken(ExpiryDate),
          expiryDate = ExpiryDate,
          userID = Ident.UserID,
          userName = Ident.UserName,
          administrator = Ident.IsAdministrator,
          fullName = Ident.Name
        };
      }
      else
      {
        throw new HttpResponseException(HttpStatusCode.Unauthorized);
      }
    }

    /// <summary>
    /// Method used to request a Verification email in order to register a new Investor.
    /// A new Email will be sent if the registration is still pending confirmation.
    /// If the email address links to a registered user, the registration will fail.
    /// </summary>
    /// <param name="RegisterModel"></param>
    [AllowAnonymous]
    [HttpPost]
    public APIResponse Register([System.Web.Http.FromBody] Models.Registration RegisterModel)
    {
      try
      {
        var Reg = new Registration();
        APIHelpers.BuildObjectFromModel(Reg, RegisterModel);

        var Response = new APIResponse();
        Response.GUID = Reg.Guid;
        Response.ObjectType = RegisterModel.GetType().Name;

        var Save = Reg.TrySave(typeof(RegistrationList));
        Response.Success = Save.Success;
        Response.ObjectType = "Registration";
        Registration NewReg = (Registration)Save.SavedObject;

        if (!Save.Success)
        {
          var ae = new APIValidationMessage();
          ae.Detail = Save.ErrorText;
          ae.PrimaryProperty = "Registration";

          var ApiErrorList = new List<APIValidationMessage>();
          ApiErrorList.Add(ae);
          Response.APIValidationMessageList = ApiErrorList;

          if (Save.ErrorText.Contains("User already registered"))
          {
            ET.Lib.Integration.InvestorIntegration.SendUserAlreadyRegisteredEmail(RegisterModel.EmailAddress);
          }
        }
        else if (!ET.Lib.Integration.InvestorIntegration.GenerateRegistrationVerification(NewReg))
        {
          var ae = new APIValidationMessage();
          ae.Detail = "Verification Email not sent";
          ae.PrimaryProperty = "Registration";
          var ApiErrorList = new List<APIValidationMessage>();
          ApiErrorList.Add(ae);
          Response.APIValidationMessageList = ApiErrorList;
        }
        Response.AdditionalData = NewReg.RegistrationID.ToString();
        return Response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;

        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "A database error occurred.");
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

    /// <summary>
    /// This method accepts the query string that is included in the URL that is emailed to the user.
    /// If the Query String is valid and matches a Registration request that is pending Verification, the request will be Verified.
    /// Once this step is complete, the Investor can log in.
    /// </summary>
    /// <param name="QueryString"></param>
    [AllowAnonymous]
    [HttpPost]
    public APIResponse ActivateRegistationEmail(string QueryString)
    {
      var cProc = new Singular.CommandProc("[updProcs].[updRegistration]");
      cProc.Parameters.AddWithValue("@QueryString", Uri.EscapeDataString(QueryString));
      cProc.CommandType = CommandType.StoredProcedure;
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow;
      cProc = cProc.Execute();

      var Response = new APIResponse();
      Response.ObjectType = "RegistrationActivation";

      Response.Success = (int)cProc.DataRow[0] != 0;

      if (!Response.Success)
      {
        var ae = new APIValidationMessage();
        ae.Detail = cProc.DataRow[1].ToString();
        ae.PrimaryProperty = "RegistrationActivation";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// Generates a Forgot password email to the specified email address.
    /// The email will contain a URL that will redirect the user to a page where they are able to reset their password.
    /// </summary>
    /// <param name="ForgotPasswordModel"></param>
    [AllowAnonymous]
    [HttpPost]
    public APIResponse ForgotPassword([System.Web.Http.FromBody] Models.ForgotPassword ForgotPasswordModel)
    {
      var Response = new APIResponse();
      Response.Success = ET.Lib.Integration.InvestorIntegration.GenerateForgotPasswordEmail(ForgotPasswordModel.EmailAddress);

      if (!Response.Success)
      {
        var ae = new APIValidationMessage();
        ae.Detail = "Forgot Password Email not sent";
        ae.PrimaryProperty = "ForgotPassword";
        var ApiErrorList = new List<Api.APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// Method used to reset an Investor's Password.
    /// This method requires the Query String that is included in the URL supplied in the Forgot Password Email, as well as the new Password.
    /// </summary>
    /// <param name="UpdatePasswordModel"></param>
    [AllowAnonymous]
    [HttpPost]
    public APIResponse UpdatePassword([System.Web.Http.FromBody] Models.UpdatePassword UpdatePasswordModel)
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

      Response.Success = (int)cProc.DataRow[0] != 0;

      if (!Response.Success)
      {
        var ae = new Api.APIValidationMessage();
        ae.Detail = cProc.DataRow[1].ToString();
        ae.PrimaryProperty = "UpdatePassword";
        var ApiErrorList = new List<Api.APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// Method to verify OTP.
    /// This method requires the OTP and the Registration ID.
    /// </summary>
    /// <param name="Registration"></param>   
    [AllowAnonymous]
    [HttpPost]
    public APIResponse CheckRegistrationOTPVerification([System.Web.Http.FromBody] Models.OTPRegistrationVerification OTPRegistrationVerification)
    {
      var Response = new Api.APIResponse();
      Response.ObjectType = "Registration OTP Verification";

      var cProc = new Singular.CommandProc("[cmdProcs].[cmdCheckRegistrationOTP]");
      cProc.Parameters.AddWithValue("@RegistrationID", OTPRegistrationVerification.RegistrationId);
      cProc.Parameters.AddWithValue("@OTP", OTPRegistrationVerification.Otp);
      cProc.CommandType = CommandType.StoredProcedure;
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow;
      cProc = cProc.Execute();

      Response.Success = cProc.DataRow == null ? true : false;

      if (!Response.Success)
      {
        var ae = new APIValidationMessage();
        ae.Detail = cProc.DataRow[0].ToString();
        ae.PrimaryProperty = "OTP Error";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// Method to verify OTP.
    /// This method requires the OTP and the Registration ID.
    /// </summary>
    /// <param name="Registration"></param>   
    [AllowAnonymous]
    [HttpPost]
    public APIResponse ResendOtp([System.Web.Http.FromBody] Models.OTPRegistrationVerification OTPRegistrationVerification)
    {
      var Response = new Api.APIResponse();
      Response.ObjectType = "Resend OTP";

      Registration Reg = RegistrationList.GetRegistrationList(OTPRegistrationVerification.RegistrationId)[0];

      Response.Success = ET.Lib.Integration.InvestorIntegration.GenerateRegistrationVerification(Reg);

      if(!Response.Success){
        var ae = new APIValidationMessage();
        ae.Detail = "OTP failed to resend";
        ae.PrimaryProperty = "OTP Resent";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    } 

  } 

}