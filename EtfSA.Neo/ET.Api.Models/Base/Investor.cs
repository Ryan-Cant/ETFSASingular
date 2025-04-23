using System;
using System.Collections.Generic;
using ET.Api.Models.Investors;

namespace ET.Api.Models
{
  public class Investor : APIModelBase
  {
    /// <summary>
    /// Investor ID.
    /// </summary>
    public int InvestorID { get; set; }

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
    /// Gets or sets the passport country of issue ID.
    /// </summary>
    public int? PassportCountryOfIssueID { get; set; }

    /// <summary>
    /// Date of Birth of the investor.
    /// </summary>
    public DateTime? BirthDate { get; set; }

    /// <summary>
    /// Investor Type. (Currently we only cater for Individuals.)
    /// </summary>
    public int InvestorTypeID { get; set; }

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

    /// <summary>
    /// Indicates whether the investor requires investment advice
    /// </summary>
    public bool RequiresInvestmentAdvice { get; set; }

    // Comment: AccountName not required in the front end API, only needed by Global so will just use the Investor's name
    // public string AccountName { get; set; }

    /// <summary>
    /// Gets or sets the investor address details.
    /// </summary>
    public InvestorAddressDetail AddressDetails { get; } = new InvestorAddressDetail();

    /// <summary>
    /// The first active non third party bank detail linked to the investor.
    /// </summary>
    public InvestorBankDetail PrimaryBankDetails { get; set; }

    /// <summary>
    /// First active third party bank detail linked to the investor.
    /// </summary>
    public InvestorBankDetail ThirdPartyBankDetails { get; set; }

    /// <summary>
    /// Investors tax details
    /// </summary>
    public InvestorTaxDetail InvestorTaxDetail { get; } = new InvestorTaxDetail();

    /// <summary>
    /// Investor's linked investors
    /// </summary>
    public List<Investor> LinkedInvestorList { get; set; } = new List<Investor>();

    /// <summary>
    /// Investor's External Registration ID
    /// </summary>
    public Guid ExternalRegistrationID { get; set; }

    /// <summary>
    /// Investor's External Registration Step ID
    /// </summary>
    public int? ExternalRegistrationStepID { get; set; }

    /// <summary>
    /// Investor's Workflow ID
    /// </summary>
    public Guid WorkflowID { get; set; }

    /// <summary>
    /// Indicates whether investor is an authorised person
    /// </summary>
    public bool IsAuthorisedPerson { get; set; }
  }
}