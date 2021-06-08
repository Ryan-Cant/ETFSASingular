using System.Collections.Generic;
using System.Web.Http;

namespace ET.Api
{
  public class BankAccountTypeController : Api.APIControllerBase<ET.Lib.Maintenance.BankAccountType, ET.Lib.Maintenance.BankAccountTypeList, Models.BankAccountType>
  {

    /// <summary>
    /// Returns all Bank Account Types
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    [HttpGet]
    public List<Models.BankAccountType> GetBankAccountTypeList()
    {
      return GetList(ET.Lib.Maintenance.BankAccountTypeList.GetBankAccountTypeList());
    }
  }
}