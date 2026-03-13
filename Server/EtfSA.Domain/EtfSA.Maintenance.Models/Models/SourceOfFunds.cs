namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a source of funds type.
/// </summary>
[Index(nameof(SourceOfFundsName), IsUnique = true)]
public class SourceOfFunds : EtfSAModelBase<SourceOfFunds>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the source of funds ID.
  /// </summary>
  [Key]
  public int SourceOfFundsId { get; set; }

  /// <summary>
  /// Gets or sets the source of funds name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Source of Funds")]
  public required string SourceOfFundsName { get; set; }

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
