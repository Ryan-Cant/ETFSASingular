namespace EtfSA.Security.Api.Controllers;

using System.Threading.Tasks;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles user and security group write operations.
/// </summary>
[ApiController]
[Route("api/security")]
[Authorize]
public class UserManagementCommandController(
  IUserManagementCommandService userManagementCommandService) : ControllerBase
{
  private readonly IUserManagementCommandService userManagementCommandService = userManagementCommandService;

  /// <summary>Creates or updates a user.</summary>
  [HttpPost("users")]
  public async Task<ActionResult<UserDto>> SaveUser([FromBody] SaveUserRequest request)
  {
    var user = await this.userManagementCommandService.SaveUserAsync(request);
    return Ok(user);
  }

  /// <summary>Soft-deletes a user.</summary>
  [HttpDelete("users/{userId}")]
  public async Task<IActionResult> DeleteUser(int userId)
  {
    await this.userManagementCommandService.DeleteUserAsync(userId);
    return NoContent();
  }

  /// <summary>Creates or updates a security group.</summary>
  [HttpPost("groups")]
  public async Task<ActionResult<SecurityGroupDto>> SaveGroup([FromBody] SaveSecurityGroupRequest request)
  {
    var group = await this.userManagementCommandService.SaveSecurityGroupAsync(request);
    return Ok(group);
  }

  /// <summary>Deletes a security group.</summary>
  [HttpDelete("groups/{securityGroupId}")]
  public async Task<IActionResult> DeleteGroup(int securityGroupId)
  {
    await this.userManagementCommandService.DeleteSecurityGroupAsync(securityGroupId);
    return NoContent();
  }
}
