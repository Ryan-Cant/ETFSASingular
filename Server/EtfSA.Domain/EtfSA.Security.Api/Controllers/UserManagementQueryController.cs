namespace EtfSA.Security.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles user and security group read operations.
/// </summary>
[ApiController]
[Route("api/security")]
[Authorize]
public class UserManagementQueryController(IUserManagementQueryService userManagementQueryService) : ControllerBase
{
  private readonly IUserManagementQueryService userManagementQueryService = userManagementQueryService;

  /// <summary>Returns all users ordered by username.</summary>
  [HttpGet("users")]
  public async Task<ActionResult<List<UserDto>>> GetUsers()
  {
    var users = await this.userManagementQueryService.GetUsersAsync();
    return Ok(users);
  }

  /// <summary>Returns a single user by ID.</summary>
  [HttpGet("users/{userId}")]
  public async Task<ActionResult<UserDto>> GetUser(int userId)
  {
    var user = await this.userManagementQueryService.GetUserAsync(userId);
    if (user == null)
    {
      return NotFound();
    }

    return Ok(user);
  }

  /// <summary>Returns all security roles.</summary>
  [HttpGet("roles")]
  public async Task<ActionResult<List<SecurityRoleDto>>> GetRoles()
  {
    var roles = await this.userManagementQueryService.GetSecurityRolesAsync();
    return Ok(roles);
  }

  /// <summary>Returns all security groups including role and user memberships.</summary>
  [HttpGet("groups")]
  public async Task<ActionResult<List<SecurityGroupDto>>> GetGroups()
  {
    var groups = await this.userManagementQueryService.GetSecurityGroupsAsync();
    return Ok(groups);
  }
}
