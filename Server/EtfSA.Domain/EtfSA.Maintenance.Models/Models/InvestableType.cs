namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an investable type.
/// </summary>
[Index(nameof(InvestableTypeName), IsUnique = true)]
public class InvestableType : EtfSAModelBase<InvestableType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investable type ID.
  /// </summary>
  [Key]
  public int InvestableTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investable type name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Investable Type")]
  public required string InvestableTypeName { get; set; }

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
