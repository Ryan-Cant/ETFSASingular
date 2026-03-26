namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Service for password management operations.
/// </summary>
public interface IPasswordService
{
  /// <summary>Initiates a forgot-password flow by sending a reset link.</summary>
  /// <param name="request">The forgot password request details.</param>
  /// <returns>An <see cref="ApiResponse"/> indicating success or failure.</returns>
  Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request);

  /// <summary>Updates a password using a reset token.</summary>
  /// <param name="request">The update password request details.</param>
  /// <returns>An <see cref="ApiResponse"/> indicating success or failure.</returns>
  Task<ApiResponse> UpdatePasswordAsync(UpdatePasswordRequest request);

  /// <summary>Changes the password for an authenticated user.</summary>
  /// <param name="request">The change password request details.</param>
  /// <param name="userId">The ID of the user changing their password.</param>
  /// <returns>An <see cref="ApiResponse"/> indicating success or failure.</returns>
  Task<ApiResponse> ChangePasswordAsync(ChangePasswordRequest request, int userId);

  /// <summary>Initiates a forgot-username flow by sending the username to the user's email.</summary>
  /// <param name="request">The forgot username request details.</param>
  /// <returns>An <see cref="ApiResponse"/> indicating success or failure.</returns>
  Task<ApiResponse> ForgotUsernameAsync(ForgotUsernameRequest request);
}
