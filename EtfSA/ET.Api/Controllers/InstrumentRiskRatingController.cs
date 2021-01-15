namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InstrumentRiskRatingController : APIControllerBase<ETLib.Maintenance.InstrumentRiskRating, ETLib.Maintenance.InstrumentRiskRatingList, Models.InstrumentRiskRating>
  {
    /// <summary>
    /// Returns all Instrument Risk Ratings
    /// </summary>
    [HttpGet]
    public List<Models.InstrumentRiskRating> GetInstrumentRiskRatingList()
    {
      return GetList(ETLib.Maintenance.InstrumentRiskRatingList.GetInstrumentRiskRatingList());
    }
  }
}