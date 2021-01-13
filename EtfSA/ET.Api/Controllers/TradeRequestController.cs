namespace ET.Api.Controllers
{
  using System.Web.Mvc;
  using System.Collections.Generic;

  public class TradeRequestController : APIControllerBase<ETLib.Trades.TradeBatch, ETLib.Trades.TradeBatchList, Models.TradeRequests.TradeRequest>
  {
    /// <summary>
    /// This method create a purchase to be submitted to global when the scheduler runs.
    /// </summary>
    [HttpPost]
    public APIResponse Purchase([System.Web.Http.FromBody()] Models.TradeRequests.Purchase Model)
    {
      // First Check OTP
      var OTPCheck = APIHelpers.VerifyOTP(Model.OTP);

      if (!OTPCheck.Success)
      { 
        return OTPCheck; 
      }
      
      var tb = ETLib.Integration.InvestorIntegration.CreatePurchaseTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.PaymentMethodID, Model.Amount);
      var Response = new APIResponse();
      var save = tb.TrySave(typeof(ETLib.Trades.TradeBatchList));
      Response.Success = save.Success;
      Response.GUID = tb.Guid;

      if (!save.Success)
      {
        if (save.Error != null)
        {
          throw save.Error;
        }

        var ApiErrorList = new List<APIValidationMessage>();
        APIHelpers.BuildErrorLists(ref ApiErrorList, tb);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// This method create a Sale Request to be submitted to global when the scheduler runs.
    /// </summary>
    [HttpPost]
    public APIResponse Sale([System.Web.Http.FromBody()] Models.TradeRequests.Sale Model)
    {
      // First Check OTP
      Singular.Web.WebError.LogError("Before VerifyOTP", "", "Entering function", "", "");
      var OTPCheck = Api.APIHelpers.VerifyOTP(Model.OTP);
      Singular.Web.WebError.LogError("After VerifyOTP", "", "Entering function", "", "");

      if (!OTPCheck.Success)
      {
        return OTPCheck;
      }
        
      var tb = ETLib.Integration.InvestorIntegration.CreateSaleTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.Amount);
      var Response = new Api.APIResponse();
      var save = tb.TrySave(typeof(ETLib.Trades.TradeBatchList));
      Response.Success = save.Success;
      Response.GUID = tb.Guid;

      if (!save.Success)
      {
        if (save.Error != null)
        {
          throw save.Error;
        }

        var ApiErrorList = new List<Api.APIValidationMessage>();
        Api.APIHelpers.BuildErrorLists(ref ApiErrorList, tb);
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
      // First Check OTP
      var OTPCheck = Api.APIHelpers.VerifyOTP(Model.OTP);
      if (!OTPCheck.Success)
      {
        return OTPCheck;
      }

      var tb = ETLib.Integration.InvestorIntegration.CreateSwitchTradeRequest(Model.PortfolioTypeID, Model.InstrumentID_From, Model.InstrumentID_To, Model.Amount);
      var Response = new Api.APIResponse();
      var save = tb.TrySave(typeof(ETLib.Trades.TradeBatchList));
      Response.Success = save.Success;
      Response.GUID = tb.Guid;

      if (!save.Success)
      {
        if (save.Error != null)
        {
          throw save.Error;
        }

        var ApiErrorList = new List<Api.APIValidationMessage>();
        Api.APIHelpers.BuildErrorLists(ref ApiErrorList, tb);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }
  }
}