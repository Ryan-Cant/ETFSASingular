namespace EtfSA.Security.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Dtos;
using EtfSA.Security.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Command service for user and security group write operations.
/// </summary>
public class UserManagementCommandService(
  SecurityDbContext dbContext,
  IPasswordHasher passwordHasher
) : IUserManagementCommandService
{
  private readonly SecurityDbContext dbContext = dbContext;
  private readonly IPasswordHasher passwordHasher = passwordHasher;

  /// <inheritdoc/>
  public async Task<UserDto> SaveUserAsync(SaveUserRequest request)
  {
    if (request.UserId.HasValue)
    {
      return await UpdateUserAsync(request).ConfigureAwait(false);
    }

    return await CreateUserAsync(request).ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task DeleteUserAsync(int userId)
  {
    var user = await this.dbContext.Users
      .FirstOrDefaultAsync(u => u.UserId == userId)
      .ConfigureAwait(false);

    if (user == null)
    {
      throw new InvalidDomainOperationException("User not found.");
    }

    user.Inactive = true;
    user.IsActive = false;
    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  /// <inheritdoc/>
  public async Task<SecurityGroupDto> SaveSecurityGroupAsync(SaveSecurityGroupRequest request)
  {
    SecurityGroup group;

    if (request.SecurityGroupId.HasValue)
    {
      group = await this.dbContext.SecurityGroups
        .Include(g => g.SecurityGroupRoles)
        .Include(g => g.SecurityGroupUsers)
        .FirstOrDefaultAsync(g => g.SecurityGroupId == request.SecurityGroupId.Value)
        .ConfigureAwait(false)
        ?? throw new InvalidDomainOperationException("Security group not found.");

      group.SecurityGroupName = request.SecurityGroupName;
    }
    else
    {
      group = new SecurityGroup { SecurityGroupName = request.SecurityGroupName };
      this.dbContext.SecurityGroups.Add(group);
    }

    // Sync roles
    if (request.SecurityGroupId.HasValue)
    {
      this.dbContext.SecurityGroupRoles.RemoveRange(group.SecurityGroupRoles);
    }

    foreach (var roleId in request.RoleIds)
    {
      group.SecurityGroupRoles.Add(new SecurityGroupRole
      {
        SecurityGroupId = group.SecurityGroupId,
        SecurityRoleId = roleId,
      });
    }

    // Sync users
    if (request.SecurityGroupId.HasValue)
    {
      this.dbContext.SecurityGroupUsers.RemoveRange(group.SecurityGroupUsers);
    }

    foreach (var userId in request.UserIds)
    {
      group.SecurityGroupUsers.Add(new SecurityGroupUser
      {
        SecurityGroupId = group.SecurityGroupId,
        UserId = userId,
      });
    }

    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);

    return new SecurityGroupDto
    {
      SecurityGroupId = group.SecurityGroupId,
      SecurityGroupName = group.SecurityGroupName,
      RoleIds = request.RoleIds,
      UserIds = request.UserIds,
    };
  }

  /// <inheritdoc/>
  public async Task DeleteSecurityGroupAsync(int securityGroupId)
  {
    var group = await this.dbContext.SecurityGroups
      .Include(g => g.SecurityGroupRoles)
      .Include(g => g.SecurityGroupUsers)
      .FirstOrDefaultAsync(g => g.SecurityGroupId == securityGroupId)
      .ConfigureAwait(false);

    if (group == null)
    {
      throw new InvalidDomainOperationException("Security group not found.");
    }

    this.dbContext.SecurityGroupRoles.RemoveRange(group.SecurityGroupRoles);
    this.dbContext.SecurityGroupUsers.RemoveRange(group.SecurityGroupUsers);
    this.dbContext.SecurityGroups.Remove(group);
    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  private async Task<UserDto> CreateUserAsync(SaveUserRequest request)
  {
    if (string.IsNullOrWhiteSpace(request.Password))
    {
      throw new InvalidDomainOperationException("Password is required for new users.");
    }

    var existing = await this.dbContext.Users
      .AnyAsync(u => u.UserName == request.UserName)
      .ConfigureAwait(false);

    if (existing)
    {
      throw new InvalidDomainOperationException("A user with this username already exists.");
    }

    var (hash, salt) = this.passwordHasher.HashPassword(request.Password);

    var user = new Core.Models.Models.User
    {
      UserName = request.UserName,
      EmailAddress = request.EmailAddress,
      FirstName = request.FirstName,
      LastName = request.LastName,
      IsActive = request.IsActive,
      Inactive = !request.IsActive,
      Password = hash,
      Salt = salt,
      Guid = Guid.NewGuid(),
      FirstTimeLogin = true,
      PasswordChangeDate = DateTime.UtcNow,
    };

    this.dbContext.Users.Add(user);
    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);

    await SyncUserSecurityGroupsAsync(user.UserId, request.SecurityGroupIds).ConfigureAwait(false);

    return await FetchUserDtoAsync(user.UserId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Failed to retrieve created user.");
  }

  private async Task<UserDto> UpdateUserAsync(SaveUserRequest request)
  {
    var user = await this.dbContext.Users
      .FirstOrDefaultAsync(u => u.UserId == request.UserId!.Value)
      .ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("User not found.");

    user.UserName = request.UserName;
    user.EmailAddress = request.EmailAddress;
    user.FirstName = request.FirstName;
    user.LastName = request.LastName;
    user.IsActive = request.IsActive;
    user.Inactive = !request.IsActive;

    if (!string.IsNullOrWhiteSpace(request.Password))
    {
      var (hash, salt) = this.passwordHasher.HashPassword(request.Password);
      user.Password = hash;
      user.Salt = salt;
      user.PasswordChangeDate = DateTime.UtcNow;
    }

    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);

    await SyncUserSecurityGroupsAsync(user.UserId, request.SecurityGroupIds).ConfigureAwait(false);

    return await FetchUserDtoAsync(user.UserId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Failed to retrieve updated user.");
  }

  private async Task SyncUserSecurityGroupsAsync(int userId, List<int> securityGroupIds)
  {
    var existing = await this.dbContext.SecurityGroupUsers
      .Where(sgu => sgu.UserId == userId)
      .ToListAsync()
      .ConfigureAwait(false);

    this.dbContext.SecurityGroupUsers.RemoveRange(existing);

    foreach (var groupId in securityGroupIds)
    {
      this.dbContext.SecurityGroupUsers.Add(new SecurityGroupUser
      {
        SecurityGroupId = groupId,
        UserId = userId,
      });
    }

    await this.dbContext.SaveChangesAsync().ConfigureAwait(false);
  }

  private async Task<UserDto?> FetchUserDtoAsync(int userId)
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
}
