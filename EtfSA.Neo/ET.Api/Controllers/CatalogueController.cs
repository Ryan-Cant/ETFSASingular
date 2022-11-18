namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Web;
  using System.Web.Http;
  using ET.Api.Models;
  using ET.Api.Models.Catalogue;
  using ET.Api.Models.Instruments;

  [RoutePrefix("api/catalogue")]
  public class CatalogueController : ApiController
  {
    /// <summary>
    /// Gets data used on the portfolio pages.
    /// </summary>
    [HttpGet()]
    [Route("portfolio-catalogue")]
    public PortfolioCatalogue GetPortfolioCatalogue()
    {
      return new PortfolioCatalogue()
      {
        AssetClasses = APIHelpers.BuildList<AssetClass>(Lib.CommonData.Lists.ROAssetClassList),
        Regions = APIHelpers.BuildList<Region>(Lib.CommonData.Lists.RORegionList),
        InstrumentProviders = APIHelpers.BuildList<InstrumentProvider>(Lib.CommonData.Lists.ROInstrumentProviderList),
        Strategies = APIHelpers.BuildList<Strategy>(Lib.CommonData.Lists.ROStrategyList),
        SourceOfFunds = APIHelpers.BuildList<SourceOfFunds>(Lib.CommonData.Lists.SourceOfFundsList)
      };
    }

    /// <summary>
    /// Returns all Trade Costs and Rates
    /// </summary>
    [HttpGet]
    [Route("trade-costs")]
    public TradeCost GetTradeCosts()
    {
      var Model = new TradeCost();
      var obj = Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.GeneralSettings>();

      Model.StrateCostPercentage = obj.StrateCostPercentage;
      Model.StrateCostMin = obj.StrateCostMin;
      Model.StrateCostMax = obj.StrateCostMax;
      Model.InvestorProtectionLevy = obj.InvestorProtectionLevy;
      Model.Vat = obj.Vat;
      Model.STT = obj.STT;
      Model.CSDPCost = obj.CSDPCost;
      Model.Brokerage = obj.Brokerage;
      Model.MoneyMarkedRate = obj.MoneyMarkedRate;
      Model.MinLumpSumAmount = obj.MinLumpSumAmount;
      Model.AnnualContributionLimit = obj.AnnualContributionLimit;
      Model.ModelPortfolioMinimumTradeValue = obj.ModelPortfolioMinimumTradeValue;
      Model.InstrumentMinimumTradeValue = obj.InstrumentMinimumTradeValue;
      Model.MaximumTradeValue = obj.MaximumTradeValue;

      return Model;
    }
  }
}