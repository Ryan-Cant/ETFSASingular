namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Net;
  using System.Web.Http;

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
      public Api.APIResponse PortfolioOpen([System.Web.Http.FromBody()] Models.PortfolioSign Model)
      {
      try
      { 
        var Response = new Api.APIResponse();
        var ApiErrorList = new List<APIValidationMessage>();

        var Investor = ET.Lib.Investors.Investor.GetInvestor();

        ET.Lib.Investors.Portfolio Portfolio = ET.Lib.Investors.Portfolio.NewPortfolio();
        Portfolio.PortfolioTypeID = Model.PortfolioTypeID;

        Singular.SaveHelper Save = Portfolio.TrySave(typeof(ET.Lib.Investors.PortfolioList));

        Response.GUID = Investor.Guid;
        Response.ObjectType = Investor.GetType().Name;
        Response.Success = Save.Success;

        if (!Save.Success)
        {
          if (Save.Error is object)
          {
            throw Save.Error;
          }

          APIHelpers.BuildErrorLists(ApiErrorList, Investor);
          Response.APIValidationMessageList = ApiErrorList;
        }

        return Response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, $"A database error occurred: ({Singular.Debug.RecurseExceptionMessage(InnerEx)}");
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
      public Models.PortfolioBalance GetPortfolioBalance(int PortfolioTypeID)
      {
        var Investor = ET.Lib.Investors.Investor.GetInvestor();
        var Portfolio = ET.Lib.Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID);
        var InvestorPortfolioBalance = ET.Lib.Integration.InvestorIntegration.GetInvestorPortfolioBalance(Investor, Portfolio.PortfolioID);
        var PortfolioBalance = new Models.PortfolioBalance();
        APIHelpers.BuildModelFromObject(PortfolioBalance, InvestorPortfolioBalance);

        if (PortfolioBalance != null)
        {
          PortfolioBalance.PortfolioID = Portfolio.PortfolioID;
          PortfolioBalance.PortfolioTypeID = (int)Portfolio.PortfolioTypeID;

          foreach (var Instrument in InvestorPortfolioBalance.Instruments)
          {
            var InstrumentBalance = new Models.PortfolioBalance.PortfolioInstrumentBalance();
            APIHelpers.BuildModelFromObject(InstrumentBalance, Instrument);
            var currInstrument = ET.Lib.CommonData.Lists.InstrumentList.GetItemByInstrumentCode(Instrument.InstrumentCode);

            if (currInstrument != null)
            {
              InstrumentBalance.HasTradeCosts = currInstrument.HasTradeCosts;
            }

            PortfolioBalance.Instruments.Add(InstrumentBalance);
          }
        }

        return PortfolioBalance;
      }

    /// <summary>
    /// Creates a new Portfolio of the Portfolio Type specified in the request.
    /// </summary>
    /// <param name="Model"></param>
    [HttpPost]
    public Api.APIResponse PortfolioSign()
    {
      try
      {
        var Response = new Api.APIResponse();
        var ApiErrorList = new List<APIValidationMessage>();

        var Investor = ET.Lib.Investors.Investor.GetInvestor();

        var PortfolioList = ET.Lib.Investors.PortfolioList.GetPortfolioList();

        foreach (ET.Lib.Investors.Portfolio Portfolio in PortfolioList)
        {
          Portfolio.TermsAcceptedDate = DateTime.Now;
        }

        PortfolioList.Save();

        Response.GUID = Investor.Guid;
        Response.ObjectType = Investor.GetType().Name;
        Response.Success = true;

        return Response;
      }
      catch (Csla.DataPortalException DataPortalEx)
      {
        var InnerEx = DataPortalEx.InnerException;
        if (InnerEx.InnerException != null && InnerEx.InnerException.GetType() == typeof(System.Data.SqlClient.SqlException))
        {
          throw new System.Web.HttpException(500, $"A database error occurred: ({Singular.Debug.RecurseExceptionMessage(InnerEx)}");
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