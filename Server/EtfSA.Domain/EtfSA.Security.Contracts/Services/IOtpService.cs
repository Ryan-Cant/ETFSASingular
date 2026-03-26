namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Models.Dtos;

/// <summary>
/// Service for one-time password (OTP) operations.
/// </summary>
public interface IOtpService
{
  /// <summary>Verifies a registration OTP.</summary>
  /// <param name="request">The OTP verification request.</param>
  /// <returns>An <see cref="ApiResponse"/> indicating success or failure.</returns>
  Task<ApiResponse> VerifyRegistrationOtpAsync(OtpVerificationRequest request);

  /// <summary>Resends a registration OTP.</summary>
  /// <param name="request">The OTP verification request identifying the user.</param>
  /// <returns>An <see cref="ApiResponse"/> indicating success or failure.</returns>
  Task<ApiResponse> ResendRegistrationOtpAsync(OtpVerificationRequest request);

  /// <summary>Sends an OTP to the specified investor.</summary>
  /// <param name="investorId">The investor ID.</param>
  /// <param name="userId">The user ID associated with the investor.</param>
  Task SendOtpAsync(int investorId, int userId);

  /// <summary>Verifies an OTP for the specified investor.</summary>
  /// <param name="investorId">The investor ID.</param>
  /// <param name="otp">The OTP code to verify.</param>
  /// <returns>An <see cref="ApiResponse"/> indicating success or failure.</returns>
  Task<ApiResponse> VerifyOtpAsync(int investorId, string otp);
}
