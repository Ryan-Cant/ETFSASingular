namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a bank account type (e.g., Savings, Cheque).
/// </summary>
[Index(nameof(BankAccountTypeName), IsUnique = true)]
public class BankAccountType : EtfSAModelBase<BankAccountType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the bank account type ID.
  /// </summary>
  [Key]
  public int BankAccountTypeId { get; set; }

  /// <summary>
  /// Gets or sets the bank account type name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Account Type")]
  public required string BankAccountTypeName { get; set; }

  /// <summary>
  /// Gets or sets the TAU-specific bank account type identifier (lowercase, e.g. "savings", "cheque").
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "Global Account Type")]
  public string? GlobalBankAccountType { get; set; }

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
