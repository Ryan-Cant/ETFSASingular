using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Http;
using System.Web.WebPages;
using ET.Api.Models.Security;
using ET.Api.Services;
using ET.Lib;
using ET.Lib.Integration;
using ET.Lib.Investors;
using ET.Lib.Security;

namespace ET.Api.Controllers
{
  /// <summary>
  /// handles security related issues.
  /// </summary>
  [RoutePrefix("api/security")]
  public class SecurityController : System.Web.Http.ApiController
  {
    /// <summary>
    /// Method used to get authentication token required for any requests that require authentication.
    /// </summary>
    [AllowAnonymous]
    [HttpPost]
    [Route("Login")]
    public LoginResult Login([FromBody] Models.LoginDetails LoginDetails)
    {
      if (Singular.Misc.IsNullNothingOrEmpty(LoginDetails.UserName) || Singular.Misc.IsNullNothingOrEmpty(LoginDetails.Password))
      {
        throw new HttpResponseException(HttpStatusCode.BadRequest);
      }

      if (Singular.Web.Security.WebPrinciple<ETIdentity>.Login(
              new Singular.Security.IdentityCriterea() { Username = LoginDetails.UserName, Password = LoginDetails.Password },
              Singular.Web.Security.AuthType.HTTPHeader))
      {
        var identity = ETWebSecurity.CurrentIdentity();

        var loginResult = new LoginResult()
        {
          TokenInfo = this.GetTokenInfo(identity),
          UserID = identity.UserID,
          UserName = identity.Name,
          Administrator = identity.IsAdministrator,
          FullName = identity.UserNameReadable,
          InvestorID = identity.InvestorID,
          EmailAddress = identity.EmailAddress,
          CellNo = identity.InvestorCellNo,
          OTPType = identity.OTPType
        };

        if (loginResult.InvestorID != null)
        {
          // This must always be the investor linked to the user.
          loginResult.Investor = InvestorQueryService.GetInvestorLookup(loginResult.InvestorID.Value);

          if (loginResult.Investor.InvestorStatusID == (int)Lib.CommonData.Enums.InvestorStatus.ReadyToInvest)
          {
            // Map the investors portfolios to global api contract ids for use in future api calls.
            Lib.API.GlobalAPI.Contract.CreateContractMapping(identity);
          }
        }

        return loginResult;
      }
      else
      {
        throw new HttpResponseException(HttpStatusCode.Unauthorized);
      }
    }

    [HttpPost]
    [Route("refresh-token-info")]
    public TokenInfo RefreshTokenInfo()
    {
      return this.GetTokenInfo(ETWebSecurity.CurrentIdentity());
    }

    private TokenInfo GetTokenInfo(ETIdentity identity)
    {
      var expiryDate = DateTime.Now.AddMinutes(20);
      return new TokenInfo()
      {
        AuthToken = identity.GetAuthToken(expiryDate),
        ExpiresIn = (int)expiryDate.Subtract(DateTime.Now).TotalSeconds,
      };
    }

