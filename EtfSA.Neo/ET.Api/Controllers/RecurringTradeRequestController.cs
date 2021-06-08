namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Web.Http;
  using Microsoft.VisualBasic;

  public class RecurringTradeRequestController : APIControllerBase<ET.Lib.Trades.RecurringTradeRequest, ET.Lib.Trades.RecurringTradeRequestList, Models.RecurringTradeRequest>
  {
    /// <summary>
    /// Returns a list of all recurring trade requests for the specified PortfolioTypeID.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [HttpGet]
    public List<Models.RecurringTradeRequest> GetRecurringTradeRequestList(int PortfolioTypeID)
    {
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      var Portfolio = ET.Lib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID);
      int? PortfolioID = default;
      ET.Lib.Trades.RecurringTradeRequestList rtrl;

      if (Portfolio != null)
      {
        PortfolioID = Portfolio.PortfolioID;
        rtrl = ET.Lib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(PortfolioID);
        if (Singular.Misc.IsNullNothingOrEmpty(rtrl) || rtrl.Count == 0)
        {
          rtrl = ET.Lib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(PortfolioID, true);
        }
      }
      else
      {
        PortfolioID = (int?)Singular.Misc.ZeroNothing(PortfolioID);
        rtrl = ET.Lib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(null, Investor.InvestorID);
        if (Singular.Misc.IsNullNothingOrEmpty(rtrl) || rtrl.Count == 0)
        {
          rtrl = ET.Lib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(null, true, Investor.InvestorID);
        }
      }

      var RecurringTradeRequestList = new List<Models.RecurringTradeRequest>();
      
      if (!Singular.Misc.IsNullNothingOrEmpty(rtrl) && rtrl.Count >= 1)
      {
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
    [HttpPost]
    public APIResponse PostRecurringTradeRequest([System.Web.Http.FromBody] Models.RecurringTradeRequestPost Model)
    {
      // First Check OTP
      var OTPCheck = APIHelpers.VerifyOTP(Model.OTP);
      
      if (!OTPCheck.Success)
      { 
        return OTPCheck; 
      }
      
      var rtr = ET.Lib.Integration.InvestorIntegration.CreateRecurringTradeRequest(Model.PortfolioTypeID, Model.DebitOrderDay, Model.InstrumentID, Model.Amount);
      var Response = new APIResponse();
      var save = rtr.TrySave(typeof(ET.Lib.Trades.RecurringTradeRequestList));
      Response.Success = save.Success;
      Response.GUID = rtr.Guid;
        
      if (!save.Success)
      {
        if (save.Error is object)
        {
          throw save.Error;
        }

        var ApiErrorList = new List<APIValidationMessage>();
        APIHelpers.BuildErrorLists(ApiErrorList, rtr);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }

    /// <summary>
    /// This method cancels the recurring Trade requests
    /// </summary>
    [HttpPost]
    public APIResponse CancelRecurringTradeRequest([System.Web.Http.FromBody] Models.RecurringTradeRequestCancel Model)
    {
      var rtr = ET.Lib.Integration.InvestorIntegration.CancelRecurringTradeRequest(Model.PortfolioTypeID, Model.InstrumentID);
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
      
      var save = rtr.TrySave(typeof(ET.Lib.Trades.RecurringTradeRequestList));
      Response.Success = save.Success;
      Response.GUID = rtr.Guid;

      if (!save.Success && save.Error != null)
      {
        throw save.Error;
      }

      return Response;
    }

    /// <summary>
    /// Returns all Debit Order Days
    /// </summary>
    [HttpGet]
    public List<Models.DebitOrderDays> GetDebitOrderDaysList()
    {
      // Return Enum to the API
      var Dod = Enum.GetValues(typeof(ET.Lib.CommonData.Enums.DebitOrderDays));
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