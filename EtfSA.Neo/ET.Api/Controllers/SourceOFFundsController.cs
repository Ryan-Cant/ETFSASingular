namespace ET.Api.Controllers
{
  using ET.Lib.Maintenance;
  using System.Collections.Generic;
  using System.Web.Http;

  public class SourceOfFundsController : APIControllerBase<SourceOfFunds, SourceOfFundsList, Models.Catalogue.SourceOfFunds>
  {
    /// <summary>
    /// Returns all Source of funds
    /// </summary>
    [HttpGet]
    public List<Models.Catalogue.SourceOfFunds> GetSourceOfFundsList()
    {
      return this.GetList(SourceOfFundsList.GetSourceOfFundsList());
    }
  }
}