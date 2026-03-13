namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a bank entity.
/// </summary>
[Index(nameof(BankName), IsUnique = true)]
[Index(nameof(DefaultBranchCode), IsUnique = true)]
public class Bank : EtfSAModelBase<Bank>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the bank ID.
  /// </summary>
  [Key]
  public int BankId { get; set; }

  /// <summary>
  /// Gets or sets the bank name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Bank Name")]
  public required string BankName { get; set; }

  /// <summary>
  /// Gets or sets the default branch code.
  /// </summary>
  [Required]
  [MaxLength(30)]
  [Display(Name = "Default Branch Code")]
  public required string DefaultBranchCode { get; set; }

  /// <summary>
  /// Gets or sets the import date.
  /// </summary>
  [Display(Name = "Import Date")]
  [Column(TypeName = "datetime2")]
  public DateTime? ImportDate { get; set; }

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
