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
    /// First name of the third party account holder
    /// </summary>
    public string ThirdPartyFirstName { get; set; }

    /// <summary>
    /// Surname of the third party account holder
    /// </summary>
    public string ThirdPartySurname { get; set; }

    /// <summary>
    /// Third parties ID No
    /// </summary>
    public string ThirdPartyIDNo { get; set; }

    /// <summary>
    /// Third parties debit authority document ID
    /// </summary>
    public int DocumentID { get; set; }

    public int FicaStatus { get; set; }

    public string RejectedReason { get; set; }
  }
}