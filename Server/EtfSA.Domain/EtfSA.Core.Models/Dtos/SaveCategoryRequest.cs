namespace EtfSA.Core.Models.Dtos;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request model for creating or updating a system setting category.
/// </summary>
public class SaveCategoryRequest
{
  /// <summary>Gets or sets the unique setting key.</summary>
  [Required]
  [MaxLength(100)]
  public required string SettingKey { get; set; }

  /// <summary>Gets or sets the category-level setting value.</summary>
  [MaxLength(500)]
  public string? SettingValue { get; set; }

  /// <summary>Gets or sets the description of the setting category.</summary>
  [MaxLength(500)]
  public string? Description { get; set; }

  /// <summary>Gets or sets the child key-value pairs for this category.</summary>
  public List<SaveSettingValueItem> SystemSettingValues { get; set; } = [];
}

/// <summary>
/// A key-value item within a <see cref="SaveCategoryRequest"/>.
/// </summary>
public class SaveSettingValueItem
{
  /// <summary>Gets or sets the key.</summary>
  [Required]
  [MaxLength(100)]
  public required string Key { get; set; }

  /// <summary>Gets or sets the value.</summary>
  [MaxLength(500)]
  public string? Value { get; set; }
}
