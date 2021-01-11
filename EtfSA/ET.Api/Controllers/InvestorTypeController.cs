namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using Microsoft.AspNetCore.Mvc;

  public class InvestorTypeController : APIControllerBase<ETLib.Maintenance.InvestorType, ETLib.Maintenance.InvestorTypeList, Models.InvestorType>
  {
    /// <summary>
    /// Returns all Investor Types
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.InvestorType> GetInvestorTypeList()
    {
      return this.GetList(ETLib.Maintenance.InvestorTypeList.GetInvestorTypeList());
    }
  }
}