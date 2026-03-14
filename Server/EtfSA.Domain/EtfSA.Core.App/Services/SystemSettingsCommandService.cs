namespace EtfSA.Core.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Neo.Model.Exceptions;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Command service for system settings.
/// </summary>
public class SystemSettingsCommandService(
  CoreDbContext coreDbContext) : ISystemSettingsCommandService
{
  /// <inheritdoc/>
  public async Task<SystemSetting> SaveCategoryAsync(SaveCategoryRequest request)
  {
    var existing = await coreDbContext.SystemSettings
      .Include(setting => setting.SystemSettingValues)
      .FirstOrDefaultAsync(setting => setting.SettingKey == request.SettingKey)
      .ConfigureAwait(false);

    if (existing != null)
    {
      existing.SettingValue = request.SettingValue;
      existing.Description = request.Description;

      // Merge child values: update existing, add new, remove deleted.
      var incomingKeys = new HashSet<string>(
        request.SystemSettingValues.Select(settingValue => settingValue.Key));

      var toRemove = existing.SystemSettingValues
        .Where(settingValue => !incomingKeys.Contains(settingValue.Key))
        .ToList();

      foreach (var removed in toRemove)
        coreDbContext.SystemSettingValues.Remove(removed);

      foreach (var incoming in request.SystemSettingValues)
      {
        var existingValue = existing.SystemSettingValues
          .FirstOrDefault(settingValue => settingValue.Key == incoming.Key);

        if (existingValue != null)
        {
          existingValue.Value = incoming.Value;
        }
        else
        {
          existing.SystemSettingValues.Add(new SystemSettingValue
          {
            Key = incoming.Key,
            Value = incoming.Value,
          });
        }
      }
    }
    else
    {
      existing = new SystemSetting
      {
        SettingKey = request.SettingKey,
        SettingValue = request.SettingValue,
        Description = request.Description,
      };

      foreach (var incoming in request.SystemSettingValues)
      {
        existing.SystemSettingValues.Add(new SystemSettingValue
        {
          Key = incoming.Key,
          Value = incoming.Value,
        });
      }

      coreDbContext.SystemSettings.Add(existing);
    }

    await coreDbContext.SaveChangesAsync().ConfigureAwait(false);
    return existing;
  }

  /// <inheritdoc/>
  public async Task<SystemSettingValue> SaveSettingValueAsync(string categoryKey, string key, string? value)
  {
    var category = await coreDbContext.SystemSettings
      .Include(setting => setting.SystemSettingValues)
      .FirstOrDefaultAsync(setting => setting.SettingKey == categoryKey)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException($"Setting category '{categoryKey}' not found.");

    var existing = category.SystemSettingValues.FirstOrDefault(settingValue => settingValue.Key == key);

    if (existing != null)
    {
      existing.Value = value;
    }
    else
    {
      existing = new SystemSettingValue
      {
        SystemSettingId = category.SystemSettingId,
        Key = key,
        Value = value,
      };
      coreDbContext.SystemSettingValues.Add(existing);
    }

    await coreDbContext.SaveChangesAsync().ConfigureAwait(false);
    return existing;
  }

  /// <inheritdoc/>
  public async Task DeleteCategoryAsync(string settingKey)
  {
    var category = await coreDbContext.SystemSettings
      .FirstOrDefaultAsync(setting => setting.SettingKey == settingKey)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException($"Setting category '{settingKey}' not found.");

    coreDbContext.SystemSettings.Remove(category);
    await coreDbContext.SaveChangesAsync().ConfigureAwait(false);
  }
}
