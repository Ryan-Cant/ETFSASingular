namespace EtfSA.Core.Api.Controllers;

using System.Threading.Tasks;
using EtfSA.Core.App;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Infrastructure;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles system settings write operations.
/// </summary>
[Route("api/system-settings")]
[ApiController]
public class SystemSettingsCommandController(
  ISystemSettingsCommandService commandService) : ControllerBase
{
  /// <summary>Creates or updates a setting category including its child values.</summary>
  [HttpPost]
  [RequireRole(CoreRoles.SystemSettings.Edit)]
  public async Task<IActionResult> SaveCategory([FromBody] SaveCategoryRequest request)
  {
    var saved = await commandService.SaveCategoryAsync(request).ConfigureAwait(false);
    return Ok(saved);
  }

  /// <summary>Upserts a child setting value within a category.</summary>
  [HttpPost("{settingKey}/value")]
  [RequireRole(CoreRoles.SystemSettings.Edit)]
  public async Task<IActionResult> SaveValue(string settingKey, [FromBody] SaveSettingValueRequest request)
  {
    var saved = await commandService.SaveSettingValueAsync(settingKey, request.Key, request.Value)
      .ConfigureAwait(false);
    return Ok(saved);
  }

  /// <summary>Deletes a setting category and all its child values.</summary>
  [HttpDelete("{settingKey}")]
  [RequireRole(CoreRoles.SystemSettings.Delete)]
  public async Task<IActionResult> DeleteCategory(string settingKey)
  {
    await commandService.DeleteCategoryAsync(settingKey).ConfigureAwait(false);
    return NoContent();
  }
}
