using System;
using System.Collections.Generic;
using System.Web.Http;
using ET.Lib.Security;

namespace ET.Api.Controllers
{
  public class TradeRequestController : System.Web.Http.ApiController
  {
    /// <summary>
    /// This method create a purchase to be submitted to global when the scheduler runs.
    /// </summary>
    [HttpPost]
    public APIResponse Purchase([System.Web.Http.FromBody()] Models.TradeRequests.Purchase Model)
    {
      Singular.Web.WebError.LogError("Purchase - ControllerMethod", "", $"Starting Purchase", "", $"{DateTime.Now} - InvestorID: {Model.InvestorID}, PortfolioTypeID: {Model.PortfolioTypeID}");

      Singular.Web.WebError.LogError("Purchase", "", $"Starting authorisation check", "", DateTime.Now.ToString());
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(Model.InvestorID);
      Singular.Web.WebError.LogError("Purchase", "", $"Authorisation check completed", "", DateTime.Now.ToString());

      // First Check OTP
      var OTPCheck = APIHelpers.VerifyOTP(Model.OTP, (int)ETWebSecurity.CurrentIdentity().PrincipalInvestorID);
      Singular.Web.WebError.LogError("Purchase", "", $"OTP verification completed", "", DateTime.Now.ToString());

      if (!OTPCheck.Success)
      {
        return OTPCheck;
      }

      Singular.Web.WebError.LogError("Purchase", "", $"Starting trade request creation", "", DateTime.Now.ToString());
      var tb = ET.Lib.Integration.InvestorIntegration.CreatePurchaseTradeRequest(Model);
      Singular.Web.WebError.LogError("Purchase", "", $"Trade request creation completed", "", DateTime.Now.ToString());

      var Response = new APIResponse();
      Singular.Web.WebError.LogError("Purchase", "", $"Starting save operation", "", DateTime.Now.ToString());
      var save = tb.TrySave(typeof(ET.Lib.Trades.TradeBatchList));
      Singular.Web.WebError.LogError("Purchase", "", $"Save operation completed at", "", DateTime.Now.ToString());
      Response.Success = save.Success;
      Response.GUID = tb.Guid;

      if (!save.Success)
      {
        if (save.Error != null)
        {
          throw save.Error;
        }

        var ApiErrorList = new List<APIValidationMessage>();
        APIHelpers.BuildErrorLists(ApiErrorList, tb);
        Response.APIValidationMessageList = ApiErrorList;
      }

      Singular.Web.WebError.LogError("Purchase  - ControllerMethod - Method Complete", "", $"Purchase method completed", "", DateTime.Now.ToString());
      return Response;
    }

    /// <summary>
    /// This method create a Sale Request to be submitted to global when the scheduler runs.
    /// </summary>
    [HttpPost]
    public APIResponse Sale([System.Web.Http.FromBody()] Models.TradeRequests.Sale Model)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(Model.InvestorID);

      // First Check OTP
      Singular.Web.WebError.LogError("Before VerifyOTP", "", "Entering function", "", "");
      var OTPCheck = Api.APIHelpers.VerifyOTP(Model.OTP, (int)ETWebSecurity.CurrentIdentity().PrincipalInvestorID);
      Singular.Web.WebError.LogError("After VerifyOTP", "", "Entering function", "", "");

      if (!OTPCheck.Success)
      {
        return OTPCheck;
      }

      var tb = ET.Lib.Integration.InvestorIntegration.CreateSaleTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.Amount, Model.InvestorID);
      var Response = new Api.APIResponse();
      var save = tb.TrySave(typeof(ET.Lib.Trades.TradeBatchList));
      Response.Success = save.Success;
      Response.GUID = tb.Guid;

      if (!save.Success)
      {
        if (save.Error != null)
        {
          throw save.Error;
        }

        var ApiErrorList = new List<Api.APIValidationMessage>();
        Api.APIHelpers.BuildErrorLists(ApiErrorList, tb);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// This method is used to transfer one instrument to another.
    /// Currently only used the switch from the Money market Instrument but can be used for any switch.
    /// </summary>
    [HttpPost]
    public APIResponse Switch([System.Web.Http.FromBody()] Models.TradeRequests.Switch Model)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(Model.InvestorID);

      // First Check OTP
      var OTPCheck = Api.APIHelpers.VerifyOTP(Model.OTP, (int)ETWebSecurity.CurrentIdentity().PrincipalInvestorID);
      if (!OTPCheck.Success)
      {
        return OTPCheck;
      }

      var tb = ET.Lib.Integration.InvestorIntegration.CreateSwitchTradeRequest(Model.PortfolioTypeID, Model.InstrumentID_From, Model.SwitchToInstrumentDetails, Model.Amount, Model.InvestorID);
      var Response = new Api.APIResponse();
      var save = tb.TrySave(typeof(ET.Lib.Trades.TradeBatchList));
      Response.Success = save.Success;
      Response.GUID = tb.Guid;

      if (!save.Success)
      {
        if (save.Error != null)
        {
          throw save.Error;
        }

        var ApiErrorList = new List<Api.APIValidationMessage>();
        Api.APIHelpers.BuildErrorLists(ApiErrorList, tb);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }
  }
}