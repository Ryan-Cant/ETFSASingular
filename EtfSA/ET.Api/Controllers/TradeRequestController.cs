namespace ET.Api.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using System.Collections.Generic;

  public class TradeRequestController : APIControllerBase<ETLib.Trades.TradeBatch, ETLib.Trades.TradeBatchList, Models.TradeRequests.TradeRequest>
  {
    /// <summary>
    /// This method create a purchase to be submitted to global when the scheduler runs.
    /// </summary>
    [Route("api/[controller]/Purchase")]
    [HttpPost]
    public APIResponse Purchase([FromBody()] Models.TradeRequests.Purchase Model)
    {
      // First Check OTP
      var OTPCheck = APIHelpers.VerifyOTP(Model.OTP);
      if (!OTPCheck.Success)
        return OTPCheck;
      var tb = ETLib.Integration.InvestorIntegration.CreatePurchaseTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.PaymentMethodID, Model.Amount);
      var Response = new APIResponse();
      {
        var withBlock = tb.TrySave(typeof(ETLib.Trades.TradeBatchList));
        Response.Success = withBlock.Success;
        Response.GUID = tb.Guid;
        if (!withBlock.Success)
        {
          if (withBlock.Error is object)
          {
            throw withBlock.Error;
          }

          var ApiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(ref ApiErrorList, tb);
          Response.APIValidationMessageList = ApiErrorList;
        }
      }

      return Response;
    }

    /// <summary>
    /// This method create a Sale Request to be submitted to global when the scheduler runs.
    /// </summary>
    [Route("api/[controller]/Sale")]
    [HttpPost]
    public APIResponse Sale([FromBody()] Models.TradeRequests.Sale Model)
    {
      // First Check OTP
      Singular.Web.WebError.LogError("Before VerifyOTP", "", "Entering function", "", "");
      var OTPCheck = Api.APIHelpers.VerifyOTP(Model.OTP);
      Singular.Web.WebError.LogError("After VerifyOTP", "", "Entering function", "", "");
      if (!OTPCheck.Success)
        return OTPCheck;
      var tb = ETLib.Integration.InvestorIntegration.CreateSaleTradeRequest(Model.PortfolioTypeID, Model.InstrumentID, Model.Amount);
      var Response = new Api.APIResponse();
      {
        var withBlock = tb.TrySave(typeof(ETLib.Trades.TradeBatchList));
        Response.Success = withBlock.Success;
        Response.GUID = tb.Guid;
        if (!withBlock.Success)
        {
          if (withBlock.Error is object)
          {
            throw withBlock.Error;
          }

          var ApiErrorList = new List<Api.APIValidationMessage>();
          Api.APIHelpers.BuildErrorLists(ref ApiErrorList, tb);
          Response.APIValidationMessageList = ApiErrorList;
        }
      }

      return Response;
    }

    /// <summary>
    /// This method is used to transfer one instrument to another.
    /// Currently only used the switch from the Money market Instrument but can be used for any switch.
    /// </summary>
    [Route("api/[controller]/Switch")]
    [HttpPost]
    public APIResponse Switch([FromBody()] Models.TradeRequests.Switch Model)
    {
      // First Check OTP
      var OTPCheck = Api.APIHelpers.VerifyOTP(Model.OTP);
      if (!OTPCheck.Success)
        return OTPCheck;
      // Dim mPercentage As Decimal = 0D
      // If Model.WithdrawAll Then
      // mPercentage = 100.0
      // End If

      var tb = ETLib.Integration.InvestorIntegration.CreateSwitchTradeRequest(Model.PortfolioTypeID, Model.InstrumentID_From, Model.InstrumentID_To, Model.Amount);
      var Response = new Api.APIResponse();
      {
        var withBlock = tb.TrySave(typeof(ETLib.Trades.TradeBatchList));
        Response.Success = withBlock.Success;
        Response.GUID = tb.Guid;
        if (!withBlock.Success)
        {
          if (withBlock.Error is object)
          {
            throw withBlock.Error;
          }

          var ApiErrorList = new List<Api.APIValidationMessage>();
          Api.APIHelpers.BuildErrorLists(ref ApiErrorList, tb);
          Response.APIValidationMessageList = ApiErrorList;
        }
      }

      return Response;
    }
  }
}