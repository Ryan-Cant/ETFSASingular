namespace EtfSA.Integrations.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a Hyphen bank account verification record.
/// </summary>
[Index(nameof(InvestorBankDetailId))]
public class HyphenVerification : EtfSAModelBase<HyphenVerification>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the Hyphen verification ID.
  /// </summary>
  [Key]
  public int HyphenVerificationId { get; set; }

  /// <summary>
  /// Gets or sets the investor bank detail ID (cross-context FK to Investors).
  /// </summary>
  [Display(Name = "Investor Bank Detail")]
  public int? InvestorBankDetailId { get; set; }

  /// <summary>
  /// Gets or sets the relationship between account holder and investor.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Account Holder Relationship")]
  public string? AccountHolderRelationship { get; set; }

  /// <summary>
  /// Gets or sets the bank name.
  /// </summary>
  [MaxLength(50)]
  public string? Bank { get; set; }

  /// <summary>
  /// Gets or sets the bank branch code.
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "Branch Code")]
  public string? BranchCode { get; set; }

  /// <summary>
  /// Gets or sets the account type.
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "Account Type")]
  public string? AccountType { get; set; }

  /// <summary>
  /// Gets or sets the account number.
  /// </summary>
  [MaxLength(30)]
  [Display(Name = "Account Number")]
  public string? AccountNumber { get; set; }

  /// <summary>
  /// Gets or sets the name on the bank account.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Bank Account Name")]
  public string? BankAccountName { get; set; }

  /// <summary>
  /// Gets or sets the account holder first name.
  /// </summary>
  [MaxLength(15)]
  [Display(Name = "First Name")]
  public string? FirstName { get; set; }

  /// <summary>
  /// Gets or sets the account holder surname.
  /// </summary>
  [MaxLength(30)]
  public string? Surname { get; set; }

  /// <summary>
  /// Gets or sets the account holder maiden surname.
  /// </summary>
  [MaxLength(30)]
  [Display(Name = "Maiden Surname")]
  public string? MaidenSurname { get; set; }

  /// <summary>
  /// Gets or sets the account holder ID number.
  /// </summary>
  [MaxLength(15)]
  [Display(Name = "ID Number")]
  public string? IdNo { get; set; }

  /// <summary>
  /// Gets or sets when the verification request was sent.
  /// </summary>
  [Display(Name = "Request Sent")]
  [Column(TypeName = "datetime2")]
  public DateTime? RequestSentDateTime { get; set; }

  /// <summary>
  /// Gets or sets the Hyphen transaction reference number.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Hyphen Reference")]
  public string? HyphenReference { get; set; }

  /// <summary>
  /// Gets or sets when the verification response was received.
  /// </summary>
  [Display(Name = "Response Date Time")]
  [Column(TypeName = "datetime2")]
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
  [MaxLength(10)]
  [Display(Name = "Result Code")]
  public string? ResultCode { get; set; }

  /// <summary>
  /// Gets or sets the result message from Hyphen.
  /// </summary>
  [MaxLength(200)]
  [Display(Name = "Result Message")]
  public string? ResultMessage { get; set; }

  /// <summary>
  /// Gets or sets the cellphone number verified.
  /// </summary>
  [MaxLength(20)]
  [Display(Name = "Cellphone No")]
  public string? CellphoneNo { get; set; }

  /// <summary>
  /// Gets or sets the email address verified.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Email Address")]
  public string? EmailAddress { get; set; }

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

  /// <inheritdoc/>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
