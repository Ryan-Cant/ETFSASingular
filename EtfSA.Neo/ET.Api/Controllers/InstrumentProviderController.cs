namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InstrumentProviderController : APIControllerBase<ET.Lib.Maintenance.InstrumentProvider, ET.Lib.Maintenance.InstrumentProviderList, Models.InstrumentProvider>
  {
    /// <summary>
    /// Returns all the Instrument Providers
    /// </summary>
    [HttpGet]
    public List<Models.InstrumentProvider> GetInstrumentProviderList()
    {
      return GetList(ET.Lib.Maintenance.InstrumentProviderList.GetInstrumentProviderList());
    }
  }
}