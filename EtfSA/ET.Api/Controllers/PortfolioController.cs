namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Net;
  using Microsoft.AspNetCore.Http;
  using Microsoft.AspNetCore.Mvc;
  using Microsoft.VisualBasic;

  public class PortfolioController : APIControllerBase<ETLib.Investors.Portfolio, ETLib.Investors.PortfolioList, Models.Portfolio>
  {
    /// <summary>
    /// Returns a single Portfolio based on the PortfolioTypeID supplied.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [Route("api/[controller]/GetPortfolio")]
    [HttpGet]
    public Models.Portfolio GetPortfolio(int PortfolioTypeID)
    {
      return this.GetItem(ETLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID));
    }

    /// <summary>
    /// Returns all Portfolios for the Logged in Investor.
    /// </summary>
    [Route("api/[controller]/GetPortfolioList")]
    [HttpGet]
    public List<Models.Portfolio> GetPortfolioList()
    {
      return this.GetList(ETLib.Investors.PortfolioList.GetPortfolioList());
    }

    /// <summary>
    /// Creates a new Portfolio of the Portfolio Type specified in the request.
    /// </summary>
    /// <param name="Model"></param>
    [Route("api/[controller]/PostPortfolio")]
    [HttpPost]
    public APIResponse PostPortfolio([FromBody()] Models.PostPortfolio Model)
    {
      var PortfolioModel = new Models.Portfolio();
      PortfolioModel.PortfolioTypeID = Model.PortfolioTypeID;
      return this.Post(PortfolioModel);
    }

    /// <summary>
    /// This method will populate the specified portfolio's Terms Accepted Date,
    /// provided a valid user password is supplied.
    /// </summary>
    /// <param name="Model"></param>
    [Route("api/[controller]/PutPortfolioSign")]
    [HttpPost]
    public APIResponse PutPortfolioSign([FromBody()] Models.PortfolioSign Model)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      // Verify Password
      bool Validated = ETLib.Integration.InvestorIntegration.ValidateUserPassword(Model.Password);
      if (Validated)
      {
        var Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID);
        if (Portfolio is object)
        {
          Portfolio.TermsAcceptedDate = DateAndTime.Now;
          {
            var withBlock = Portfolio.TrySave(typeof(ETLib.Investors.PortfolioList));
            Response.Success = withBlock.Success;
            Response.GUID = Portfolio.Guid;
            if (!withBlock.Success)
            {
              if (withBlock.Error is object)
              {
                throw withBlock.Error;
              }

              APIHelpers.BuildErrorLists(ref ApiErrorList, Portfolio);
              Response.APIValidationMessageList = ApiErrorList;
            }
          }
        }
        else
        {
          throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.NotFound}. Not Found");
        }

        return Response;
      }
      else
      {
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.Forbidden}. Invalid Password");
      }
    }

    /// <summary>
    /// This method will set the Reinvest dividends indicator
    /// </summary>
    /// <param name="Model"></param>
    [Route("api/[controller]/PutReinvestDividends")]
    [HttpPost]
    public APIResponse PutReinvestDividends([FromBody()] Models.PortfolioReinvestDividends Model)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();
      var Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID);
      if (Portfolio is object)
      {
        Portfolio.ReinvestDividends = Model.ReinvestDividends;
        {
          var withBlock = Portfolio.TrySave(typeof(ETLib.Investors.PortfolioList));
          Response.Success = withBlock.Success;
          Response.GUID = Portfolio.Guid;
          if (!withBlock.Success)
          {
            if (withBlock.Error is object)
            {
              throw withBlock.Error;
            }

            APIHelpers.BuildErrorLists(ref ApiErrorList, Portfolio);
            Response.APIValidationMessageList = ApiErrorList;
          }
        }
      }
      else
      {
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.NotFound}.  Not Found");
      }

      return Response;
    }

    /// <summary>
    /// Creates a new Portfolio of the Portfolio Type specified in the request.
    /// And then populates the portfolio's Terms Accepted Date,
    /// provided a valid user password is supplied.
    /// </summary>
    /// <param name="Model"></param>
    [Route("api/[controller]/PortfolioOpenAndSign")]
    [HttpPost]
    public Api.APIResponse PortfolioOpenAndSign([FromBody()] Models.PortfolioSign Model)
    {
      var Response = new Api.APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      // Verify Password
      bool Validated = ETLib.Integration.InvestorIntegration.ValidateUserPassword(Model.Password);
      if (Validated)
      {
        var Investor = ETLib.Investors.Investor.GetInvestorFromIdentity();
        var NewPortfolioGuid = ETLib.Integration.InvestorIntegration.CreateAndSignPortfolio(Investor, Model.PortfolioTypeID);
        if (NewPortfolioGuid != Guid.Empty)
        {
          Response.Success = true;
          Response.GUID = NewPortfolioGuid;
        }
        // If Not .Success Then
        // If .Error IsNot Nothing Then
        // Throw .Error
        // End If

        // APIHelpers.BuildErrorLists(ApiErrorList, Portfolio)
        // Response.APIValidationMessageList = ApiErrorList

        // End If
        // End With
        else
        {
          throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.Conflict}. Portfolio already exists");
        }

        return Response;
      }
      else
      {
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.Forbidden}. Invalid Password");
      }
    }

    /// <summary>
    /// Returns the specified Portfolio's balance from Global based on the PortfolioTypeID supplied.
    /// </summary>
    [Route("api/[controller]/GetPortfolioBalance")]
    [HttpGet]
    public Models.PortfolioBalance GetPortfolioBalance(int PortfolioTypeID)
    {
      var Investor = ETLib.Investors.Investor.GetInvestorFromIdentity();
      var Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID);
      var InvestorPortfolioBalance = ETLib.Integration.InvestorIntegration.GetInvestorPortfolioBalance(Investor, Portfolio.PortfolioID);

      // ' TODO: Move this to ETLib.Integration.InvestorIntegration.GetInvestorPortfolioBalance
      // Dim TaxFree = ETLib.CommonData.Lists.PortFolioTypeList.GetItem(Portfolio.PortfolioTypeID).TaxFree
      // Dim ROTranSummary = ETLib.Investors.ROTransactionSummaryList.GetROTransactionSummaryList(Investor.IDNo, TaxFree)
      // Dim NetContributions = ROTranSummary.GetNetAmount()

      var PortfolioBalance = new Models.PortfolioBalance();
      Models.APIModelBase argModel = PortfolioBalance;
      APIHelpers.BuildModelFromObject(ref argModel, InvestorPortfolioBalance);
      if (!Information.IsNothing(PortfolioBalance))
      {
        PortfolioBalance.PortfolioID = Portfolio.PortfolioID;
        PortfolioBalance.PortfolioTypeID = (int)Portfolio.PortfolioTypeID;
        // .NetContributions = NetContributions
        foreach (var Instrument in InvestorPortfolioBalance.Instruments)
        {
          var InstrumentBalance = new Models.PortfolioBalance.PortfolioInstrumentBalance();
          Models.APIModelBase argModel1 = InstrumentBalance;
          APIHelpers.BuildModelFromObject( ref argModel1, Instrument);
          var currInstrument = ETLib.CommonData.Lists.InstrumentList.GetItemByInstrumentCode(Instrument.InstrumentCode);
          if (currInstrument is object)
          {
            InstrumentBalance.HasTradeCosts = currInstrument.HasTradeCosts;
          }

          PortfolioBalance.Instruments.Add(InstrumentBalance);
        }
      }

      return PortfolioBalance;
    }
  }
}