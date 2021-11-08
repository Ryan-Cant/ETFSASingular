namespace ET.Api.Controllers
{
  using System.Web.Http;
  using System.Collections.Generic;

  [RoutePrefix("api/political-sensitivity")]
  public class PoliticalSensitivityController : APIControllerBase<ET.Lib.Investors.PoliticalSensitivity, ET.Lib.Investors.PoliticalSensitivityList, Models.PoliticalSensitivity>
  {
    /// <summary>
    /// Returns Investors Political Sensitivity
    /// </summary>
    [HttpGet]
    [Route("get-investor-political-sensitivity")]
    public Models.PoliticalSensitivity GetInvestorPoliticalSensitivity()
    {
      ET.Lib.Investors.PoliticalSensitivity InvestorPoliticalSensitivity = ET.Lib.Investors.PoliticalSensitivity.GetPoliticalSensitivity();

      var PoliticalSensitivity = new Models.PoliticalSensitivity();
      APIHelpers.BuildObjectFromModel(InvestorPoliticalSensitivity, PoliticalSensitivity);

      return PoliticalSensitivity;
    }

    /// <summary>
    /// Save Investors Political Sensitivity
    /// </summary>
    [HttpPost]
    [Route("save-investor-political-sensitivity")]
    public APIResponse SaveInvestorPoliticalSensitivity(Models.PoliticalSensitivity PoliticalSensitivityModel)
    {
        
      var PoliticalSensitivity = new ET.Lib.Investors.PoliticalSensitivity();
      APIHelpers.BuildObjectFromModel(PoliticalSensitivity, PoliticalSensitivityModel);

      APIResponse Response = new APIResponse();

      var Save = PoliticalSensitivity.TrySave(typeof(ET.Lib.Investors.PoliticalSensitivityList));

      Response.GUID = PoliticalSensitivity.Guid;
      Response.ObjectType = PoliticalSensitivity.GetType().Name;
      Response.Success = Save.Success;

      if (!Save.Success)
      {
        var ApiErrorList = new List<APIValidationMessage>();
        APIHelpers.BuildErrorLists(ApiErrorList, PoliticalSensitivity);
        Response.APIValidationMessageList = ApiErrorList;
      }

      return Response;
    }
  }
}