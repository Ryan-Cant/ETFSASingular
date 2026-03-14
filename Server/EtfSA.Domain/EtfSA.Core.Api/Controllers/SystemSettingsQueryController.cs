namespace EtfSA.Core.Api.Controllers;

using System.Threading.Tasks;
using EtfSA.Core.App;
using EtfSA.Core.Contracts.Services;
using Neo.Model.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles system settings read operations.
/// </summary>
[Route("api/system-settings")]
[ApiController]
public class SystemSettingsQueryController(
  ISystemSettingsQueryService queryService) : ControllerBase
{
  /// <summary>Returns all setting categories with their child values.</summary>
  [HttpGet]
  [RequireRole(CoreRoles.SystemSettings.View)]
  public async Task<IActionResult> GetAll()
  {
    var categories = await queryService.GetAllCategoriesAsync().ConfigureAwait(false);
    return Ok(categories);
  }

  /// <summary>Returns a single setting category with all child values.</summary>
  [HttpGet("{settingKey}")]
  [RequireRole(CoreRoles.SystemSettings.View)]
  public async Task<IActionResult> GetCategory([FromRoute] string settingKey)
  {
    var category = await queryService.GetCategoryAsync(settingKey).ConfigureAwait(false);
    if (category == null)
      return NotFound();

    return Ok(category);
  }

  /// <summary>Returns a single setting value within a category.</summary>
  [HttpGet("{settingKey}/{valueKey}")]
  [RequireRole(CoreRoles.SystemSettings.View)]
  public async Task<IActionResult> GetValue([FromRoute] string settingKey, [FromRoute] string valueKey)
  {
    var value = await queryService.GetSettingValueAsync(settingKey, valueKey).ConfigureAwait(false);
    if (value == null)
      return NotFound();

    return Ok(new { Value = value });
  }
}
