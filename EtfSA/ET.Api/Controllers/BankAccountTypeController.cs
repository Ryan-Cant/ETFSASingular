using System.Collections.Generic;
using System.Web.Http;

namespace ET.Api
{
  public class BankAccountTypeController : Api.APIControllerBase<ETLib.Maintenance.BankAccountType, ETLib.Maintenance.BankAccountTypeList, Models.BankAccountType>
  {

    /// <summary>
    /// Returns all Bank Account Types
    /// </summary>
    /// <returns></returns>
    /// <remarks></remarks>
    [HttpGet]
    public List<Models.BankAccountType> GetBankAccountTypeList()
    {
      return GetList(ETLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList());
    }
  }
}