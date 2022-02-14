namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Mvc;

  public class InstrumentController : APIControllerBase<ET.Lib.Maintenance.Instrument, ET.Lib.Maintenance.InstrumentList, Models.Instrument>
  {
    /// <summary>
    /// Returns all Instruments Including Instrument information from Global.
    /// </summary>
    [HttpGet]
    public List<Models.Instrument> GetInstrumentList()
    {
      return GetList(ET.Lib.Maintenance.InstrumentList.GetInstrumentList());
    }

    /// <summary>
    /// Returns all Tradeable Instruments for a particular portfolio type.
    /// </summary>
    [HttpGet]
    public List<Models.Instrument> GetTradeableInstrumentList(int PortfolioTypeID)
    {
      return GetList(ET.Lib.Maintenance.InstrumentList.GetInstrumentList(default, default, false, false, PortfolioTypeID));
    }
  }
}