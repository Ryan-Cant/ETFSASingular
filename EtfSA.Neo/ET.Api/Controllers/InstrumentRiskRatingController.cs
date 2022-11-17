namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Instruments;

    public class InstrumentRiskRatingController : APIControllerBase<ET.Lib.Maintenance.InstrumentRiskRating, ET.Lib.Maintenance.InstrumentRiskRatingList, InstrumentRiskRating>
  {
    /// <summary>
    /// Returns all Instrument Risk Ratings
    /// </summary>
    [HttpGet]
    public List<InstrumentRiskRating> GetInstrumentRiskRatingList()
    {
      return GetList(ET.Lib.Maintenance.InstrumentRiskRatingList.GetInstrumentRiskRatingList());
    }
  }
}