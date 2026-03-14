namespace EtfSA.Core.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models;
using EtfSA.Core.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Query service for system settings.
/// </summary>
public class SystemSettingsQueryService(
  CoreDbContext coreDbContext) : ISystemSettingsQueryService
{
  /// <inheritdoc/>
  public Task<List<SystemSetting>> GetAllCategoriesAsync()
  {
    return coreDbContext.SystemSettings
      .Include(setting => setting.SystemSettingValues)
      .OrderBy(setting => setting.SettingKey)
      .ToListAsync();
  }

  /// <inheritdoc/>
  public Task<SystemSetting?> GetCategoryAsync(string settingKey)
  {
    return coreDbContext.SystemSettings
      .Include(setting => setting.SystemSettingValues)
      .FirstOrDefaultAsync(setting => setting.SettingKey == settingKey);
  }

  /// <inheritdoc/>
  public Task<string?> GetSettingValueAsync(string categoryKey, string valueKey)
  {
    return coreDbContext.SystemSettingValues
      .Where(settingValue => settingValue.SystemSetting.SettingKey == categoryKey && settingValue.Key == valueKey)
      .Select(settingValue => settingValue.Value)
      .FirstOrDefaultAsync();
  }
}
