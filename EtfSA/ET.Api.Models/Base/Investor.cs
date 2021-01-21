namespace ET.Api.Models
{
  using System;

  public class Investor : APIModelBase
  {
    /// <summary>
    /// Investor GUID returned from the DB.
    /// </summary>
    public Guid Guid { get; set; }

    /// <summary>
    /// First Name of the Investor
    /// </summary>
    public string FirstName { get; set; }

    /// <summary>
    /// Surname of the Investor.
    /// </summary>
    public string Surname { get; set; }

    /// <summary>
    /// "The email address for this particular user"
    /// </summary>
    public string EmailAddress { get; set; }

    /// <summary>
    /// One Time Pin Method (1 - Email ; 2 - SMS)
    /// (Updated Via ChangeCommunicationPreference Method.)
    /// </summary>
    public int OTPMethod { get; set; }

    /// <summary>
    /// Read only Investor Cell Phone number. (Updated Via ChangeCommunicationPreference Method.)
    /// </summary>
    public string CellNo { get; set; }

    /// <summary>
    /// Investor's Identity Number.
    /// </summary>
    public string IDNo { get; set; }

    /// <summary>
    /// Date of Birth of the investor.
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// Investor Type. (Currently we only cater for Individuals.)
    /// </summary>
    public int InvestorTypeID { get; set; }

    /// <summary>
    /// SARS Tax Number
    /// </summary>
    public string TaxNumber { get; set; }

    /// <summary>
    /// Unique identifier defining the Country of Residence of the investor.
    /// Currently only allowing South African investors. (CountryID = 1)
    /// </summary>
    public int CountryID { get; set; }

    /// <summary>
    /// Unique identifier that identify a Province from the province table
    /// </summary>
    public int ProvinceID { get; set; }

    /// <summary>
    /// First Address line.
    /// </summary>
    public string AddressLine1 { get; set; }

    /// <summary>
    /// Second Address Line.
    /// </summary>
    public string AddressLine2 { get; set; }

    /// <summary>
    /// City of Residence.
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// Suburb of Residence.
    /// </summary>
    public string Suburb { get; set; }

    /// <summary>
    /// Postal Code
    /// </summary>
    public string PostalCode { get; set; }

    /// <summary>
    /// Current Sign on Status of the investor.
    /// Used to identify what steps the Investor still needs to complete before they are ready to invest.
    /// </summary>
    public int InvestorStatusID { get; set; }

    /// <summary>
    /// Current Status of Identity Document FICA approval.
    /// </summary>
    public int InvestorFICAStatusIdentity { get; set; }

    /// <summary>
    /// Reason document was rejected if applicable.
    /// </summary>
    public string IdentityStatusReason { get; set; }

    /// <summary>
    /// Current Status of Proof or Residence Document FICA approval.
    /// </summary>
    public int InvestorFICAStatusAddress { get; set; }

    /// <summary>
    /// Reason document was rejected if applicable.
    /// </summary>
    public string AddressStatusReason { get; set; }

    /// <summary>
    /// Current Status of Bank Detail approval.
    /// </summary>
    public int InvestorBankDetailStatus { get; set; }

    /// <summary>
    /// Reason bank details were rejected if applicable.
    /// </summary>
    public string BankDetailStatusReason { get; set; }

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
    /// Date and Time the Bank details were authorised by Hyphen. (If this is populated the bank details are valid.)
    /// </summary>
    public DateTime? BankDetailAuthorisedDate { get; set; }

    /// <summary>
    /// Hides the "Take a Tour" info if this is selected.
    /// </summary>
    public bool HideTour { get; set; }

    /// <summary>
    /// Investor Tax Number Verification stage
    /// </summary>
    public int InvestorFICAStatusTaxNumber { get; set; }

    /// <summary>
    /// Reason document was rejected if applicable.
    /// </summary>
    public string TaxStatusReason { get; set; }

    // Comment: AccountName not required in the front end API, only needed by Global so will just use the Investor's name
    // public string AccountName { get; set; }
  }

  public class InvestorSign : Investor
  {
    /// <summary>
    /// Password required when the investor makes an update to his profile after the status has reached FICA Approved.
    /// The status will go back to FICA pending and the Proof Of Address will need to be resubmitted if the user changes their details at this stage.
    /// </summary>
    public string Password { get; set; }
  }
}