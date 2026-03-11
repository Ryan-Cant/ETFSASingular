namespace EtfSA.Security.App.Services;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Dtos;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Query service for user and security group read operations.
/// </summary>
public class UserManagementQueryService(SecurityDbContext dbContext) : IUserManagementQueryService
{
  private readonly SecurityDbContext dbContext = dbContext;

  /// <inheritdoc/>
  public async Task<List<UserDto>> GetUsersAsync()
  {
    return await this.dbContext.Users
      .OrderBy(u => u.UserName)
      .Select(u => new UserDto
      {
        UserId = u.UserId,
        UserName = u.UserName,
        EmailAddress = u.EmailAddress,
        FirstName = u.FirstName ?? string.Empty,
        LastName = u.LastName ?? string.Empty,
        IsActive = u.IsActive,
        LastLoginDate = u.LastLoginDate,
        FirstTimeLogin = u.FirstTimeLogin,
        SecurityGroupIds = this.dbContext.SecurityGroupUsers
          .Where(sgu => sgu.UserId == u.UserId)
          .Select(sgu => sgu.SecurityGroupId)
          .ToList(),
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<UserDto?> GetUserAsync(int userId)
  {
    return await this.dbContext.Users
      .Where(u => u.UserId == userId)
      .Select(u => new UserDto
      {
        UserId = u.UserId,
        UserName = u.UserName,
        EmailAddress = u.EmailAddress,
        FirstName = u.FirstName ?? string.Empty,
        LastName = u.LastName ?? string.Empty,
        IsActive = u.IsActive,
        LastLoginDate = u.LastLoginDate,
        FirstTimeLogin = u.FirstTimeLogin,
        SecurityGroupIds = this.dbContext.SecurityGroupUsers
          .Where(sgu => sgu.UserId == u.UserId)
          .Select(sgu => sgu.SecurityGroupId)
          .ToList(),
      })
      .FirstOrDefaultAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<List<SecurityRoleDto>> GetSecurityRolesAsync()
  {
    return await this.dbContext.SecurityRoles
      .OrderBy(r => r.SecurityRoleName)
      .Select(r => new SecurityRoleDto
      {
        SecurityRoleId = r.SecurityRoleId,
        SecurityRoleName = r.SecurityRoleName,
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<List<SecurityGroupDto>> GetSecurityGroupsAsync()
  {
    return await this.dbContext.SecurityGroups
      .OrderBy(g => g.SecurityGroupName)
      .Select(g => new SecurityGroupDto
      {
        SecurityGroupId = g.SecurityGroupId,
        SecurityGroupName = g.SecurityGroupName,
        RoleIds = g.SecurityGroupRoles.Select(r => r.SecurityRoleId).ToList(),
        UserIds = g.SecurityGroupUsers.Select(u => u.UserId).ToList(),
      })
      .ToListAsync()
      .ConfigureAwait(false);
  }
}
