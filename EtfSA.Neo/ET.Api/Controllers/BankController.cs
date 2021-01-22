namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class BankController : APIControllerBase<ETLib.Maintenance.Bank, ETLib.Maintenance.BankList, Models.Bank>
  {
    /// <summary>
    /// Returns all the Banks
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public List<Models.Bank> GetBankList()
    {
      return GetList(ETLib.Maintenance.BankList.GetBankList());
    }
  }
}