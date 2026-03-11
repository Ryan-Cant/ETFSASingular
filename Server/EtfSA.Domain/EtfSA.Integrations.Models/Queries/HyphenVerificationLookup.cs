namespace EtfSA.Integrations.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Lookup DTO for HyphenVerification entity.
/// </summary>
public class HyphenVerificationLookup
{
  /// <summary>
  /// Gets or sets the Hyphen verification ID.
  /// </summary>
  public int HyphenVerificationId { get; set; }

  /// <summary>
  /// Gets or sets the investor bank detail ID.
  /// </summary>
  public int? InvestorBankDetailId { get; set; }

  /// <summary>
  /// Gets or sets the bank name.
  /// </summary>
  public string? Bank { get; set; }

  /// <summary>
  /// Gets or sets the bank branch code.
  /// </summary>
  [Display(Name = "Branch Code")]
  public string? BranchCode { get; set; }

  /// <summary>
  /// Gets or sets the account type.
  /// </summary>
  [Display(Name = "Account Type")]
  public string? AccountType { get; set; }

  /// <summary>
  /// Gets or sets the account number.
  /// </summary>
  [Display(Name = "Account Number")]
  public string? AccountNumber { get; set; }

  /// <summary>
  /// Gets or sets the name on the bank account.
  /// </summary>
  [Display(Name = "Bank Account Name")]
  public string? BankAccountName { get; set; }

  /// <summary>
  /// Gets or sets the account holder first name.
  /// </summary>
  [Display(Name = "First Name")]
  public string? FirstName { get; set; }

  /// <summary>
  /// Gets or sets the account holder surname.
  /// </summary>
  public string? Surname { get; set; }

  /// <summary>
  /// Gets or sets the account holder ID number.
  /// </summary>
  [Display(Name = "ID Number")]
  public string? IdNo { get; set; }

  /// <summary>
  /// Gets or sets when the verification request was sent.
  /// </summary>
  [Display(Name = "Request Sent")]
  public DateTime? RequestSentDateTime { get; set; }

  /// <summary>
  /// Gets or sets the Hyphen transaction reference number.
  /// </summary>
  [Display(Name = "Hyphen Reference")]
  public string? HyphenReference { get; set; }

  /// <summary>
  /// Gets or sets when the verification response was received.
  /// </summary>
  [Display(Name = "Response Date Time")]
  public DateTime? ResponseDateTime { get; set; }

  /// <summary>
  /// Gets or sets whether the account exists.
  /// </summary>
  [Display(Name = "Account Exists")]
  public bool? AccountExists { get; set; }

  /// <summary>
  /// Gets or sets whether the account holder ID matches.
  /// </summary>
  [Display(Name = "Account ID Match")]
  public bool? AccountIdMatch { get; set; }

  /// <summary>
  /// Gets or sets whether the initials match.
  /// </summary>
  [Display(Name = "Initials Match")]
  public bool? InitialsMatch { get; set; }

  /// <summary>
  /// Gets or sets whether the surname matches.
  /// </summary>
  [Display(Name = "Surname / Name Match")]
  public bool? SurnameNameMatch { get; set; }

  /// <summary>
  /// Gets or sets whether the account is open.
  /// </summary>
  [Display(Name = "Account Open")]
  public bool? AccountOpen { get; set; }

  /// <summary>
  /// Gets or sets whether the account accepts credits.
  /// </summary>
  [Display(Name = "Account Accepts Credits")]
  public bool? AccountAcceptsCredits { get; set; }

  /// <summary>
  /// Gets or sets whether the account accepts debits.
  /// </summary>
  [Display(Name = "Account Accepts Debits")]
  public bool? AccountAcceptsDebits { get; set; }

  /// <summary>
  /// Gets or sets whether the account has been open for more than three months.
  /// </summary>
  [Display(Name = "Account Open > 3 Months")]
  public bool? AccountOpenGreaterThreeMonths { get; set; }

  /// <summary>
  /// Gets or sets the result code from Hyphen.
  /// </summary>
  [Display(Name = "Result Code")]
  public string? ResultCode { get; set; }

  /// <summary>
  /// Gets or sets the result message from Hyphen.
  /// </summary>
  [Display(Name = "Result Message")]
  public string? ResultMessage { get; set; }

  /// <summary>
  /// Gets or sets whether the cellphone number is valid.
  /// </summary>
  [Display(Name = "Cellphone No Valid")]
  public bool? IsCellphoneNoValid { get; set; }

  /// <summary>
  /// Gets or sets whether the email address is valid.
  /// </summary>
  [Display(Name = "Email Address Valid")]
  public bool? IsEmailAddressValid { get; set; }
}
