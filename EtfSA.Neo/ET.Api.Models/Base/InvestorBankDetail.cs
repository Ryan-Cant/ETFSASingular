namespace ET.Api.Models
{
  using System;

  public class InvestorBankDetail : APIModelBase
  {
    /// <summary>
    /// Related Bank ID from the Banks Object.
    /// </summary>
    public int BankID { get; set; }

    /// <summary>
    /// Investors Bank Account NUmber.
    /// </summary>
    public string AccountNo { get; set; }

    /// <summary>
    /// Bank Account Type from the BankAccountTypes object.
    /// </summary>
    public int BankAccountTypeID { get; set; }

    /// <summary>
    /// Bank Branch Code.
    /// </summary>
    public string BranchCode { get; set; }

    /// <summary>
    /// Account name of bank account
    /// </summary>
    public string AccountName { get; set; }

    /// <summary>
    /// Third parties ID No
    /// </summary>
    public string ThirdPartyIDNo { get; set; }
  }
}