namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using Microsoft.AspNetCore.Mvc;
  using Microsoft.VisualBasic;

  public class RecurringTradeRequestController : APIControllerBase<ETLib.Trades.RecurringTradeRequest, ETLib.Trades.RecurringTradeRequestList, Models.RecurringTradeRequest>
  {
    /// <summary>
    /// Returns a list of all recurring trade requests for the specified PortfolioTypeID.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [Route("api/[controller]/GetRecurringTradeRequestList")]
    [HttpGet]
    public List<Models.RecurringTradeRequest> GetRecurringTradeRequestList(int PortfolioTypeID)
    {
      var Investor = ETLib.Investors.Investor.GetInvestorFromIdentity();
      var Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID);
      int? PortfolioID = default;
      ETLib.Trades.RecurringTradeRequestList rtrl;

      // Dim pt = ETLib.CommonData.Lists.PortFolioTypeList.GetItem(PortfolioTypeID)
      // Dim a = ETLib.API.GlobalAPI.Contributions.GetRecurringContribution(Investor.IDNo, pt.TaxFree)

      if (!Information.IsNothing(Portfolio))
      {
        PortfolioID = Portfolio.PortfolioID;
        rtrl = ETLib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(PortfolioID);
        if (Singular.Misc.IsNullNothingOrEmpty(rtrl) || rtrl.Count == 0)
        {
          rtrl = ETLib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(PortfolioID, true);
        }
      }
      else
      {
        PortfolioID = (int?)Singular.Misc.ZeroNothing(PortfolioID);
        rtrl = ETLib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(default, Investor.InvestorID);
        if (Singular.Misc.IsNullNothingOrEmpty(rtrl) || rtrl.Count == 0)
        {
          rtrl = ETLib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(default, true, Investor.InvestorID);
        }
      }

      var RecurringTradeRequestList = new List<Models.RecurringTradeRequest>();
      
      if (!Singular.Misc.IsNullNothingOrEmpty(rtrl) && rtrl.Count >= 1)
      {
        // rtr = rtrl(0)
        foreach (var rtr in rtrl)
        {
          foreach (var Detail in rtr.RecurringTradeRequestDetailList)
          {
            var RecurringTradeRequest = new Models.RecurringTradeRequest();
            RecurringTradeRequest.RecurringTradeRequestID = Detail.GetParent().RecurringTradeRequestID;
            RecurringTradeRequest.PortfolioID = (int)Detail.GetParent().PortfolioID;
            RecurringTradeRequest.DebitOrderDay = Detail.GetParent().DebitOrderDay;
            RecurringTradeRequest.InstrumentID = (int)Detail.InstrumentID;
            RecurringTradeRequest.Amount = Detail.Amount;
            RecurringTradeRequest.PortfolioTypeID = PortfolioTypeID;
            RecurringTradeRequestList.Add(RecurringTradeRequest);
          }
        }
      }

      return RecurringTradeRequestList;
    }

    /// <summary>
    /// Inserts or Updates the recurring trade request.
    /// </summary>
    /// <param name="Model"></param>
    [Route("api/[controller]/PostRecurringTradeRequest")]
    [HttpPost]
    public APIResponse PostRecurringTradeRequest([FromBody()] Models.RecurringTradeRequestPost Model)
    {
      // First Check OTP
      var OTPCheck = APIHelpers.VerifyOTP(Model.OTP);
      
      if (!OTPCheck.Success)
        return OTPCheck;
      var rtr = ETLib.Integration.InvestorIntegration.CreateRecurringTradeRequest(Model.PortfolioTypeID, Model.DebitOrderDay, Model.InstrumentID, Model.Amount);
      var Response = new APIResponse();
      {
        var withBlock = rtr.TrySave(typeof(ETLib.Trades.RecurringTradeRequestList));
        Response.Success = withBlock.Success;
        Response.GUID = rtr.Guid;
        
        if (!withBlock.Success)
        {
          if (withBlock.Error is object)
          {
            throw withBlock.Error;
          }

          var ApiErrorList = new List<APIValidationMessage>();
          APIHelpers.BuildErrorLists(ref ApiErrorList, rtr);
          Response.APIValidationMessageList = ApiErrorList;
        }
      }

      return Response;
    }

    /// <summary>This method cancels the recurring Trade requests
    /// </summary>
    [Route("api/[controller]/CancelRecurringTradeRequest")]
    [HttpPost]
    public APIResponse CancelRecurringTradeRequest([FromBody()] Models.RecurringTradeRequestCancel Model)
    {
      var rtr = ETLib.Integration.InvestorIntegration.CancelRecurringTradeRequest(Model.PortfolioTypeID, Model.InstrumentID);
      var Response = new APIResponse();
      if (rtr is null)
      {
        var ApiErrorList = new List<APIValidationMessage>();
        var ApiMessage = new APIValidationMessage();
        ApiMessage.Detail = "Recurring Trade Request not found";
        ApiErrorList.Add(ApiMessage);
        Response.APIValidationMessageList = ApiErrorList;
        return Response;
      }

      {
        var withBlock = rtr.TrySave(typeof(ETLib.Trades.RecurringTradeRequestList));
        Response.Success = withBlock.Success;
        Response.GUID = rtr.Guid;
        if (!withBlock.Success)
        {
          if (withBlock.Error is object)
          {
            throw withBlock.Error;
          }
        }
      }

      return Response;
    }

    /// <summary>
    /// Returns all Debit Order Days
    /// </summary>
    [Route("api/[controller]/GetDebitOrderDaysList")]
    [HttpGet]
    public List<Models.DebitOrderDays> GetDebitOrderDaysList()
    {
      var Dod = Enum.GetValues(typeof(ETLib.CommonData.Enums.DebitOrderDays));
      var DebitOrderDaysList = new List<Models.DebitOrderDays>();
      foreach (var Detail in Dod)
      {
        var DebitOrderDay = new Models.DebitOrderDays();
        DebitOrderDay.DayOfMonth = Detail.GetHashCode();
        DebitOrderDay.Description = Detail.ToString();
        DebitOrderDaysList.Add(DebitOrderDay);
      }

      return DebitOrderDaysList;
    }
  }
}