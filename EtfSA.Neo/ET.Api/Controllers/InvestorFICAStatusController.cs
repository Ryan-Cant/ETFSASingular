namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InvestorFICAStatusController : APIReadOnlyControllerBase<ETLib.Maintenance.ROInvestorFICAStatus, ETLib.Maintenance.ROInvestorFICAStatusList, Models.InvestorFicaStatus>
  {
    /// <summary>
    /// Returns all Investor FICA Statuses
    /// </summary>
    [HttpGet]
    public List<Models.InvestorFicaStatus> GetInvestorFICAStatusList()
    {
      return GetList(ETLib.Maintenance.ROInvestorFICAStatusList.GetROInvestorFICAStatusList());
    }
  }
}