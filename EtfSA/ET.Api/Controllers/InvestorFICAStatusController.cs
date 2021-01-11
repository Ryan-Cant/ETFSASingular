namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using Microsoft.AspNetCore.Mvc;

  public class InvestorFICAStatusController : APIReadOnlyControllerBase<ETLib.Maintenance.ROInvestorFICAStatus, ETLib.Maintenance.ROInvestorFICAStatusList, Models.InvestorFicaStatus>
  {
    /// <summary>
    /// Returns all Investor FICA Statuses
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.InvestorFicaStatus> GetInvestorFICAStatusList()
    {
      return this.GetList(ETLib.Maintenance.ROInvestorFICAStatusList.GetROInvestorFICAStatusList());
    }
  }
}