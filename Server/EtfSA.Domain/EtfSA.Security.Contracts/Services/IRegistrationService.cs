namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Command service for investor registration operations.
/// </summary>
public interface IRegistrationService
{
  /// <summary>
  /// Begins the registration flow by sending a verification email.
  /// Returns <c>Ok</c> with the registration ID in <c>AdditionalData</c> on success.
  /// </summary>
  Task<ApiResponse> RegisterAsync(RegisterRequest request);

  /// <summary>
  /// Activates a registration using the token from the verification email,
  /// creating the user and investor records.
  /// </summary>
  Task<ApiResponse> ActivateRegistrationEmailAsync(string token);
}
