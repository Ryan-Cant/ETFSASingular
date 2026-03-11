namespace EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Service for accessing the current user information.
/// </summary>
public interface ICurrentUserService
{
  /// <summary>
  /// Gets the current user's ID.
  /// </summary>
  /// <returns>The current user ID, or 0 if not authenticated.</returns>
  int GetCurrentUserId();

  /// <summary>
  /// Gets the current user's username.
  /// </summary>
  /// <returns>The current username, or null if not authenticated.</returns>
  string? GetCurrentUserName();

  /// <summary>
  /// Checks if the current user has a specific role.
  /// </summary>
  /// <param name="role">The role to check.</param>
  /// <returns>True if the user has the role, false otherwise.</returns>
  bool HasRole(string role);
}
