namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.ComponentModel.DataAnnotations;
  using System.Linq;
  using System.Net;
  using System.Web;
  using System.Web.Http;
  using ET.Lib.Security;
  using iText.Layout.Borders;
  using iText.Layout.Element;
  using Microsoft.VisualBasic;
  using static ET.Lib.API.GlobalAPI.Contract;

  [RoutePrefix("api/debit-orders")]
  public class RecurringTradeRequestController : APIControllerBase<ET.Lib.Trades.RecurringTradeRequest, ET.Lib.Trades.RecurringTradeRequestList, Models.RecurringTradeRequest>
  {
    /// <summary>
    /// Returns a list of all recurring trade requests for the specified PortfolioTypeID.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [HttpGet]
    [Route("")]
    public Models.RecurringTradeRequest GetRecurringTradeRequestDetails(int portfolioTypeID)
    {
      var investorId = Lib.Security.ETWebSecurity.CurrentIdentity().AssertInvestorID();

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
        rtrl = ET.Lib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(null, investorId);
        if (Singular.Misc.IsNullNothingOrEmpty(rtrl) || rtrl.Count == 0)
        {
          rtrl = ET.Lib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(null, true, investorId);
        }
      }

      var tradeRequest = rtrl.Select(c => new Models.RecurringTradeRequest()
      {
        PortfolioTypeID = portfolioTypeID,
        DebitOrderDay = c.DebitOrderDay,
        SourceOfFundsID = c.SourceOfFundsID,
        SourceOfFundsAdditionalInfo = c.SourceOfFundsAdditionalInfo
      }).FirstOrDefault();

      if (tradeRequest != null)
      {
        tradeRequest.Instruments = rtrl.SelectMany(c => c.RecurringTradeRequestDetailList).Select(c => new Models.RecurringTradeRequestDetail()
        {
          InstrumentID = c.InstrumentID.Value,
          InstrumentName = c.InstrumentName,
          Amount = c.Amount
        });
      }

      return tradeRequest;
    }

    /// <summary>
    /// Inserts or Updates the recurring trade request.
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    [Route("create")]
    public void PostRecurringTradeRequest([FromBody] Models.RecurringTradeRequestPost model)
    {
      if (model.SelectedInstruments.Any())
      {
        // OTP is only required when changing the amount on an instrument.
        var OTPCheck = APIHelpers.VerifyOTP(model.OTP);
        OTPCheck.Assert();
      }

      var rtr = ET.Lib.Integration.InvestorIntegration.CreateRecurringTradeRequest(model.PortfolioTypeID, model.DebitOrderDay, model.SelectedInstruments, model.SourceOfFundsID, model.SourceOfFundsAdditionalInfo);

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
        DebitOrderDay.DayOfMonth = (int)Detail;
        DebitOrderDay.Description = Singular.Reflection.GetEnumDisplayName(Detail) ?? Detail.ToString();
        DebitOrderDaysList.Add(DebitOrderDay);
      }

      return DebitOrderDaysList;
    }

    /// <summary>
    /// Returns historical recurring debit orders
    /// </summary>
    [HttpGet]
    [Route("recurring-debit-orders")]
    public List<Models.TAURecurringTradeRequest> GetRecurringDebitOrderList(int PortfolioTypeID)
    {
      var Identity = ETWebSecurity.CurrentIdentity();
      var DebitOrderList = new List<Models.TAURecurringTradeRequest>();
      _ = Identity.ContractIdMapping.TryGetValue(PortfolioTypeID, out ContractSummary Contract);

      if (Contract != null)
      {
        var TAURecurringTradeRequestList = Lib.Integration.InvestorIntegration.GetTAURecurringTradeRequestList(Contract.number);

        foreach ( var TAURecurringTradeRequest in TAURecurringTradeRequestList)
        {
          var type = TAURecurringTradeRequest.GetType();
          var InstructionNumber = type.GetProperty("id");
          var Portfolio = type.GetProperty("PortfolioTypeID");
          var Amount = type.GetProperty("amount");
          var StartDate = type.GetProperty("start_date");

          DebitOrderList.Add(new Models.TAURecurringTradeRequest()
          {
            InstructionNumber = (string)InstructionNumber.GetValue(TAURecurringTradeRequest),
            PortfolioTypeID = 1, //int.Parse((string)Portfolio.GetValue(TAURecurringTradeRequest)),
            StartDate = DateTime.Parse((string) StartDate.GetValue(TAURecurringTradeRequest)),
            Amount = decimal.Parse((string) Amount.GetValue(TAURecurringTradeRequest))

          });
        }
      }
      
      return DebitOrderList;
    }
  }
}