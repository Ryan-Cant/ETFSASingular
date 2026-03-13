namespace EtfSA.Investors.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Maintenance.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Represents an investor's bank account details.
/// </summary>
[Index(nameof(InvestorId), nameof(AccountNo))]
public class InvestorBankDetail : EtfSAModelBase<InvestorBankDetail>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor bank detail ID.
  /// </summary>
  [Key]
  public int InvestorBankDetailId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [ForeignKey(nameof(InvestorId))]
  [JsonIgnore]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets the bank ID.
  /// </summary>
  [Required]
  [Display(Name = "Bank")]
  public int BankId { get; set; }

  /// <summary>
  /// Gets or sets the bank.
  /// </summary>
  [ForeignKey(nameof(BankId))]
  public Bank? Bank { get; set; }

  /// <summary>
  /// Gets or sets the account number.
  /// </summary>
  [Required]
  [MaxLength(20)]
  [Display(Name = "Account Number")]
  public required string AccountNo { get; set; }

  /// <summary>
  /// Gets or sets the bank account type ID.
  /// </summary>
  [Required]
  [Display(Name = "Account Type")]
  public int BankAccountTypeId { get; set; }

  /// <summary>
  /// Gets or sets the bank account type.
  /// </summary>
  [ForeignKey(nameof(BankAccountTypeId))]
  public BankAccountType? BankAccountType { get; set; }

  /// <summary>
  /// Gets or sets the branch code.
  /// </summary>
  [Required]
  [MaxLength(10)]
  [Display(Name = "Branch Code")]
  public required string BranchCode { get; set; }

  /// <summary>
  /// Gets or sets the account name.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Account Name")]
  public string? AccountName { get; set; }

  /// <summary>
  /// Gets or sets the account holder first name.
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "First Name")]
  public string? FirstName { get; set; }

  /// <summary>
  /// Gets or sets the account holder surname.
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "Surname")]
  public string? Surname { get; set; }

  /// <summary>
  /// Gets or sets when the bank detail was authorised.
  /// </summary>
  [Display(Name = "Bank Detail Authorised Date")]
  [Column(TypeName = "datetime2")]
  public DateTime? BankDetailAuthorisedDate { get; set; }

  /// <summary>
  /// Gets or sets whether this is an old/inactive bank detail.
  /// </summary>
  [Display(Name = "Old")]
  public bool OldInd { get; set; }

  /// <summary>
  /// Gets or sets any failed verification message.
  /// </summary>
  [MaxLength(500)]
  [Display(Name = "Failed Message")]
  public string? FailedMessage { get; set; }

  /// <summary>
  /// Gets or sets the TAU bank account OID — the numeric portion of
  /// <c>urn:tau:persistent:{OID}:0</c>.
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "TAU Bank OID")]
  public string? TauBankOid { get; set; }

  /// <summary>
  /// Gets or sets the third party ID number.
  /// </summary>
  [MaxLength(13)]
  [Display(Name = "Third Party ID Number")]
  public string? ThirdPartyIDNo { get; set; }

  /// <summary>
  /// Gets or sets the documents associated with this bank detail.
  /// </summary>
  public ICollection<InvestorBankDetailDocument> Documents { get; set; } = [];

  /// <summary>
  /// Gets or sets the user who last modified this record.
  /// </summary>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was last modified.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
