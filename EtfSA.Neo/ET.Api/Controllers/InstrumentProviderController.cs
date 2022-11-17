namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Instruments;

    public class InstrumentProviderController : APIControllerBase<ET.Lib.Maintenance.InstrumentProvider, ET.Lib.Maintenance.InstrumentProviderList, InstrumentProvider>
  {
    /// <summary>
    /// Returns all the Instrument Providers
    /// </summary>
    [HttpGet]
    public List<InstrumentProvider> GetInstrumentProviderList()
    {
      return GetList(ET.Lib.Maintenance.InstrumentProviderList.GetInstrumentProviderList());
    }
  }
}