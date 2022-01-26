namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Net;
  using System.Web;
  using System.Web.Http;
  using Microsoft.VisualBasic;

  [RoutePrefix("api/debit-orders")]
  public class RecurringTradeRequestController : APIControllerBase<ET.Lib.Trades.RecurringTradeRequest, ET.Lib.Trades.RecurringTradeRequestList, Models.RecurringTradeRequest>
  {
    /// <summary>
    /// Returns a list of all recurring trade requests for the specified PortfolioTypeID.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [HttpGet]
    [Route("")]
    public List<Models.RecurringTradeRequest> GetRecurringTradeRequestList(int portfolioTypeID)
    {
      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      var Portfolio = ET.Lib.Integration.InvestorIntegration.GetPortfolioObject(portfolioTypeID);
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
            RecurringTradeRequest.InstrumentName = Detail.InstrumentName;
            RecurringTradeRequest.Amount = Detail.Amount;
            RecurringTradeRequest.PortfolioTypeID = portfolioTypeID;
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
    [Route("create")]
    public void PostRecurringTradeRequest([FromBody] Models.RecurringTradeRequestPost model)
    {
      if (model.InstrumentID != null)
      {
        // OTP is only required when changing the amount on an instrument.
        var OTPCheck = APIHelpers.VerifyOTP(model.OTP);
        OTPCheck.Assert();
      }

      var rtr = ET.Lib.Integration.InvestorIntegration.CreateRecurringTradeRequest(model.PortfolioTypeID, model.DebitOrderDay, model.InstrumentID, model.Amount);

      var save = rtr.TrySave(typeof(ET.Lib.Trades.RecurringTradeRequestList));

      APIHelpers.AssertSaveResult(save);
    }

    /// <summary>
    /// This method cancels the recurring Trade requests
    /// </summary>
    [HttpPost]
    [Route("cancel")]
    public void CancelRecurringTradeRequest([FromBody] Models.RecurringTradeRequestCancel model)
    {
      var rtr = ET.Lib.Integration.InvestorIntegration.CancelRecurringTradeRequest(model.PortfolioTypeID, model.InstrumentID);
      if (rtr is null)
      {
        throw new HttpException((int)HttpStatusCode.Gone, "Recurring Trade Request not found");
      }
      
      var save = rtr.TrySave(typeof(ET.Lib.Trades.RecurringTradeRequestList));

      APIHelpers.AssertSaveResult(save);
    }

    /// <summary>
    /// Returns all Debit Order Days
    /// </summary>
    [HttpGet]
    [Route("allowed-days")]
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