namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Models.Dtos;

public interface IOtpService
{
  Task<ApiResponse> VerifyRegistrationOtpAsync(OtpVerificationRequest request);

  Task<ApiResponse> ResendRegistrationOtpAsync(OtpVerificationRequest request);

  Task SendOtpAsync(int investorId, int userId);

  Task<ApiResponse> VerifyOtpAsync(int investorId, string otp);
}
