namespace EtfSA.Core.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Models;

/// <summary>
/// Command service for system settings.
/// </summary>
public interface ISystemSettingsCommandService
{
  /// <summary>
  /// Creates or updates a setting category (parent row) including its child values.
  /// </summary>
  Task<SystemSetting> SaveCategoryAsync(SaveCategoryRequest request);

  /// <summary>
  /// Upserts a single setting value within a category.
  /// </summary>
  Task<SystemSettingValue> SaveSettingValueAsync(string categoryKey, string key, string? value);

  /// <summary>
  /// Deletes a category and all its child values.
  /// </summary>
  Task DeleteCategoryAsync(string settingKey);
}
