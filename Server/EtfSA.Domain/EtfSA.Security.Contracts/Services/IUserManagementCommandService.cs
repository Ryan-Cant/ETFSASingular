namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Command service for user and security group write operations.
/// </summary>
public interface IUserManagementCommandService
{
  /// <summary>Creates or updates a user. Pass <c>UserId</c> to update an existing user.</summary>
  Task<UserDto> SaveUserAsync(SaveUserRequest request);

  /// <summary>Soft-deletes a user by setting <c>Inactive = true</c>.</summary>
  Task DeleteUserAsync(int userId);

  /// <summary>Creates or updates a security group including its role and user memberships.</summary>
  Task<SecurityGroupDto> SaveSecurityGroupAsync(SaveSecurityGroupRequest request);

  /// <summary>Deletes a security group and all associated role and user memberships.</summary>
  Task DeleteSecurityGroupAsync(int securityGroupId);
}
