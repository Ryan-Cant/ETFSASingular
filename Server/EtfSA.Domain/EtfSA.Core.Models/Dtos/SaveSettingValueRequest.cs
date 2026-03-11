namespace EtfSA.Core.Models.Dtos;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request model for upserting a single child setting value within a category.
/// </summary>
public class SaveSettingValueRequest
{
  /// <summary>Gets or sets the key of the setting value.</summary>
  [Required]
  [MaxLength(100)]
  public required string Key { get; set; }

  /// <summary>Gets or sets the value of the setting.</summary>
  [MaxLength(500)]
  public string? Value { get; set; }
}
