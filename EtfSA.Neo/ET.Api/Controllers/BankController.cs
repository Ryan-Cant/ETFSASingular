namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  [Route("api/bank")]
  public class BankController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROBank, ET.Lib.Maintenance.ROBankList, Models.Bank>
  {
    /// <summary>
    /// Returns all the Banks
    /// </summary>
    [HttpGet]
    public List<Models.Bank> GetBankList()
    {
      return GetList(ET.Lib.Maintenance.ROBankList.GetROBankList());
    }
  }
}