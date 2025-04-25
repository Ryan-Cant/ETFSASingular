using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Http;
using ET.Api.Models.Enums;
using ET.Api.Models.Investors;
using ET.Api.Services;
using ET.Lib.Investors;
using ET.Lib.Security;

namespace ET.Api.Controllers
{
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

    protected override void SetModelCustomMappedProperties(Models.Investor Model, ET.Lib.Investors.Investor BusinessObject)
    {
      Model.InvestorFICAStatusIdentity = BusinessObject.InvestorFICAStatusIDIdentity;
      Model.IdentityStatusReason = BusinessObject.IdentityFailedReason;
      Model.InvestorFICAStatusAddress = BusinessObject.InvestorFICAStatusIDAddress;
      Model.AddressStatusReason = BusinessObject.AddressFailedReason;
      Model.InvestorFICAStatusTaxNumber = BusinessObject.InvestorFICAStatusIDTaxNumber;
      Model.TaxStatusReason = BusinessObject.TaxFailedReason;

      if (BusinessObject.InvestorCommunicationPreferenceList != null && BusinessObject.InvestorCommunicationPreferenceList.Count > 0)
      {
        Model.OTPMethod = (int)BusinessObject.InvestorCommunicationPreferenceList.GetItemByType((int)ET.Lib.CommonData.Enums.CommunicationTypes.OTP).CommunicationPreferenceTypeID;
      }
    }

    #endregion

    /// <summary>
    /// This methods returns the current logged in Investor.
    /// </summary>
    [HttpGet]
    [Route("GetInvestor/{investorId}")]
    public Models.Investor GetInvestor([FromUri] int InvestorID)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(InvestorID);

      var Investor = Lib.Investors.Investor.GetInvestor(InvestorID, true) ?? throw new Exception("Investor not found");

      var InvestorModel = new Models.Investor()
      {
        InvestorID = Investor.InvestorID,
        InvestorTypeID = Investor.InvestorTypeID ?? 0,
        InvestorStatusID = Investor.InvestorStatusID ?? 0,
        Guid = Investor.Guid,
        FirstName = Investor.FirstName,
        Surname = Investor.Surname,
        EmailAddress = Investor.EmailAddress,
        CellNo = Investor.CellNo,
        IDNo = Investor.IDNo,
        PassportCountryOfIssueID = Investor.PassportCountryOfIssueID,
        BirthDate = Investor.BirthDate,
        OTPMethod = (int)Investor.InvestorCommunicationPreferenceList.GetItemByType((int)ET.Lib.CommonData.Enums.CommunicationTypes.OTP).CommunicationPreferenceTypeID,

        InvestorFICAStatusIdentity = Investor.InvestorFICAStatusIDIdentity,
        IdentityStatusReason = Investor.IdentityFailedReason,
        InvestorFICAStatusAddress = Investor.InvestorFICAStatusIDAddress,
        AddressStatusReason = Investor.AddressFailedReason,
        HideTour = Investor.HideTour,
        InvestorFICAStatusTaxNumber = Investor.InvestorFICAStatusIDTaxNumber,
        TaxStatusReason = Investor.TaxFailedReason,
        AddressDetails =
        {
          CountryID = Investor.CountryID ?? 0,
          ProvinceID = Investor.ProvinceID ?? 0,
          AddressLine1 = Investor.AddressLine1,
          AddressLine2 = Investor.AddressLine2,
          AddressLine3 = Investor.AddressLine3,
          City = Investor.City,
          Suburb = Investor.Suburb,
          PostalCode = Investor.PostalCode,
          DocumentId = Investor.AddressDocumentID
        },
        InvestorTaxDetail =
        {
          TaxNumber = Investor.TaxNumber,
          DocumentId = Investor.TaxDocumentID,
          InvestorForeignTaxes = Investor.InvestorForeignTaxList.ConvertToApiList()
        },
        ExternalRegistrationID = Investor.ExternalRegistrationID,
        ExternalRegistrationStepID = Investor.ExternalRegistrationStepID,
        WorkflowID = ET.Lib.CommonData.Lists.InvestorTypeList.Where(c => c.InvestorTypeID == Investor.InvestorTypeID).FirstOrDefault().WorkflowID
      };

      var activeAccounts = Investor.InvestorBankDetailList.Where(c => !c.OldInd);

      var primaryAccount = activeAccounts.FirstOrDefault(c => !c.ThirdPartyInd);
      if (primaryAccount != null)
      {
        InvestorModel.PrimaryBankDetails = primaryAccount.ConvertToApiModel();
      }

      var thirdPartyAccount = activeAccounts.FirstOrDefault(c => c.ThirdPartyInd);
      if (thirdPartyAccount != null)
      {
        InvestorModel.ThirdPartyBankDetails = thirdPartyAccount.ConvertToApiModel();
      }

