namespace EtfSA.Core.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a system-level configuration setting.
/// </summary>
[Index(nameof(SettingKey), IsUnique = true)]
public class SystemSetting : EtfSAModelBase<SystemSetting>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the system setting ID.
  /// </summary>
  [Key]
  public int SystemSettingId { get; set; }

  /// <summary>
  /// Gets or sets the unique setting key.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Setting Key")]
  public required string SettingKey { get; set; }

  /// <summary>
  /// Gets or sets the setting value.
  /// </summary>
  [MaxLength(500)]
  [Display(Name = "Setting Value")]
  public string? SettingValue { get; set; }

  /// <summary>
  /// Gets or sets the description of the setting.
  /// </summary>
  [MaxLength(500)]
  public string? Description { get; set; }

  /// <summary>
  /// Gets or sets the child values for this setting.
  /// </summary>
  [JsonIgnore]
  public ICollection<SystemSettingValue> SystemSettingValues { get; set; } = [];

  /// <inheritdoc/>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
