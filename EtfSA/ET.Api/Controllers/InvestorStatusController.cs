namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using Microsoft.AspNetCore.Mvc;

  public class InvestorStatusController : APIReadOnlyControllerBase<ETLib.Investors.ROInvestorStatus, ETLib.Investors.ROInvestorStatusList, Models.InvestorStatus>
  {
    /// <summary>
    /// Returns all Investor Statuses
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.InvestorStatus> GetInvestorStatusList()
    {
      return this.GetList(ETLib.Investors.ROInvestorStatusList.GetROInvestorStatusList());
    }
  }
}