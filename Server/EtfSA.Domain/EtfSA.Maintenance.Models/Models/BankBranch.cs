namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a bank branch.
/// </summary>
[Index(nameof(BranchCode), IsUnique = true)]
public class BankBranch : EtfSAModelBase<BankBranch>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the bank branch ID.
  /// </summary>
  [Key]
  public int BankBranchId { get; set; }

  /// <summary>
  /// Gets or sets the bank ID.
  /// </summary>
  [Required]
  public int BankId { get; set; }

  /// <summary>
  /// Gets or sets the branch code.
  /// </summary>
  [Required]
  [MaxLength(30)]
  [Display(Name = "Branch Code")]
  public required string BranchCode { get; set; }

  /// <summary>
  /// Gets or sets the branch name.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Branch Name")]
  public string? BranchName { get; set; }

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

  /// <summary>
  /// Navigation property to bank.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(BankId))]
  public Bank? Bank { get; set; }
}
