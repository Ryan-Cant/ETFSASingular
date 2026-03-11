namespace EtfSA.Security.Contracts.Services;

using System.Collections.Generic;
using System.Security.Claims;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Service for generating and validating JWT tokens.
/// </summary>
public interface IJwtTokenService
{
  /// <summary>
  /// Generates a signed JWT token for the specified user.
  /// </summary>
  TokenInfoDto GenerateToken(int userId, string userName, string fullName, bool isAdmin, IEnumerable<string> roles);

  /// <summary>
  /// Validates a JWT token and returns the associated <see cref="ClaimsPrincipal"/>,
  /// or <c>null</c> if the token is invalid or expired.
  /// </summary>
  ClaimsPrincipal? ValidateToken(string token);
}
