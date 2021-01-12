namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Net;
  using System.Web.Mvc;

  public class PortfolioController : APIControllerBase<ETLib.Investors.Portfolio, ETLib.Investors.PortfolioList, Models.Portfolio>
  {
    /// <summary>
    /// Returns a single Portfolio based on the PortfolioTypeID supplied.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [HttpGet]
    public Models.Portfolio GetPortfolio(int PortfolioTypeID)
    {
      return GetItem(ETLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID));
    }

    /// <summary>
    /// Returns all Portfolios for the Logged in Investor.
    /// </summary>
    [HttpGet]
    public List<Models.Portfolio> GetPortfolioList()
    {
      return GetList(ETLib.Investors.PortfolioList.GetPortfolioList());
    }

    /// <summary>
    /// Creates a new Portfolio of the Portfolio Type specified in the request.
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    public APIResponse PostPortfolio([System.Web.Http.FromBody()] Models.PostPortfolio Model)
    {
      var PortfolioModel = new Models.Portfolio();
      PortfolioModel.PortfolioTypeID = Model.PortfolioTypeID;
      return Post(PortfolioModel);
    }

    /// <summary>
    /// This method will populate the specified portfolio's Terms Accepted Date,
    /// provided a valid user password is supplied.
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    public APIResponse PutPortfolioSign([System.Web.Http.FromBody()] Models.PortfolioSign Model)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      // Verify Password
      bool Validated = ETLib.Integration.InvestorIntegration.ValidateUserPassword(Model.Password);

      if (Validated)
      {
        var Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID);
        if (Portfolio != null)
        {
          Portfolio.TermsAcceptedDate = DateTime.Now;

          var save = Portfolio.TrySave(typeof(ETLib.Investors.PortfolioList));
          Response.Success = save.Success;
          Response.GUID = Portfolio.Guid;

          if (!save.Success)
          {
            if (save.Error != null)
            {
              throw save.Error;
            }

            APIHelpers.BuildErrorLists(ref ApiErrorList, Portfolio);
            Response.APIValidationMessageList = ApiErrorList;
          }
        }
        else
        {
          throw new System.Web.HttpException((int)HttpStatusCode.NotFound, "Not Found");
        }

        return Response;
      }
      else
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Forbidden, "Invalid Password");
      }
    }

    /// <summary>
    /// This method will set the Reinvest dividends indicator
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    public APIResponse PutReinvestDividends([System.Web.Http.FromBody()] Models.PortfolioReinvestDividends Model)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();
      var Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID);

      if (Portfolio != null)
      {
        Portfolio.ReinvestDividends = Model.ReinvestDividends;

        var save = Portfolio.TrySave(typeof(ETLib.Investors.PortfolioList));
        Response.Success = save.Success;
        Response.GUID = Portfolio.Guid;

        if (!save.Success)
        {
          if (save.Error != null)
          {
            throw save.Error;
          }

          APIHelpers.BuildErrorLists(ref ApiErrorList, Portfolio);
          Response.APIValidationMessageList = ApiErrorList;
        }
      }
      else
      {
        throw new System.Web.HttpException((int)HttpStatusCode.NotFound, "Not Found");
      }

      return Response;
    }

    /// <summary>
    /// Creates a new Portfolio of the Portfolio Type specified in the request.
    /// And then populates the portfolio's Terms Accepted Date,
    /// provided a valid user password is supplied.
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    public Api.APIResponse PortfolioOpenAndSign([System.Web.Http.FromBody()] Models.PortfolioSign Model)
    {
      var Response = new Api.APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      // Verify Password
      bool Validated = ETLib.Integration.InvestorIntegration.ValidateUserPassword(Model.Password);

      if (Validated)
      {
        var Investor = ETLib.Investors.Investor.GetInvestor();
        var NewPortfolioGuid = ETLib.Integration.InvestorIntegration.CreateAndSignPortfolio(Investor, Model.PortfolioTypeID);

        if (NewPortfolioGuid != Guid.Empty)
        {
          Response.Success = true;
          Response.GUID = NewPortfolioGuid;
        }
        else
        {
          throw new System.Web.HttpException((int)HttpStatusCode.Conflict, "Portfolio already exists");
        }

        return Response;
      }
      else
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Forbidden, "Invalid Password");
      }
    }

    /// <summary>
    /// Returns the specified Portfolio's balance from Global based on the PortfolioTypeID supplied.
    /// </summary>
    [HttpGet]
    public Models.PortfolioBalance GetPortfolioBalance(int PortfolioTypeID)
    {
      var Investor = ETLib.Investors.Investor.GetInvestor();
      var Portfolio = ETLib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID);
      var InvestorPortfolioBalance = ETLib.Integration.InvestorIntegration.GetInvestorPortfolioBalance(Investor, Portfolio.PortfolioID);
      var PortfolioBalance = new Models.PortfolioBalance();

      Models.APIModelBase argModel = PortfolioBalance;
      APIHelpers.BuildModelFromObject(argModel, InvestorPortfolioBalance);

      if (PortfolioBalance != null)
      {
        PortfolioBalance.PortfolioID = Portfolio.PortfolioID;
        PortfolioBalance.PortfolioTypeID = (int)Portfolio.PortfolioTypeID;

        foreach (var Instrument in InvestorPortfolioBalance.Instruments)
        {
          var InstrumentBalance = new Models.PortfolioBalance.PortfolioInstrumentBalance();
          APIHelpers.BuildModelFromObject(InstrumentBalance, Instrument);
          var currInstrument = ETLib.CommonData.Lists.InstrumentList.GetItemByInstrumentCode(Instrument.InstrumentCode);

          if (currInstrument != null)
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