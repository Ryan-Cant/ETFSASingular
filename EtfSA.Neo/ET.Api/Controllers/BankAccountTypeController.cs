using System.Collections.Generic;
using System.Web.Http;

namespace ET.Api
{
  [Route("api/bank-account-type")]
  public class BankAccountTypeController : Api.APIControllerBase<ET.Lib.Maintenance.BankAccountType, ET.Lib.Maintenance.BankAccountTypeList, Models.BankAccountType>
  {

    /// <summary>
    /// Returns all Bank Account Types
    /// </summary>
    [HttpGet]
    public List<Models.BankAccountType> GetBankAccountTypeList()
    {
      return GetList(ET.Lib.Maintenance.BankAccountTypeList.GetBankAccountTypeList());
    }
  }
}