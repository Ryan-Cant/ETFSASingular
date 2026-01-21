namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Linq;
  using System.Web.Mvc;
  using ET.Api.Models.Instruments;

  public class InstrumentController : APIControllerBase<ET.Lib.Maintenance.Instrument, ET.Lib.Maintenance.InstrumentList, Instrument>
  {
    /// <summary>
    /// Returns all Instruments Including Instrument information from Global.
    /// </summary>
    [HttpGet]
    public List<Instrument> GetInstrumentList()
    {
      return this.GetList(ET.Lib.Maintenance.InstrumentList.GetInstrumentList());
    }

    /// <summary>
    /// Returns all Tradeable Instruments for a particular portfolio type.
    /// </summary>
    [HttpGet]
    public List<Instrument> GetTradeableInstrumentList(int PortfolioTypeID)
    {
      return this.GetList(ET.Lib.Maintenance.InstrumentList.GetInstrumentList(InstrumentID: default, MoneyMarketInd: default, CashInd: false, OldInd: false, PortfolioTypeID, IsTradeable: true));
    }
  }
}