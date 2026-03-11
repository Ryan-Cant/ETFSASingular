namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Command service for authentication write operations.
/// </summary>
public interface IAuthenticationCommandService
{
  /// <summary>
  /// Authenticates a user and returns a login response including a JWT token.
  /// </summary>
  Task<LoginResponse> LoginAsync(LoginRequest request, string? ipAddress);
}
