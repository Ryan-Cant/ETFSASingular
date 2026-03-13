namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an investor history status.
/// </summary>
[Index(nameof(Description), IsUnique = true)]
public class InvestorHistoryStatus : EtfSAModelBase<InvestorHistoryStatus>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor history status ID.
  /// </summary>
  [Key]
  public int InvestorHistoryStatusId { get; set; }

  /// <summary>
  /// Gets or sets the status description.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Description")]
  public required string Description { get; set; }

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
