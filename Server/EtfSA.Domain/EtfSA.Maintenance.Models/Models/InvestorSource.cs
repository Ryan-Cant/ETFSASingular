namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents the source of an investor (e.g., Web, Call Centre, Referral).
/// </summary>
[Index(nameof(InvestorSourceName), IsUnique = true)]
public class InvestorSource : EtfSAModelBase<InvestorSource>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor source ID.
  /// </summary>
  [Key]
  public int InvestorSourceId { get; set; }

  /// <summary>
  /// Gets or sets the investor source name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Investor Source")]
  public required string InvestorSourceName { get; set; }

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
