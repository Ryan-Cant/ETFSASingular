namespace EtfSA.Investors.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;

/// <summary>
/// Manages OTP workflows for cell number changes and OTP method changes.
/// </summary>
public interface IOtpWorkflowService
{
  /// <summary>
  /// Sends a split OTP for cell number change (half via email, half via SMS to new number).
  /// </summary>
  Task<ApiResponse> SendChangeCellNoOtpAsync(int investorId, string newCellNo);

  /// <summary>
  /// Verifies the split OTP and updates the investor's cell number.
  /// </summary>
  Task<ApiResponse> VerifyChangeCellNoOtpAsync(int investorId, string otp);

  /// <summary>
  /// Sends an OTP to begin changing OTP delivery method.
  /// </summary>
  Task<ApiResponse> BeginChangeOtpMethodAsync(int investorId, int communicationPreferenceTypeId);

  /// <summary>
  /// Verifies the OTP and updates the OTP delivery method.
  /// </summary>
  Task<string> EndChangeOtpMethodAsync(int investorId, string otp);
}