    /// <summary>
    /// Method used to request a Verification email in order to register a new Investor.
    /// A new Email will be sent if the registration is still pending confirmation.
    /// If the email address links to a registered user, the registration will fail.
    /// </summary>
    /// <param name="RegisterModel"></param>
    [AllowAnonymous]
    [HttpPost]
    [Route("register")]
    public APIResponse Register([FromBody] Models.Registration RegisterModel)
    {
      try
      {

        var Reg = new Registration();
        APIHelpers.BuildObjectFromModel(Reg, RegisterModel);

        var Response = new APIResponse();
        Response.GUID = Reg.Guid;
        Response.ObjectType = RegisterModel.GetType().Name;

        if (Reg.OTPTypeId == (int)ET.Lib.CommonData.Enums.CommunicationPreferenceType.SMS || Reg.OTPTypeId == (int)ET.Lib.CommonData.Enums.CommunicationPreferenceType.Both)
        {
          Reg.OTP = ET.Lib.Integration.InvestorIntegration.CreateOTP(4);
        }

        var Save = Reg.TrySave(typeof(RegistrationList));
        Response.Success = Save.Success;
        Response.ObjectType = "Registration";
        Registration NewReg = (Registration)Save.SavedObject;

        if (Save.Success && (Reg.OTPTypeId == (int)ET.Lib.CommonData.Enums.CommunicationPreferenceType.SMS
                            || Reg.OTPTypeId == (int)ET.Lib.CommonData.Enums.CommunicationPreferenceType.Both))
        {
          Response.AdditionalData = NewReg.RegistrationID.ToString();
          Singular.SmsSending.Sms Sms = Singular.SmsSending.Sms.NewSms();
          Sms.Message = ET.Lib.CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(ET.Lib.CommonData.Enums.CommunicationTypes.OTP,
                                                                                           ET.Lib.CommonData.Enums.CommunicationPreferenceType.SMS, new[] { "OTP", "DateTime" }, new[] { Reg.OTP, DateTime.Now.ToString("dd-MM-yyy hh:mm:ss tt") });
          Sms.AddRecipient(Reg.CellNo, Reg.FirstName + " " + Reg.Surname);
          Sms.SendAndSave();
        }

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
            ae.Detail = "Please check your email for further instructions";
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
        if (NewReg != null)
        {
          Response.AdditionalData = NewReg.RegistrationID.ToString();
        }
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
    [Route("register/activate-registration-email/{QueryString}")]
    public APIResponse ActivateRegistrationEmail([FromUri] string QueryString)
    {
      var cProc = new Singular.CommandProc("[updProcs].[updRegistration]");
      cProc.Parameters.AddWithValue("@QueryString", Uri.EscapeDataString(QueryString));
      cProc.CommandType = CommandType.StoredProcedure;
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow;
      cProc = cProc.Execute();

      var Response = new APIResponse();
      Response.ObjectType = "RegistrationActivation";
      var InvestorID = (int)cProc.DataRow[2];

      if (System.Configuration.ConfigurationManager.AppSettings["EnableKYCDDRegistrations"].AsBool())
      {
        InvestorIntegration.GenerateAndSaveInvestorKYCDDLink(InvestorID);
      }

      var Investor = InvestorList.GetInvestorList(InvestorID, false).FirstOrDefault();

      // Only create the linked investor in the case where it's a non-individual investor. (e.g. Company, Trust, Club/Association/Stokvel or Closed Corporation)
      // Linked investors don't apply to individuals
      // For minors, the linked investor will be created after the registration process, when investor is KYC verified
      if (Investor.InvestorTypeID != (int)CommonData.Enums.InvestorType.Individual)
      {
        CreateAndSaveLinkedInvestor(Investor);
      }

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
    /// Generates a Forgot Username email to the email address corresponding with the specified IDNo.
    /// The email will contain the investor's username.
    /// </summary>
    /// <param name="ForgotUsernameModel"></param>
    [AllowAnonymous]
    [HttpPost]
    [Route("forgot-username")]
    public APIResponse ForgotUsername([FromBody] Models.ForgotUsername ForgotUsernameModel)
    {
      var Response = new APIResponse();

      var userInfo = Singular.CommandProc.GetObject<UserInfo>("[CmdProcs].[cmdFetchUserInfo]", new { IDNo = ForgotUsernameModel.IDNo });

      if (userInfo != null && userInfo.EmailAddress.Trim() != string.Empty && userInfo.Username != string.Empty)
      {
        Response.Success = ET.Lib.Integration.InvestorIntegration.GenerateForgotUsernameEmail(userInfo.Username, userInfo.EmailAddress);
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
    [HttpPost]
    [Route("forgot-password")]
    public APIResponse ForgotPassword([FromBody] Models.ForgotPassword ForgotPasswordModel)
    {
      var Response = new APIResponse();

      var userInfo = Singular.CommandProc.GetObject<UserInfo>("[CmdProcs].[cmdFetchUserInfo]", new { Username = ForgotPasswordModel.Username });

      // Force response.success to always be true so that the username used is always seen to be correct.
      if (userInfo != null && userInfo.EmailAddress != string.Empty)
      {
        Response.Success = ET.Lib.Integration.InvestorIntegration.GenerateForgotPasswordEmail(userInfo.EmailAddress, (int)userInfo.UserID);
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
    [HttpPost]
    [Route("update-password")]
    public APIResponse UpdatePassword([System.Web.Http.FromBody] Models.UpdatePassword UpdatePasswordModel)
    {
      var Response = new Api.APIResponse();
      Response.ObjectType = "Update Password";
      string Message = "";
      Singular.Security.Security.PasswordPolicy.ValidatePassword(UpdatePasswordModel.NewPassword, ref Message);

      if (!string.IsNullOrEmpty(Message))
      {
        var ae = new Api.APIValidationMessage();
        ae.Detail = Message;
        ae.PrimaryProperty = "Update Password";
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

      Response.Success = (bool)cProc.DataRow[0];

      if (!Response.Success)
      {
        var ae = new Api.APIValidationMessage();
        ae.Detail = cProc.DataRow[1].ToString();
        ae.PrimaryProperty = "Update Password";
        var ApiErrorList = new List<Api.APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    [HttpPost]
    [Route("change-password")]
    public string ChangePassword([FromBody] Models.ChangePassword passwordDetails)
    {
      var passwordChanger = new ET.Lib.Security.ChangePassword();
      passwordChanger.OldPassword = passwordDetails.OldPassword;
      passwordChanger.NewPassword = passwordDetails.NewPassword;

      return passwordChanger.SaveNewPassword();
    }

    /// <summary>
    /// Sends an otp to the logged in investor.
    /// </summary>
    [HttpPost]
    [Route("send-otp")]
    public void SendOTP()
    {
      var investor = Investor.GetInvestor();

      Lib.Integration.InvestorIntegration.SendOTP(investor);
    }

    /// <summary>
    /// Method to verify OTP.
    /// This method requires the OTP and the Registration ID.
    /// </summary>
    /// <param name="Registration"></param>   
    [AllowAnonymous]
    [HttpPost]
    [Route("check-otp")]
    public APIResponse CheckRegistrationOTPVerification([FromBody] Models.OTPRegistrationVerification OTPRegistrationVerification)
    {
      var Response = new Api.APIResponse();
      Response.ObjectType = "Registration OTP Verification";

      var cProc = new Singular.CommandProc("[cmdProcs].[cmdVerifyRegistrationOTP]");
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
    /// Sends an otp to a user who is busy registering.
    /// This differs from 'send-otp' in that there is no investor record at this point.
    /// </summary>  
    [AllowAnonymous]
    [HttpPost]
    [Route("resend-otp")]
    public APIResponse ResendOtp([System.Web.Http.FromBody] Models.OTPRegistrationVerification OTPRegistrationVerification)
    {
      var Response = new Api.APIResponse();
      Response.ObjectType = "Resend OTP";

      Registration Reg = Registration.GetRegistration(OTPRegistrationVerification.RegistrationId);

      // Generate new OTP
      String newOtp = ET.Lib.Integration.InvestorIntegration.CreateOTP(4);

      var cProc = new Singular.CommandProc("[cmdProcs].[updRegistrationOTP]");
      cProc.Parameters.AddWithValue("@RegistrationID", OTPRegistrationVerification.RegistrationId);
      cProc.Parameters.AddWithValue("@OTP", newOtp);
      cProc.CommandType = CommandType.StoredProcedure;
      cProc = cProc.Execute();

      try
      {
        // Generate SMS for investor to resend the newly generated OTP.
        Singular.SmsSending.Sms Sms = Singular.SmsSending.Sms.NewSms();
        Sms.Message = ET.Lib.CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(ET.Lib.CommonData.Enums.CommunicationTypes.OTP,
                                                                                         ET.Lib.CommonData.Enums.CommunicationPreferenceType.SMS, new[] { "OTP", "DateTime" }, new[] { newOtp, DateTime.Now.ToString("dd-MM-yyy hh:mm:ss tt") });
        Sms.AddRecipient(Reg.CellNo, Reg.FirstName + " " + Reg.Surname);
        Sms.SendAndSave();
        Response.Success = true;
      }
      catch (Exception)
      {
        var ae = new APIValidationMessage();
        ae.Detail = "OTP failed to resend";
        ae.PrimaryProperty = "OTP Resent";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    // Creates and saves a linked investor for the passed-in investor, which will be the authorised representative for a legal entity
    // First creates a new blank investor, with a temporary email address, first name and surname, which will be changed later once we receive it from the external registration process
    // Then creates a new investor link between the authorised representative and the linked investor
    // LinkedInvestorID is the authorised representative's InvestorID, InvestorID is the legal entity's InvestorID
    private void CreateAndSaveLinkedInvestor(Investor Investor)
    {
      var LegalEntityInvestor = new ET.Lib.Investors.Investor
      {
        FirstName = "temp_" + Investor.FirstName,
        Surname = "temp_" + Investor.Surname,
        Guid = Guid.NewGuid(),
        EmailAddress = "temp_" + Investor.EmailAddress
      };

      LegalEntityInvestor = (Investor)LegalEntityInvestor.TrySave(typeof(InvestorList)).SavedObject;

      var InvestorLink = new ET.Lib.Investors.InvestorLink
      {
        InvestorID = LegalEntityInvestor.InvestorID,
        LinkedInvestorID = Investor.InvestorID,
        IsAuthorisedPerson = true
      };

      InvestorLink.TrySave(typeof(InvestorLinkList));
    }

    private class UserInfo
    {
      public string EmailAddress { get; set; } = string.Empty;
      public string Username { get; set; } = string.Empty;
      public int? UserID { get; set; }
    }
  }

}