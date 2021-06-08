namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Net;

  public class InvestorController : APIControllerBase<ET.Lib.Investors.Investor, ET.Lib.Investors.InvestorList, Models.Investor>
  {
    
    #region " Investor Helpers "

    protected ET.Lib.Investors.Investor GetItemFromBusinessObject()
    {
      var invList = ET.Lib.Investors.InvestorList.GetInvestorList();
      ET.Lib.Investors.Investor inv;

      if (invList.Count > 0)
      {
        inv = invList[0];
      }
      else
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, "Investor not found");
      }

      return inv;
    }

    private ET.Lib.Investors.InvestorList GetListFromBusinessObject()
    {
      var invList = ET.Lib.Investors.InvestorList.GetInvestorList();
      if (invList.Count > 0)
      {
        ET.Lib.Investors.Investor inv = invList[0];
        if (inv.InvestorStatusID == (int?)ET.Lib.CommonData.Enums.InvestorStatus.FICAVerified)
        {
          // Call Global API to fetch balances
          // If Investor has a balance, first ensure the balance is updated in the DB
          // then use Investor.UpdateInvestorStatusHistory sub to insert a new InvestorStatusHistory record
          ET.Lib.Investors.Investor.UpdateInvestorStatusHistory();
          invList = ET.Lib.Investors.InvestorList.GetInvestorList();
        }
      }
      else
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, "Investor not found.");
      }

      return invList;
    }

    protected override void SetObjectCustomMappedProperties(ET.Lib.Investors.Investor BusinessObject, Models.Investor Model)
    {
      if (BusinessObject.InvestorBankDetailList != null && BusinessObject.InvestorBankDetailList.Count > 0)
      {
        var ibd = BusinessObject.InvestorBankDetailList[0];
        ibd.BankID = Model.BankID;
        ibd.AccountNo = Model.AccountNo;
        ibd.BankAccountTypeID = Model.BankAccountTypeID;
        ibd.BranchCode = Model.BranchCode;
      }
      else if (!Singular.Misc.IsNullNothingOrEmpty(Model.AccountNo))
      {
        var NewBD = BusinessObject.InvestorBankDetailList.AddNew();
        NewBD.BankID = Model.BankID;
        NewBD.AccountNo = Model.AccountNo;
        NewBD.BankAccountTypeID = Model.BankAccountTypeID;
        NewBD.BranchCode = Model.BranchCode;
      }
    }

    protected override void SetModelCustomMappedProperties(Models.Investor Model, ET.Lib.Investors.Investor BusinessObject)
    {
      Model.InvestorFICAStatusIdentity = BusinessObject.InvestorFICAStatusIDIdentity;
      Model.IdentityStatusReason = BusinessObject.IdentityFailedReason;
      Model.InvestorFICAStatusAddress = BusinessObject.InvestorFICAStatusIDAddress;
      Model.AddressStatusReason = BusinessObject.AddressFailedReason;
      Model.InvestorFICAStatusTaxNumber = BusinessObject.InvestorFICAStatusIDTaxNumber;
      Model.TaxStatusReason = BusinessObject.TaxFailedReason;
      
      if (BusinessObject.InvestorBankDetailList != null && BusinessObject.InvestorBankDetailList.Count > 0)
      {
        Model.BankID = (int)BusinessObject.InvestorBankDetailList[0].BankID;
        Model.AccountNo = BusinessObject.InvestorBankDetailList[0].AccountNo;
        Model.BranchCode = BusinessObject.InvestorBankDetailList[0].BranchCode;
        Model.BankAccountTypeID = (int)BusinessObject.InvestorBankDetailList[0].BankAccountTypeID;
        Model.BankDetailAuthorisedDate = BusinessObject.InvestorBankDetailList[0].BankDetailAuthorisedDate;
        Model.BankDetailStatusReason = "";

        // Check Bank Details For this status.
        if (!Singular.Misc.IsNullNothingOrEmpty(BusinessObject.InvestorBankDetailList[0].BankDetailAuthorisedDate))
        {
          Model.InvestorBankDetailStatus = (int)ET.Lib.CommonData.Enums.InvestorFICAStatus.Approved;
          // TODO: Add check for Failed Bank Details
        }
        else if (!Singular.Misc.IsNullNothingOrEmpty(BusinessObject.InvestorBankDetailList[0].FailedMessage))
        {
          Model.InvestorBankDetailStatus = (int)ET.Lib.CommonData.Enums.InvestorFICAStatus.Rejected;
          Model.BankDetailStatusReason = BusinessObject.InvestorBankDetailList[0].FailedMessage;
        }
        else
        {
          Model.InvestorBankDetailStatus = (int)ET.Lib.CommonData.Enums.InvestorFICAStatus.PendingApproval;
        }
      }
      else
      {
        Model.InvestorBankDetailStatus = (int)ET.Lib.CommonData.Enums.InvestorFICAStatus.NotSent;
      }

      if (BusinessObject.InvestorCommunicationPreferenceList != null && BusinessObject.InvestorCommunicationPreferenceList.Count > 0)
      {
        Model.OTPMethod = (int)BusinessObject.InvestorCommunicationPreferenceList.GetItemByType((int)ET.Lib.CommonData.Enums.CommunicationTypes.OTP).CommunicationPreferenceTypeID;
      }
    }

    #endregion

    /// <summary>
    /// This methods returns the current logged in Investor.
    /// </summary>
    [System.Web.Mvc.HttpGet]
    public Models.Investor GetInvestor()
    {
      var list = GetList(GetListFromBusinessObject());
      Models.Investor inv;

      if (list.Count > 0)
      {
        inv = list[0];
      }
      else
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, "Investor not found.");
      }

      return inv;
    }

    /// <summary>
    /// Updates investor details and validates rules based on current investor status.
    /// Password is required if the investor
    /// </summary>
    [System.Web.Mvc.HttpPost]
    public APIResponse PutInvestor([System.Web.Http.FromBody()] Models.InvestorSign Model)
    {
      var Investor = GetItemFromBusinessObject();
      if (Investor.InvestorStatusID >= 8 && !ET.Lib.Integration.InvestorIntegration.ValidateUserPassword(Model.Password))
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Forbidden, "Invalid Password");
      }
      else
      {
        return Put(Investor, Model);
      }
    }

    /// <summary>
    /// This method is used to Change the Investor's Password
    /// Investor must be Logged in to change password.
    /// </summary>
    [System.Web.Mvc.HttpGet]
    public APIResponse ChangePassword([System.Web.Http.FromBody()] Models.ChangePassword Model)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();
      Response.ObjectType = "UpdatePassword";
      string Message = "";
      Singular.Security.Security.PasswordPolicy.ValidatePassword(Model.NewPassword, ref Message);
      
      if (!string.IsNullOrEmpty(Message))
      {
        var ae = new APIValidationMessage();
        ae.Detail = Message;
        ae.PrimaryProperty = "New Password";
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
        Response.Success = false;

        return Response;
      }

      // Verify Password
      var ChangePasswordRequest = new ET.Lib.Security.ChangePassword();
      ChangePasswordRequest.OldPassword = Model.OldPassword;
      ChangePasswordRequest.NewPassword = Model.NewPassword;
      
      if (!ChangePasswordRequest.IsValid)
      {
        APIHelpers.BuildErrorLists(ApiErrorList, ChangePasswordRequest);
        Response.APIValidationMessageList = ApiErrorList;
      }
      else
      {
        try
        {
          string ChangePasswordResult = ChangePasswordRequest.SaveNewPassword();
          if (string.IsNullOrEmpty(ChangePasswordResult))
          {
            Response.Success = true;
          }
          else
          {
            var ae = new APIValidationMessage();
            ae.Detail = ChangePasswordResult;
            ae.PrimaryProperty = "ChangePassword";
            ApiErrorList.Add(ae);
            Response.APIValidationMessageList = ApiErrorList;
          }
        }
        catch (Exception)
        {
          throw;
        }
      }

      return Response;
    }

    /// <summary>
    /// This is the Generic method used to Generate and Send an OTP to the Investor.
    /// The Investor's Default OTP Communication Method will be used (Email / SMS).
    /// </summary>
    [System.Web.Mvc.HttpGet]
    public APIResponse RequestOTP()
    {
      var Response = new APIResponse();
      Response.ObjectType = "RequestOTP";
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      Response.Success = ET.Lib.Integration.InvestorIntegration.SendOTP(Investor);

      if (!Response.Success)
      {
        Response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = "One time pin failed to generate";
        ae.PrimaryProperty = "OTP";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// Method used to Change the Investor's Cell Number.
    /// An OTP will be generated and split, the first half is sent to the new number and the other half to the Email Address.
    /// Notifications will be sent to The old number and Email.
    /// </summary>
    /// <param name="CellNo"></param>
    [System.Web.Mvc.HttpPost]
    public APIResponse ChangeCellNo(string CellNo)
    {
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      string result = ET.Lib.Integration.InvestorIntegration.SendOTPChangeCellNo(Investor, CellNo);
      var Response = new APIResponse();
      Response.ObjectType = "ChangeCellNo";

      if (result == "Success")
      {
        Response.Success = true;
      }
      else
      {
        Response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = result;
        ae.PrimaryProperty = "CellNo";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// Method used to Change the Investor's Default OTP Communication Preference.
    /// An OTP will be generated and sent to the investor's Current Cell Number.
    /// </summary>
    /// <param name="CommunicationPreferenceTypeID"></param>
    [System.Web.Mvc.HttpPost]
    public APIResponse ChangeOTPMethod(int CommunicationPreferenceTypeID)
    {
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      string result = ET.Lib.Integration.InvestorIntegration.SendOTPChangeOTPMethod(Investor, CommunicationPreferenceTypeID);
      var Response = new APIResponse();
      Response.ObjectType = "ChangeOTPMethod";

      if (result == "Success")
      {
        Response.Success = true;
      }
      else
      {
        Response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = result;
        ae.PrimaryProperty = "CommunicationPreferenceTypeID";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// This method is used to verify the Investor's new Cell Number.
    /// The OTP provided will be the concatenated OTP from the SMS and the Email.
    /// </summary>
    /// <param name="OTP"></param>
    [System.Web.Mvc.HttpPost]
    public APIResponse VerifyCellNo(string OTP)
    {
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      string result = ET.Lib.Integration.InvestorIntegration.VerifyOTPCellNo(Investor, Uri.EscapeDataString(OTP));
      var Response = new APIResponse();
      Response.ObjectType = "VerifyOTP";
      if (result == "Success")
      {
        Response.Success = true;
      }
      else
      {
        Response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = result;
        ae.PrimaryProperty = "OTP";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// This method is used to verify the Investor's default OTP method change.
    /// </summary>
    /// <param name="OTP"></param>
    [System.Web.Mvc.HttpPost]
    public APIResponse VerifyOTPMethod(string OTP)
    {
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      string result = ET.Lib.Integration.InvestorIntegration.VerifyOTPMethod(Investor, Uri.EscapeDataString(OTP));
      var Response = new APIResponse();
      Response.ObjectType = "VerifyOTP";

      if (result == "Success")
      {
        Response.Success = true;
      }
      else
      {
        Response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = result;
        ae.PrimaryProperty = "OTP";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// Updates the Investor Status to "Ready to Invest", provided the user has been FICA verified.
    /// </summary>
    [System.Web.Mvc.HttpPost]
    public APIResponse PutReadyToInvest()
    {
      var Response = new APIResponse();
      Response.ObjectType = "SetReadyToInvest";
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      Response.Success = ET.Lib.Integration.InvestorIntegration.MarkReadyToInvest(Investor);

      if (!Response.Success)
      {        
        var ae = new APIValidationMessage();
        ae.Detail = "Failed to update Investor status.";
        ae.PrimaryProperty = "InvestorStatus";
        var ApiErrorList = new List<APIValidationMessage>();
        ApiErrorList.Add(ae);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }
  }
}