using ET.Lib.Maintenance;
using System.Collections.Generic;
using System.Web.Http;

namespace ET.Api.Controllers
{
  public class SourceOFFundController : APIControllerBase<SourceOfFund, SourceOfFundList, Models.Catalogue.SourceOfFunds>
  {
    /// <summary>
    /// Returns all Portfolios for the Logged in Investor.
    /// </summary>
    [HttpGet]
    public List<Models.Catalogue.SourceOfFunds> GetSourceOfFundList()
    {
      return GetList(SourceOfFundList.GetSourceOfFundList(false));
    }
  }
}