      foreach (var investorLink in Investor.InvestorLinkList)
      {
        var linkedInvestor = ET.Lib.Investors.InvestorList.GetInvestorList(investorLink.LinkedInvestorID, false).FirstOrDefault();

        var linkedInvestorModel = new Models.Investor()
        {
          InvestorID = linkedInvestor.InvestorID,
          InvestorTypeID = linkedInvestor.InvestorTypeID ?? 0,
          InvestorStatusID = linkedInvestor.InvestorStatusID ?? 0,
          Guid = linkedInvestor.Guid,
          FirstName = linkedInvestor.FirstName,
          Surname = linkedInvestor.Surname,
          EmailAddress = linkedInvestor.EmailAddress,
          CellNo = linkedInvestor.CellNo,
          IDNo = linkedInvestor.IDNo,
          PassportCountryOfIssueID = linkedInvestor.PassportCountryOfIssueID,
          BirthDate = linkedInvestor.BirthDate,
          OTPMethod = (int)linkedInvestor.InvestorCommunicationPreferenceList.GetItemByType((int)ET.Lib.CommonData.Enums.CommunicationTypes.OTP).CommunicationPreferenceTypeID,

          InvestorFICAStatusIdentity = linkedInvestor.InvestorFICAStatusIDIdentity,
          IdentityStatusReason = linkedInvestor.IdentityFailedReason,
          InvestorFICAStatusAddress = linkedInvestor.InvestorFICAStatusIDAddress,
          AddressStatusReason = linkedInvestor.AddressFailedReason,
          HideTour = linkedInvestor.HideTour,
          InvestorFICAStatusTaxNumber = linkedInvestor.InvestorFICAStatusIDTaxNumber,
          TaxStatusReason = linkedInvestor.TaxFailedReason,
          AddressDetails =
        {
          CountryID = linkedInvestor.CountryID ?? 0,
          ProvinceID = linkedInvestor.ProvinceID ?? 0,
          AddressLine1 = linkedInvestor.AddressLine1,
          AddressLine2 = linkedInvestor.AddressLine2,
          AddressLine3 = linkedInvestor.AddressLine3,
          City = linkedInvestor.City,
          Suburb = linkedInvestor.Suburb,
          PostalCode = linkedInvestor.PostalCode,
          DocumentId = linkedInvestor.AddressDocumentID
        },
          InvestorTaxDetail =
        {
          TaxNumber = linkedInvestor.TaxNumber,
          DocumentId = linkedInvestor.TaxDocumentID,
          InvestorForeignTaxes = linkedInvestor.InvestorForeignTaxList.ConvertToApiList()
        },
          ExternalRegistrationID = linkedInvestor.ExternalRegistrationID,
          ExternalRegistrationStepID = linkedInvestor.ExternalRegistrationStepID,
          WorkflowID = ET.Lib.CommonData.Lists.InvestorTypeList.Where(c => c.InvestorTypeID == linkedInvestor.InvestorTypeID).FirstOrDefault().WorkflowID
        };

        InvestorModel.LinkedInvestorList.Add(linkedInvestorModel);
      }

