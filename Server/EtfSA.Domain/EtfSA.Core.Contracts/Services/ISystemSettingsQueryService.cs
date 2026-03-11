namespace EtfSA.Core.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Models.Models;

/// <summary>
/// Query service for system settings.
/// </summary>
public interface ISystemSettingsQueryService
{
  /// <summary>
  /// Gets all setting categories with their child values.
  /// </summary>
  Task<List<SystemSetting>> GetAllCategoriesAsync();

  /// <summary>
  /// Gets a single setting category by key with all child values.
  /// </summary>
  Task<SystemSetting?> GetCategoryAsync(string settingKey);

  /// <summary>
  /// Gets a single setting value within a category.
  /// </summary>
  Task<string?> GetSettingValueAsync(string categoryKey, string valueKey);
}
