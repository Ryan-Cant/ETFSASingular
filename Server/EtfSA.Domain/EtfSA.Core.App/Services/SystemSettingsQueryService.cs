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
  public async Task<List<SystemSetting>> GetAllCategoriesAsync()
  {
    return await coreDbContext.SystemSettings
      .Include(s => s.SystemSettingValues)
      .OrderBy(s => s.SettingKey)
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<SystemSetting?> GetCategoryAsync(string settingKey)
  {
    return await coreDbContext.SystemSettings
      .Include(s => s.SystemSettingValues)
      .FirstOrDefaultAsync(s => s.SettingKey == settingKey)
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<string?> GetSettingValueAsync(string categoryKey, string valueKey)
  {
    return await coreDbContext.SystemSettingValues
      .Where(v => v.SystemSetting.SettingKey == categoryKey && v.Key == valueKey)
      .Select(v => v.Value)
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);
  }
}
