namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Mvc;

  public class InstrumentController : APIControllerBase<ETLib.Maintenance.Instrument, ETLib.Maintenance.InstrumentList, Models.Instrument>
  {
    /// <summary>
    /// Returns all Instruments Including Instrument information from Global.
    /// </summary>
    [HttpGet]
    public List<Models.Instrument> GetInstrumentList()
    {
      return GetList(ETLib.Maintenance.InstrumentList.GetInstrumentList());
    }

    /// <summary>
    /// Returns all Tradeable Instruments for a particular portfolio type.
    /// </summary>
    [HttpGet]
    public List<Models.Instrument> GetTradeableInstrumentList(int PortfolioTypeID)
    {
      return GetList(ETLib.Maintenance.InstrumentList.GetInstrumentList(default, default, false, false, PortfolioTypeID));
    }
  }
}