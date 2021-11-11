namespace ET.Api.Controllers
{
  using ET.Lib.Investors;
  using System;
  using System.Collections.Generic;
  using System.Data;
  using System.Net;
  using System.Web.Http;

  [RoutePrefix("api/investor")]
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

      var Investor = ET.Lib.Investors.Investor.GetInvestor() ?? throw new Exception("Investor not found");
      var InvestorModel = new Models.Investor()
      {
        InvestorID = Investor.InvestorID,
        Guid = Investor.Guid,
        FirstName = Investor.FirstName,
        Surname = Investor.Surname,
        EmailAddress = Investor.EmailAddress,
        CellNo = Investor.CellNo,
        IDNo = Investor.IDNo,
        BirthDate = Investor.BirthDate,
        TaxNumber = Investor.TaxNumber,
        AddressLine1 = Investor.AddressLine1,
        AddressLine2 = Investor.AddressLine2,
        AddressLine3 = Investor.AddressLine3,
        City = Investor.City,
        Suburb = Investor.Suburb,
        PostalCode = Investor.PostalCode,
        InvestorFICAStatusIdentity = Investor.InvestorFICAStatusIDIdentity,
        IdentityStatusReason = Investor.IdentityFailedReason,
        InvestorFICAStatusAddress = Investor.InvestorFICAStatusIDAddress,
        AddressStatusReason = Investor.AddressFailedReason,
        HideTour = Investor.HideTour,
        InvestorFICAStatusTaxNumber = Investor.InvestorFICAStatusIDTaxNumber,
        TaxStatusReason = Investor.TaxFailedReason
      };

      if (Investor.InvestorTypeID != null)
      {
        InvestorModel.InvestorTypeID = (int)Investor.InvestorTypeID;
      }

      if (Investor.ProvinceID != null)
      {
        InvestorModel.ProvinceID = (int)Investor.ProvinceID;
      }

      if (Investor.CountryID != null)
      {
        InvestorModel.CountryID = (int)Investor.CountryID;
      }

      if (Investor.InvestorStatusID != null)
      {
        InvestorModel.InvestorStatusID = (int)Investor.InvestorStatusID;
      }

      if (Investor.InvestorBankDetailList.Count != 0)
      {
        InvestorModel.BankID = (int)Investor.InvestorBankDetailList[0].BankID;
        InvestorModel.AccountNo = Investor.InvestorBankDetailList[0].AccountNo;
        InvestorModel.BankAccountTypeID = (int)Investor.InvestorBankDetailList[0].BankAccountTypeID;
        InvestorModel.BranchCode = Investor.InvestorBankDetailList[0].BranchCode;
        InvestorModel.BankDetailAuthorisedDate = Investor.InvestorBankDetailList[0].BankDetailAuthorisedDate;
      }

      return InvestorModel;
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
      var investor = ET.Lib.Investors.Investor.GetInvestor();
      string result = ET.Lib.Integration.InvestorIntegration.VerifyOTPMethod(investor, Uri.EscapeDataString(OTP));
      var response = new APIResponse();
      response.ObjectType = "VerifyOTP";

      if (result == "Success")
      {
        response.Success = true;
      }
      else
      {
        response.Success = false;
        var ae = new APIValidationMessage();
        ae.Detail = result;
        ae.PrimaryProperty = "OTP";
        var apiErrorList = new List<APIValidationMessage>();
        apiErrorList.Add(ae);
        response.APIValidationMessageList = apiErrorList;
      }

      return response;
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
        var apiErrorList = new List<APIValidationMessage>();
        apiErrorList.Add(ae);
        Response.APIValidationMessageList = apiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// This methods returns the current logged in Investor's Status.
    /// </summary>
    /// TODO: Remove AllowAnonymous once forms authentication has been implemented in Neo
    [HttpGet]
    public Models.InvestorStatus GetInvestorStatus(int InvestorID)
    {

      ET.Lib.Investors.InvestorStatus InvestorStatus = ET.Lib.Investors.InvestorStatus.GetInvestorStatus(InvestorID) ?? throw new Exception("No investor found");

      Models.InvestorStatus ModelInvestorStatus = new Models.InvestorStatus();
      ModelInvestorStatus.InvestorStatusID = InvestorStatus.InvestorStatusID;
      ModelInvestorStatus.Status = InvestorStatus.Status;

      return ModelInvestorStatus;
    }

    /// <summary>
    /// Updates investor details and validates rules based on current investor status.
    /// Password is required if the investor
    /// </summary>
    [HttpPut]
    public APIResponse PutInvestor([System.Web.Http.FromBody()] Models.Investor InvestorModel)
    {
      var investor = ET.Lib.Investors.Investor.GetInvestor() ?? throw new ArgumentNullException("Investor not found");

      try
      {
        investor.Guid = InvestorModel.Guid;
        investor.FirstName = InvestorModel.FirstName;
        investor.Surname = InvestorModel.Surname;
        investor.CellNo = InvestorModel.CellNo;
        investor.IDNo = InvestorModel.IDNo;
        investor.TaxNumber = InvestorModel.TaxNumber;
        investor.AddressLine1 = InvestorModel.AddressLine1;
        investor.AddressLine2 = InvestorModel.AddressLine2;
        investor.AddressLine3 = InvestorModel.AddressLine3;
        investor.City = InvestorModel.City;
        investor.Suburb = InvestorModel.Suburb;
        investor.PostalCode = InvestorModel.PostalCode;
        investor.AddressFailedReason = InvestorModel.AddressStatusReason;
        investor.HideTour = InvestorModel.HideTour;
        investor.InvestorFICAStatusIDTaxNumber = InvestorModel.InvestorFICAStatusTaxNumber;
        investor.TaxFailedReason = InvestorModel.TaxStatusReason;
        investor.InvestorTypeID = InvestorModel.InvestorTypeID;
        investor.ProvinceID = InvestorModel.ProvinceID;
        investor.CountryID = InvestorModel.CountryID;

        var response = new APIResponse();
        Singular.SaveHelper Save = investor.TrySave(typeof(InvestorList));

        response.GUID = investor.Guid;
        response.ObjectType = investor.GetType().Name;
        response.Success = Save.Success;

        if (!Save.Success)
        {
          if (Save.Error is object)
          {
            throw Save.Error;
          }

          var apiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(apiErrorList, investor);
          response.APIValidationMessageList = apiErrorList;
        }

        return response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          Singular.Web.WebError.LogError(DataPortalEx);
          throw new System.Web.HttpException(500, $"An error has occurred. Please try again. If the error persists, please contact an administrator.");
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
    /// This methods returns the current logged in investor's address details.
    /// </summary>
    [System.Web.Mvc.HttpGet]
    [Route("get-investor-address-details")]
    public Models.InvestorAddressDetail GetInvestorAddressDetails()
    {

      var investor = ET.Lib.Investors.Investor.GetInvestor() ?? throw new Exception("Investor not found");
      var investorModel = new Models.InvestorAddressDetail()
      {
        AddressLine1 = investor.AddressLine1,
        AddressLine2 = investor.AddressLine2,
        AddressLine3 = investor.AddressLine3,
        City = investor.City,
        Suburb = investor.Suburb,
        PostalCode = investor.PostalCode,
        ProvinceID = (int)investor.ProvinceID
      };

      return investorModel;
    }

    /// <summary>
    /// Updates investor address details only.
    /// </summary>
    [HttpPut]
    [Route("update-investor-address-details")]
    public APIResponse UpdateInvestorAddressDetail([System.Web.Http.FromBody()] Models.InvestorAddressDetail InvestorAddressDetailModel)
    {
      var investor = ET.Lib.Investors.Investor.GetInvestor() ?? throw new ArgumentNullException("Investor not found");

      try
      {
        investor.AddressLine1 = InvestorAddressDetailModel.AddressLine1;
        investor.AddressLine2 = InvestorAddressDetailModel.AddressLine2;
        investor.AddressLine3 = InvestorAddressDetailModel.AddressLine3;
        investor.City = InvestorAddressDetailModel.City;
        investor.Suburb = InvestorAddressDetailModel.Suburb;
        investor.PostalCode = InvestorAddressDetailModel.PostalCode;
        investor.ProvinceID = InvestorAddressDetailModel.ProvinceID;
        investor.CountryID = InvestorAddressDetailModel.CountryID;

        var response = new APIResponse();
        Singular.SaveHelper Save = investor.TrySave(typeof(InvestorList));

        response.GUID = investor.Guid;
        response.ObjectType = investor.GetType().Name;
        response.Success = Save.Success;

        if (!Save.Success)
        {
          if (Save.Error is object)
          {
            throw Save.Error;
          }

          var apiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(apiErrorList, investor);
          response.APIValidationMessageList = apiErrorList;
        }

        return response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          Singular.Web.WebError.LogError(DataPortalEx);
          throw new System.Web.HttpException(500, $"An error has occurred. Please try again. If the error persists, please contact an administrator.");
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
    /// Updates investor address details only.
    /// </summary>
    [HttpPut]
    [Route("put-investor-bank-details")]
    public APIResponse PutInvestorBankDetail([System.Web.Http.FromBody()] Models.InvestorBankDetail InvestorBankDetailModel)
    {
      var investor = ET.Lib.Investors.Investor.GetInvestor() ?? throw new ArgumentNullException("Investor not found");

      try
      {

        InvestorBankDetail investorBankDetail = new InvestorBankDetail()
        {
          BankID = InvestorBankDetailModel.BankID,
          AccountName = InvestorBankDetailModel.ThirdPartyIDNo == "" ? investor.FirstName + " " + investor.Surname : InvestorBankDetailModel.ThirdPartyFirstName + " " + InvestorBankDetailModel.ThirdPartySurname,
          BankAccountTypeID = InvestorBankDetailModel.BankAccountTypeID,
          BranchCode = InvestorBankDetailModel.BranchCode,
          AccountNo = InvestorBankDetailModel.AccountNo,
          ThirdPartyIDNo = InvestorBankDetailModel.ThirdPartyIDNo
        };

        investor.InvestorBankDetailList.Add(investorBankDetail);

        var response = new APIResponse();
        Singular.SaveHelper save = investor.TrySave(typeof(InvestorList));

        response.GUID = investor.Guid;
        response.ObjectType = investor.GetType().Name;
        response.Success = save.Success;

        if (save.Success && InvestorBankDetailModel.DocumentID != 0)
        {
          investor = ET.Lib.Investors.Investor.GetInvestor() ?? throw new ArgumentNullException("Investor not found");

          var cProc = new Singular.CommandProc("[InsProcs].[insInvestorBankDetailDocument]");
          cProc.Parameters.AddWithValue("@InvestorBankDetailDocumentID", 0, ParameterDirection.Output);
          cProc.Parameters.AddWithValue("@InvestorID", ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID);
          cProc.Parameters.AddWithValue("@InvestorBankDetailID", investor.InvestorBankDetailList[investor.InvestorBankDetailList.Count - 1].InvestorBankDetailID);
          cProc.Parameters.AddWithValue("@DocumentID", InvestorBankDetailModel.DocumentID);
          cProc.Parameters.AddWithValue("@DocumentTypeID", ET.Lib.CommonData.Enums.DocumentType.DebitOrderAuthority);
          cProc.Parameters.AddWithValue("@CreatedBy", ET.Lib.Security.ETWebSecurity.CurrentIdentity().UserID);
          cProc.CommandType = CommandType.StoredProcedure;
          cProc.FetchType = Singular.CommandProc.FetchTypes.None;
          cProc = cProc.Execute();
        }
        else if (!save.Success)
        {
          if (save.Error is object)
          {
            throw save.Error;
          }

          var apiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(apiErrorList, investor);
          response.APIValidationMessageList = apiErrorList;
        }

        return response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          Singular.Web.WebError.LogError(DataPortalEx);
          throw new System.Web.HttpException(500, $"An error has occurred. Please try again. If the error persists, please contact an administrator.");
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
    /// Updates investor address details only.
    /// </summary>
    [HttpPut]
    [Route("put-investor-tax-details")]
    public APIResponse PutInvestorTaxDetail([System.Web.Http.FromBody()] Models.InvestorTaxDetail InvestorTaxDetailModel)
    {
      var Investor = ET.Lib.Investors.Investor.GetInvestor() ?? throw new ArgumentNullException("Investor not found");

      try
      {
        Investor.TaxNumber = String.IsNullOrEmpty(InvestorTaxDetailModel.TaxNumber) ? "0000000000" : InvestorTaxDetailModel.TaxNumber;

        if (Investor.TaxNumber == "0000000000")
        {
          DocumentController.RemoveOldDocument((int)ET.Lib.CommonData.Enums.DocumentType.TaxDocument);
        }

        foreach (Models.InvestorForeignTax foreignTaxModel in InvestorTaxDetailModel.InvestorForeignTaxes) {
          Investor.InvestorForeignTaxList.Add(new InvestorForeignTax
          {
            CountryID = foreignTaxModel.CountryID,
            TaxNumber = foreignTaxModel.TaxNumber
          });
        };

        var Response = new APIResponse();
        Singular.SaveHelper Save = Investor.TrySave(typeof(InvestorList));

        Response.GUID = Investor.Guid;
        Response.ObjectType = Investor.GetType().Name;
        Response.Success = Save.Success;

       if (!Save.Success)
        {
          if (Save.Error is object)
          {
            throw Save.Error;
          }

          var ApiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(ApiErrorList, Investor);
          Response.APIValidationMessageList = ApiErrorList;
        }

        return Response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, $"A database error occurred: ({Singular.Debug.RecurseExceptionMessage(InnerEx)}");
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
  }
}