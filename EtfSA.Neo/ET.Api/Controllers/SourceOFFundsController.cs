using ET.Lib.Maintenance;
using System.Collections.Generic;
using System.Web.Http;

namespace ET.Api.Controllers
{
  public class SourceOfFundsController : APIControllerBase<SourceOfFunds, SourceOfFundsList, Models.Catalogue.SourceOfFunds>
  {
    /// <summary>
    /// Returns all Source of funds
    /// </summary>
    [HttpGet]
    public List<Models.Catalogue.SourceOfFunds> GetSourceOfFundsList()
    {
      return GetList(SourceOfFundsList.GetSourceOfFundsList());
    }
  }
}