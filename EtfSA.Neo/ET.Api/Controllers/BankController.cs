namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Catalogue;

    [Route("api/bank")]
  public class BankController : APIReadOnlyControllerBase<ET.Lib.Maintenance.ROBank, ET.Lib.Maintenance.ROBankList, Bank>
  {
    /// <summary>
    /// Returns all the Banks
    /// </summary>
    [HttpGet]
    public List<Bank> GetBankList()
    {
      return GetList(ET.Lib.Maintenance.ROBankList.GetROBankList());
    }
  }
}