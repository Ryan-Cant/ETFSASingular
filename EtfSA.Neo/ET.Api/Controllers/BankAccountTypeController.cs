using System.Collections.Generic;
using System.Web.Http;
using ET.Api.Models.Catalogue;

namespace ET.Api
{
    [Route("api/bank-account-type")]
  public class BankAccountTypeController : Api.APIReadOnlyControllerBase<ET.Lib.Maintenance.ROBankAccountType, ET.Lib.Maintenance.ROBankAccountTypeList, BankAccountType>
  {

    /// <summary>
    /// Returns all Bank Account Types
    /// </summary>
    [HttpGet]
    public List<BankAccountType> GetBankAccountTypeList()
    {
      return GetList(ET.Lib.Maintenance.ROBankAccountTypeList.GetROBankAccountTypeList());
    }
  }
}