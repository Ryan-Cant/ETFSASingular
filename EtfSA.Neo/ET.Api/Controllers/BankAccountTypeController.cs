using System.Collections.Generic;
using System.Web.Http;

namespace ET.Api
{
  [RoutePrefix("api/bank-account-type")]
  public class BankAccountTypeController : Api.APIControllerBase<ET.Lib.Maintenance.BankAccountType, ET.Lib.Maintenance.BankAccountTypeList, Models.BankAccountType>
  {

    /// <summary>
    /// Returns all Bank Account Types
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    [HttpGet]
    [Route("get-bank-account-type-list")]
    public List<Models.BankAccountType> GetBankAccountTypeList()
    {
      return GetList(ET.Lib.Maintenance.BankAccountTypeList.GetBankAccountTypeList());
    }
  }
}