namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  [Route("api/bank")]
  public class BankController : APIControllerBase<ET.Lib.Maintenance.Bank, ET.Lib.Maintenance.BankList, Models.Bank>
  {
    /// <summary>
    /// Returns all the Banks
    /// </summary>
    [HttpGet]
    public List<Models.Bank> GetBankList()
    {
      return GetList(ET.Lib.Maintenance.BankList.GetBankList());
    }
  }
}