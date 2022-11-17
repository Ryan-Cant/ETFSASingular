namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Investors;

    public class InvestorFICAStatusController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROInvestorFICAStatus, ET.Lib.Maintenance.ROInvestorFICAStatusList, InvestorFicaStatus>
  {
    /// <summary>
    /// Returns all Investor FICA Statuses
    /// </summary>
    [HttpGet]
    public List<InvestorFicaStatus> GetInvestorFICAStatusList()
    {
      return GetList(ET.Lib.Maintenance.ROInvestorFICAStatusList.GetROInvestorFICAStatusList());
    }
  }
}