namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InstrumentProviderController : APIControllerBase<ETLib.Maintenance.InstrumentProvider, ETLib.Maintenance.InstrumentProviderList, Models.InstrumentProvider>
  {
    /// <summary>
    /// Returns all the Instrument Providers
    /// </summary>
    [HttpGet]
    public List<Models.InstrumentProvider> GetInstrumentProviderList()
    {
      return GetList(ETLib.Maintenance.InstrumentProviderList.GetInstrumentProviderList());
    }
  }
}