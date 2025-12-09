namespace ET.Api
{
  using System.Collections.Generic;
  using System.Web.Http;
  using ET.Api.Models.Catalogue;

  [Route("api/bank-account-type")]
  public class BankAccountTypeController : Api.APIReadOnlyControllerBase<ET.Lib.Maintenance.ROBankAccountType, ET.Lib.Maintenance.ROBankAccountTypeList, BankAccountType>
  {

    /// <summary>
    /// Returns all Bank Account Types
    /// </summary>
    [HttpGet]
    public List<BankAccountType> GetBankAccountTypeList()
    {
      return this.GetList(ET.Lib.Maintenance.ROBankAccountTypeList.GetROBankAccountTypeList());
    }
  }
}