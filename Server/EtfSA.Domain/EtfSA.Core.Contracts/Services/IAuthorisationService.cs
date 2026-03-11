namespace EtfSA.Core.Contracts.Services;

using System.Threading.Tasks;

/// <summary>
/// Service for handling authorization.
/// </summary>
public interface IAuthorisationService
{
  /// <summary>
  /// Asserts that the current user has the specified role.
  /// </summary>
  /// <param name="role">The role to check.</param>
  /// <exception cref="UnauthorizedAccessException">Thrown when the user does not have the role.</exception>
  Task AssertUserHasRoleAsync(object role);

  /// <summary>
  /// Checks if the current user has the specified role.
  /// </summary>
  /// <param name="role">The role to check.</param>
  /// <returns>True if the user has the role, false otherwise.</returns>
  Task<bool> UserHasRoleAsync(object role);

  /// <summary>
  /// Gets the current user's ID.
  /// </summary>
  /// <returns>The current user ID.</returns>
  int GetCurrentUserId();
}
