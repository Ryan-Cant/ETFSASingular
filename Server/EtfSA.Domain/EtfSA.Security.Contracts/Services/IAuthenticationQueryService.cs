namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Query service for authentication read operations.
/// </summary>
public interface IAuthenticationQueryService
{
  /// <summary>
  /// Generates a fresh token for an already-authenticated user.
  /// </summary>
  Task<TokenInfoDto> RefreshTokenInfoAsync(int userId);
}
