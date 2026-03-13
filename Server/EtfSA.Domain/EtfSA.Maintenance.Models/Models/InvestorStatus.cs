namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an investor status (e.g., Active, Pending, Closed).
/// </summary>
[Index(nameof(InvestorStatusName), IsUnique = true)]
public class InvestorStatus : EtfSAModelBase<InvestorStatus>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor status ID.
  /// </summary>
  [Key]
  public int InvestorStatusId { get; set; }

  /// <summary>
  /// Gets or sets the investor status name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Investor Status")]
  public required string InvestorStatusName { get; set; }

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
