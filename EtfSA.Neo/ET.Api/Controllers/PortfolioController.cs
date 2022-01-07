namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Net;
  using System.Web.Http;
  using ET.Api.Models;

  [RoutePrefix("api/portfolio")]
  public class PortfolioController : APIControllerBase<ET.Lib.Investors.Portfolio, ET.Lib.Investors.PortfolioList, Models.Portfolio>
  {
    /// <summary>
    /// Returns a single Portfolio based on the PortfolioTypeID supplied.
    /// </summary>
    /// <param name="PortfolioTypeID"></param>
    [HttpGet]
    public Models.Portfolio GetPortfolio(int PortfolioTypeID)
    {
      return GetItem(ET.Lib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID));
    }

    /// <summary>
    /// Returns all Portfolios for the Logged in Investor.
    /// </summary>
    [HttpGet]
    [Route("portfolio-list")]
    public List<Models.Portfolio> GetPortfolioList()
    {
      return GetList(ET.Lib.Investors.PortfolioList.GetPortfolioList());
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

      var Portfolio = ET.Lib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID);
      if (Portfolio != null)
      {
        Portfolio.TermsAcceptedDate = DateTime.Now;

        var save = Portfolio.TrySave(typeof(ET.Lib.Investors.PortfolioList));
        Response.Success = save.Success;
        Response.GUID = Portfolio.Guid;

        if (!save.Success)
        {
          if (save.Error != null)
          {
            throw save.Error;
          }

          APIHelpers.BuildErrorLists(ApiErrorList, Portfolio);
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
    /// This method will set the Reinvest dividends indicator
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    public APIResponse PutReinvestDividends([System.Web.Http.FromBody()] Models.PortfolioReinvestDividends Model)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();
      var Portfolio = ET.Lib.Integration.InvestorIntegration.GetPortfolioObject(Model.PortfolioTypeID);

      if (Portfolio != null)
      {
        Portfolio.ReinvestDividends = Model.ReinvestDividends;

        var save = Portfolio.TrySave(typeof(ET.Lib.Investors.PortfolioList));
        Response.Success = save.Success;
        Response.GUID = Portfolio.Guid;

        if (!save.Success)
        {
          if (save.Error != null)
          {
            throw save.Error;
          }

          APIHelpers.BuildErrorLists(ApiErrorList, Portfolio);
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

      var Investor = ET.Lib.Investors.Investor.GetInvestor();
      var NewPortfolioGuid = ET.Lib.Integration.InvestorIntegration.CreateAndSignPortfolio(Investor, Model.PortfolioTypeID);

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

    /// <summary>
    /// Creates a new Portfolio of the Portfolio Type specified in the request.
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    [Route("open-portfolio")]
    public Api.APIResponse PortfolioOpen([System.Web.Http.FromBody()] Models.PortfolioSign Model)
    {
      try
      {
        var response = new Api.APIResponse();
        var apiErrorList = new List<APIValidationMessage>();

        var investor = ET.Lib.Investors.Investor.GetInvestor();

        ET.Lib.Investors.Portfolio portfolio = ET.Lib.Investors.Portfolio.NewPortfolio();
        portfolio.PortfolioTypeID = Model.PortfolioTypeID;

        Singular.SaveHelper Save = portfolio.TrySave(typeof(ET.Lib.Investors.PortfolioList));

        response.GUID = investor.Guid;
        response.ObjectType = investor.GetType().Name;
        response.Success = Save.Success;

        if (!Save.Success)
        {
          if (Save.Error is object)
          {
            throw Save.Error;
          }

          APIHelpers.BuildErrorLists(apiErrorList, investor);
          response.APIValidationMessageList = apiErrorList;
        }

        return response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          Singular.Web.WebError.LogError(DataPortalEx);
          throw new System.Web.HttpException(500, $"An error has occurred. Please try again. If the error persists, please contact an administrator.");
        }
        else
        {
          throw;
        }
      }
      catch (Exception)
      {
        throw;
      }
    }

    /// <summary>
    /// Returns the specified Portfolio's balance from Global based on the PortfolioTypeID supplied.
    /// </summary>
    [HttpGet]
    [Route("balance/{portfolioTypeId}")]
    public Models.PortfolioBalance GetPortfolioBalance([FromUri] int portfolioTypeId)
    {
      var investorId = Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID;
      var portfolioLookup = Lib.Investors.InvestorPortfolioLookup.Fetch(investorId.Value, portfolioTypeId);
      var contract = Lib.API.GlobalAPI.Contract.GetContractSummary(portfolioTypeId);

      var InvestorPortfolioBalance = ET.Lib.Integration.InvestorIntegration.GetInvestorPortfolioBalance(portfolioLookup, contract);
      var PortfolioBalance = new Models.PortfolioBalance();
      APIHelpers.BuildModelFromObject(PortfolioBalance, InvestorPortfolioBalance);

      if (PortfolioBalance != null)
      {
        PortfolioBalance.PortfolioID = portfolioLookup.PortfolioID;
        PortfolioBalance.PortfolioTypeID = portfolioLookup.PortfolioTypeID;

        var instrumentIndex = Lib.CommonData.Lists.InstrumentList.IndexByInstrumentCode;

        foreach (var instrumentBalance in InvestorPortfolioBalance.Instruments)
        {
          var balanceModel = new Models.PortfolioBalance.PortfolioInstrumentBalance();
          APIHelpers.BuildModelFromObject(balanceModel, instrumentBalance);
          if (instrumentIndex.TryGetValue(instrumentBalance.InstrumentCode, out var instrument))
          {
            balanceModel.HasTradeCosts = instrument.HasTradeCosts;
            balanceModel.AssetClassId = instrument.AssetClassID;
            balanceModel.RegionId = instrument.RegionID;
            balanceModel.InstrumentProviderId = instrument.InstrumentProviderID;
          }

          PortfolioBalance.Instruments.Add(balanceModel);
        }
      }

      return PortfolioBalance;
    }

    [HttpGet]
    [Route("graph-data/{portfolioTypeId}")]
    public GraphData GetGraphData([FromUri] GraphDataCriteria criteria, [FromUri] int portfolioTypeId)
    {
      var contract = Lib.API.GlobalAPI.Contract.GetContractSummary(portfolioTypeId);

      return Lib.Integration.InvestorIntegration.GetGraphData(criteria, contract.id);
    }

    /// <summary>
    /// Creates a new Portfolio of the Portfolio Type specified in the request.
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    [Route("sign-portfolio")]
    public Api.APIResponse SignPortfolio([FromUri] bool RequiresInvestmentAdvice)
    {
      try
      {
        var response = new Api.APIResponse();
        var apiErrorList = new List<APIValidationMessage>();

        var portfolioList = ET.Lib.Investors.PortfolioList.GetPortfolioList();

        foreach (ET.Lib.Investors.Portfolio portfolio in portfolioList)
        {
          portfolio.TermsAcceptedDate = DateTime.Now;
        }
        if (RequiresInvestmentAdvice)
        {
          var investor = ET.Lib.Investors.Investor.GetInvestor();
          investor.RequiresInvestmentAdvice = RequiresInvestmentAdvice;
          investor.TrySave(typeof(ET.Lib.Investors.InvestorList));
        }

        portfolioList.Save();

        response.GUID = portfolioList[0].Guid;
        response.ObjectType = portfolioList[0].GetType().Name;
        response.Success = true;

        return response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          Singular.Web.WebError.LogError(DataPortalEx);
          throw new System.Web.HttpException(500, $"An error has occurred. Please try again. If the error persists, please contact an administrator.");
        }
        else
        {
          throw;
        }
      }
      catch (Exception)
      {
        throw;
      }
    }
  }
}