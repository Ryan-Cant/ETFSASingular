namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class InvestorFICAStatusController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROInvestorFICAStatus, ET.Lib.Maintenance.ROInvestorFICAStatusList, Models.InvestorFicaStatus>
  {
    /// <summary>
    /// Returns all Investor FICA Statuses
    /// </summary>
    [HttpGet]
    public List<Models.InvestorFicaStatus> GetInvestorFICAStatusList()
    {
      return GetList(ET.Lib.Maintenance.ROInvestorFICAStatusList.GetROInvestorFICAStatusList());
    }
  }
}