namespace EtfSA.Core.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a key-value pair belonging to a system setting.
/// </summary>
public class SystemSettingValue : EtfSAModelBase<SystemSettingValue>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the system setting value ID.
  /// </summary>
  [Key]
  public int SystemSettingValueId { get; set; }

  /// <summary>
  /// Gets or sets the parent system setting ID.
  /// </summary>
  [Required]
  [Display(Name = "System Setting")]
  public int SystemSettingId { get; set; }

  /// <summary>
  /// Gets or sets the parent system setting.
  /// </summary>
  [ForeignKey(nameof(SystemSettingId))]
  [JsonIgnore]
  public SystemSetting? SystemSetting { get; set; }

  /// <summary>
  /// Gets or sets the key.
  /// </summary>
  [Required]
  [MaxLength(100)]
  public required string Key { get; set; }

  /// <summary>
  /// Gets or sets the value.
  /// </summary>
  [MaxLength(500)]
  public string? Value { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
