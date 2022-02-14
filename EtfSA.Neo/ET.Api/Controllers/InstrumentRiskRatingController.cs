namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InstrumentRiskRatingController : APIControllerBase<ET.Lib.Maintenance.InstrumentRiskRating, ET.Lib.Maintenance.InstrumentRiskRatingList, Models.InstrumentRiskRating>
  {
    /// <summary>
    /// Returns all Instrument Risk Ratings
    /// </summary>
    [HttpGet]
    public List<Models.InstrumentRiskRating> GetInstrumentRiskRatingList()
    {
      return GetList(ET.Lib.Maintenance.InstrumentRiskRatingList.GetInstrumentRiskRatingList());
    }
  }
}