      return InvestorModel;
    }

    /// <summary>
    /// Method used to Change the Investor's Cell Number.
    /// An OTP will be generated and split, the first half is sent to the new number and the other half to the Email Address.
    /// Notifications will be sent to The old number and Email.
    /// </summary>
    /// <param name="CellNo"></param>
    [HttpPost()]
    [Route("ChangeCellNo")]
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
    /// <param name="communicationPreferenceTypeID"></param>
    [HttpPost]
    [Route("begin-change-otp-method/{communicationPreferenceTypeID}")]
    public APIResponse BeginChangeOTPMethod([FromUri] int communicationPreferenceTypeID)
    {
      var investor = ET.Lib.Investors.Investor.GetInvestor();
      string result = ET.Lib.Integration.InvestorIntegration.SendOTPChangeOTPMethod(investor, communicationPreferenceTypeID);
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
    /// Changes the otp preference once the opt has been entered by the user.
    /// </summary>
    /// <param name="otp">One time pin.</param>
    [HttpPost]
    [Route("end-change-otp-method")]
    public string EndChangeOTPMethod([FromBody] string otp)
    {
      var investor = Investor.GetInvestor();

      return Lib.Integration.InvestorIntegration.VerifyOTPMethod(investor, otp);
    }

    /// <summary>
    /// This method is used to verify the Investor's new Cell Number.
    /// The OTP provided will be the concatenated OTP from the SMS and the Email.
    /// </summary>
    /// <param name="OTP"></param>
    [HttpPost]
    [Route("VerifyCellNo")]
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

    [HttpPost]
    [Route("verify-idno")]
    public IDCheckResult CheckIDNumber([FromUri] int investorId, [FromUri] string idNo)
    {
      return Lib.IDChecker.CheckIDNo(investorId, idNo);
    }

    /// <summary>
    /// Updates the Investor Status to "Ready to Invest", provided the user has been FICA verified.
    /// </summary>
    [System.Web.Mvc.HttpPost]
    [System.Web.Mvc.Route("PutReadyToInvest")]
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
    /// Updates investor details and validates rules based on current investor status.
    /// Password is required if the investor
    /// </summary>
    [HttpPut]
    [System.Web.Mvc.Route("PutInvestor")]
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
        investor.TaxNumber = InvestorModel.InvestorTaxDetail.TaxNumber;
        investor.AddressLine1 = InvestorModel.AddressDetails.AddressLine1;
        investor.AddressLine2 = InvestorModel.AddressDetails.AddressLine2;
        investor.AddressLine3 = InvestorModel.AddressDetails.AddressLine3;
        investor.City = InvestorModel.AddressDetails.City;
        investor.Suburb = InvestorModel.AddressDetails.Suburb;
        investor.PostalCode = InvestorModel.AddressDetails.PostalCode;
        investor.ProvinceID = InvestorModel.AddressDetails.ProvinceID;
        investor.CountryID = InvestorModel.AddressDetails.CountryID;
        investor.AddressFailedReason = InvestorModel.AddressStatusReason;
        investor.HideTour = InvestorModel.HideTour;
        investor.InvestorFICAStatusIDTaxNumber = InvestorModel.InvestorFICAStatusTaxNumber;
        investor.TaxFailedReason = InvestorModel.TaxStatusReason;
        investor.InvestorTypeID = InvestorModel.InvestorTypeID;
        investor.ExternalRegistrationStepID = InvestorModel.ExternalRegistrationStepID;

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
    public Models.Investors.InvestorAddressDetail GetInvestorAddressDetails()
    {

      var investor = Investor.GetInvestorNoChildren() ?? throw new Exception("Investor not found");
      var investorModel = new Models.Investors.InvestorAddressDetail()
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
    [Route("address-details")]
    public void UpdateInvestorAddressDetail([FromBody] UpdateAddressCommand command)
    {
      var investor = Investor.GetInvestor(command.InvestorId, false) ?? throw new ArgumentNullException("Investor not found");

      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investor.InvestorID);

      var addressDetail = command.AddressDetail;

      investor.AddressLine1 = addressDetail.AddressLine1;
      investor.AddressLine2 = addressDetail.AddressLine2;
      investor.AddressLine3 = addressDetail.AddressLine3;
      investor.City = addressDetail.City;
      investor.Suburb = addressDetail.Suburb;
      investor.PostalCode = addressDetail.PostalCode;
      investor.ProvinceID = addressDetail.ProvinceID;
      investor.CountryID = addressDetail.CountryID;

      var file = Lib.Documents.DocumentHelper.GetInvestorDocument(command.DocumentId);

      var investorDocument = investor.InvestorDocumentList.AddNew();
      investorDocument.DocumentID = file.DocumentID;
      investorDocument.DocumentTypeID = (int)DocumentType.ProofOfAddress;

      APIHelpers.AssertSaveResult(investor.TrySave());

      this.VerifyFicaDocument(investor, file, DocumentType.ProofOfAddress);
    }

    /// <summary>
    /// Updates investor bank details.
    /// </summary>
    [HttpPut]
    [Route("bank-details")]
    public void UpdateInvestorBankDetail([FromBody()] List<Models.Investors.InvestorBankDetail> bankDetails)
    {
      // The bank details list will always be for the same investor
      var investor = Investor.GetInvestor(bankDetails.First().InvestorID, false) ?? throw new ArgumentNullException("Investor not found");

      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investor.InvestorID);

      foreach (var bankDetail in bankDetails)
      {
        var investorBankDetail = new Lib.Investors.InvestorBankDetail()
        {
          BankID = bankDetail.BankID,
          FirstName = bankDetail.IsThirdParty ? bankDetail.FirstName : investor.FirstName,
          Surname = bankDetail.IsThirdParty ? bankDetail.Surname : investor.Surname,
          BankAccountTypeID = bankDetail.BankAccountTypeID,
          BranchCode = bankDetail.BranchCode,
          AccountNo = bankDetail.AccountNo,
          ThirdPartyIDNo = bankDetail.ThirdPartyIDNo,
        };

        if (bankDetail.DocumentID != null)
        {
          Lib.Documents.DocumentHelper.AssertInvestorDocument(bankDetail.DocumentID.Value);

          var bankDocument = investorBankDetail.InvestorBankDetailDocumentList.AddNew();
          bankDocument.DocumentID = bankDetail.DocumentID.Value;
          bankDocument.DocumentTypeID = (int)DocumentType.DebitOrderAuthority;
        }

        investor.InvestorBankDetailList.Add(investorBankDetail);
      }

      APIHelpers.AssertSaveResult(investor.TrySave());
    }

    /// <summary>
    /// Updates investor address details only.
    /// </summary>
    [HttpPut]
    [Route("tax-details")]
    public void UpdateInvestorTaxDetail([FromBody] Models.Investors.InvestorTaxDetail taxDetail)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(taxDetail.InvestorId);

      // Need the full investor with child lists in order to add / update / delete foreign tax details.
      var investor = Investor.GetInvestor(taxDetail.InvestorId, true) ?? throw new Exception("Investor not found");

      Singular.Documents.Document taxDoc = null;

      investor.TaxNumber = string.IsNullOrWhiteSpace(taxDetail.TaxNumber) ? "0000000000" : taxDetail.TaxNumber;

      investor.InvestorForeignTaxList.UpdateFromApi(taxDetail.InvestorForeignTaxes);

      if (taxDetail.DocumentId != null && (investor.TaxDocumentID ?? 0) != taxDetail.DocumentId)
      {
        taxDoc = Lib.Documents.DocumentHelper.GetInvestorDocument(taxDetail.DocumentId.Value);

        var investorDocument = investor.InvestorDocumentList.AddNew();
        investorDocument.DocumentTypeID = (int)DocumentType.TaxDocument;
        investorDocument.DocumentID = taxDoc.DocumentID;
      }

      APIHelpers.AssertSaveResult(investor.TrySave());

      if (taxDoc != null)
      {
        this.VerifyFicaDocument(investor, taxDoc, DocumentType.TaxDocument);
      }
    }

    /// <summary>
    /// Updates the current investors id number and links the identity documents to the investor.
    /// </summary>
    [HttpPost]
    [Route("investor-identity")]
    public void UpdateInvestorIdentity([FromBody] UpdateIdentityCommand command)
    {
      command.AssertValid();

      var investor = Investor.GetInvestorNoChildren();
      if (investor.InvestorID != command.InvestorId)
      {
        throw new Models.InvalidDomainOperationException("Investor id must match the users selected investor id.");
      }

      investor.IDTypeID = (int)command.IDType;
      investor.ForeignInvestor = command.IDType == IDType.Passport;
      investor.Gender = command.Gender != null ? command.Gender.ToString() : string.Empty;
      investor.BirthDate = command.BirthDate;
      investor.IDNo = command.IdNo;
      investor.PassportCountryOfIssueID = command.CountryId != 0 ? command.CountryId : (int)ET.Lib.CommonData.Enums.Country.SouthAfrica;

      Singular.Documents.Document file;

      if (command.AdditionalDocumentId is null)
      {
        file = Lib.Documents.DocumentHelper.GetInvestorDocument(command.DocumentId);
      }
      else
      {
        var combiningService = new DocumentCombiningService();
        file = combiningService.CombineAndSaveInvestorDocuments(investor.InvestorID, command.DocumentId, command.AdditionalDocumentId.Value, "IdCard");
      }

      var investorDocument = investor.InvestorDocumentList.AddNew();
      investorDocument.DocumentID = file.DocumentID;
      investorDocument.DocumentTypeID = (int)DocumentType.Identity;

      APIHelpers.AssertSaveResult(investor.TrySave());

      this.VerifyFicaDocument(investor, file, DocumentType.Identity);
    }

    private void VerifyFicaDocument(Investor investor, Singular.Documents.Document document, DocumentType documentType)
    {
      if (!Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CodeFuncAPISettings>().BypassFicaSubmit)
      {
        try
        {
          ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(investor, document, (int)documentType);
        }
        catch (Exception)
        {
          // TODO: this should mark a status on the document / investor. The user shouldn't have to do it.
          //throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Automated FICA Verification Failed: Please Contact the call center for manual document verification.");
        }
      }
    }

    /// <summary>
    /// This methods returns the current logged in Investor's details needed for the OTP.
    /// </summary>
    [HttpGet]
    [Route("GetInvestorOTPDetails/{investorId}")]
    public Models.Investors.InvestorOTPDetails GetInvestorOTPDetails([FromUri] int InvestorID)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(InvestorID);

      var Investor = Lib.Investors.Investor.GetInvestor(InvestorID, true);

      var InvestorModel = new Models.Investors.InvestorOTPDetails()
      {
        EmailAddress = Investor.EmailAddress,
        CellNo = Investor.CellNo,
        OTPMethod = (int)Investor.InvestorCommunicationPreferenceList.GetItemByType((int)ET.Lib.CommonData.Enums.CommunicationTypes.OTP).CommunicationPreferenceTypeID,
      };

      return InvestorModel;
    }

  }
}