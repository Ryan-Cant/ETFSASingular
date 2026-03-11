namespace EtfSA.Security.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Query service for user and security group read operations.
/// </summary>
public interface IUserManagementQueryService
{
  /// <summary>Returns all users ordered by username.</summary>
  Task<List<UserDto>> GetUsersAsync();

  /// <summary>Returns a single user by ID, or <c>null</c> if not found.</summary>
  Task<UserDto?> GetUserAsync(int userId);

  /// <summary>Returns all security roles ordered by name.</summary>
  Task<List<SecurityRoleDto>> GetSecurityRolesAsync();

  /// <summary>Returns all security groups including their role and user memberships.</summary>
  Task<List<SecurityGroupDto>> GetSecurityGroupsAsync();
}
