namespace ET.Api.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using System;

  public class TradeCostsController : Controller
  {
    /// <summary>
    /// Returns all Trade Costs and Rates
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public Models.TradeCost GetTradeCostsList()
    {
      var Model = new Models.TradeCost();
      var obj = Singular.SystemSettings.General.GetSystemSetting<ETLib.SystemSettings.GeneralSettings>();
      try
      {
        Model.StrateCostPercentage = obj.StrateCostPercentage;
        Model.StrateCostMin = obj.StrateCostMin;
        Model.StrateCostMax = obj.StrateCostMax;
        Model.InvestorProtectionLevy = obj.InvestorProtectionLevy;	// 
        Model.Vat = obj.Vat;
        Model.STT = obj.STT;
        Model.CSDPCost = obj.CSDPCost;
        Model.Brokerage = obj.Brokerage;
        Model.MoneyMarkedRate = obj.MoneyMarkedRate;
        Model.MinLumpSumAmount = obj.MinLumpSumAmount;
        Model.AnnualContributionLimit = obj.AnnualContributionLimit;
        return Model;
      }
      catch (Exception)
      {
        throw;
      }
    }
  }
}