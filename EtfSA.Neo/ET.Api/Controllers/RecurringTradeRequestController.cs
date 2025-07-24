using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
using ET.Api.Models;
using ET.Lib.API.GlobalAPI.Models;
using ET.Lib.Security;

namespace ET.Api.Controllers
{
  [RoutePrefix("api/debit-orders")]
  public class RecurringTradeRequestController : APIControllerBase<ET.Lib.Trades.RecurringTradeRequest, ET.Lib.Trades.RecurringTradeRequestList, Models.RecurringTradeRequest>
  {
    /// <summary>
    /// Returns a list of all recurring trade requests for the specified PortfolioTypeID.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [HttpGet]
    [Route("")]
    public Models.RecurringTradeRequest GetRecurringTradeRequestDetails(int portfolioTypeID, int investorID)
    {
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorID);

      var Portfolio = Lib.Integration.InvestorIntegration.GetPortfolioObject(portfolioTypeID, investorID);
      Lib.Trades.RecurringTradeRequestList rtrl = ET.Lib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(Portfolio.PortfolioID);

      var tradeRequest = rtrl?.Select(c => new Models.RecurringTradeRequest()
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
      else
      {
        var Contract = ET.Lib.API.GlobalAPI.Contract.GetInvestorContractSummary(investorID, portfolioTypeID);

        if (Contract != null)
        {
          var TAUActiveRecurringTradeRequest = Contribution.GetActiveContribution(Contract.number);

          if (TAUActiveRecurringTradeRequest != null)
          {
            tradeRequest = new RecurringTradeRequest
            {
              DebitOrderDay = int.Parse(TAUActiveRecurringTradeRequest.contribution_day),
              PortfolioTypeID = portfolioTypeID,
              SourceOfFundsAdditionalInfo = string.Empty
            };

            var recurringTradeRequestDetailList = new List<RecurringTradeRequestDetail>();

            foreach (var element in TAUActiveRecurringTradeRequest.investable_choice.investable_selections.elements)
            {
              var Instrument = Contribution.GetInstrument(element.investable.text);

              if (Instrument != null)
              {
                var Amount = decimal.Parse(TAUActiveRecurringTradeRequest.next_collection_amount.number) * (element.percentage_allocation.number / 100);
                recurringTradeRequestDetailList.Add(new RecurringTradeRequestDetail()
                {
                  InstrumentID = Instrument.InstrumentID,
                  InstrumentName = Instrument.InstrumentName,
                  Amount = Math.Round(Amount)
                });
              }
            }

            tradeRequest.Instruments = recurringTradeRequestDetailList;
          }
        }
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
      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(model.InvestorID);

      if (model.SelectedInstruments.Any())
      {
        // OTP is only required when changing the amount on an instrument.
        var OTPCheck = APIHelpers.VerifyOTP(model.OTP, (int)ETWebSecurity.CurrentIdentity().PrincipalInvestorID);
        OTPCheck.Assert();
      }

      var rtr = ET.Lib.Integration.InvestorIntegration.CreateRecurringTradeRequest(model.PortfolioTypeID, model.DebitOrderDay, model.SelectedInstruments, model.SourceOfFundsID, model.SourceOfFundsAdditionalInfo, model.InvestorID);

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
      var rtr = ET.Lib.Integration.InvestorIntegration.CancelRecurringTradeRequest(model.PortfolioTypeID, model.InstrumentID, model.InvestorID);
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
    /// Returns historical debit orders
    /// </summary>
    [HttpGet]
    [Route("historical-debit-orders")]
    public List<TAUDebitOrder> GetHistoricalDebitOrderList(int PortfolioTypeID, int InvestorID)
    {
      var DebitOrderList = new List<TAUDebitOrder>();

      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(InvestorID);

      var Contract = ET.Lib.API.GlobalAPI.Contract.GetInvestorContractSummary(InvestorID, PortfolioTypeID);

      if (Contract != null)
      {
        foreach (var DebitOrder in Lib.Integration.InvestorIntegration.GetDebitOrdertList(Contract.number))
        {
          var Type = DebitOrder.GetType();
          var SelfLink = (string)Type.GetProperty("SelfLink").GetValue(DebitOrder);
          decimal Amount = (decimal)Type.GetProperty("Amount").GetValue(DebitOrder);
          DateTime StartDate = DateTime.Parse((string)Type.GetProperty("StartDate").GetValue(DebitOrder));

          DebitOrderList.Add(new Models.TAUDebitOrder()
          {
            SelfLink = SelfLink,
            StartDate = StartDate,
            Amount = Amount,
            ContractNumber = Contract.number
          });
        }
      }

      return DebitOrderList;
    }
  }
}