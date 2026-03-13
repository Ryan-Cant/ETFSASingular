namespace EtfSA.Investors.App.Services;

using System;
using System.Threading.Tasks;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Security.Contracts.Services;

/// <summary>
/// Manages OTP workflows for cell number and OTP method changes.
/// Matches VB InvestorIntegration OTP workflow logic.
/// </summary>
public class OtpWorkflowService(
  IInvestorQueryService investorQueryService,
  IInvestorCommandService investorCommandService,
  IOtpService otpService) : IOtpWorkflowService
{
  /// <inheritdoc/>
  public async Task<ApiResponse> SendChangeCellNoOtpAsync(int investorId, string newCellNo)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor not found.");

    if (string.IsNullOrWhiteSpace(newCellNo))
    {
      return ApiResponse.Fail("Cell number is required.");
    }

    // Generate OTP and store on investor for later verification
    var otp = GenerateOtp();
    investor.OTP = otp;
    investor.OTPExpiryDate = DateTime.UtcNow.AddMinutes(10);
    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    // In VB, split OTP was sent half to email, half to SMS.
    // The actual sending is handled by the notification service.
    // TODO: Send split OTP via email + SMS when notification service is wired up
    return ApiResponse.Ok();
  }

  /// <inheritdoc/>
  public async Task<ApiResponse> VerifyChangeCellNoOtpAsync(int investorId, string otp)
  {
    var securityResult = await otpService.VerifyOtpAsync(investorId, otp).ConfigureAwait(false);
    return securityResult.Success ? ApiResponse.Ok() : ApiResponse.Fail("OTP verification failed.");
  }

  /// <inheritdoc/>
  public async Task<ApiResponse> BeginChangeOtpMethodAsync(int investorId, int communicationPreferenceTypeId)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor not found.");

    // Send OTP to current cell number for verification
    var otp = GenerateOtp();
    investor.OTP = otp;
    investor.OTPExpiryDate = DateTime.UtcNow.AddMinutes(10);
    await investorCommandService.SaveInvestorAsync(investor).ConfigureAwait(false);

    // TODO: Send OTP via SMS when notification service is wired up
    return ApiResponse.Ok();
  }

  /// <inheritdoc/>
  public async Task<string> EndChangeOtpMethodAsync(int investorId, string otp)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Investor not found.");

    await otpService.VerifyOtpAsync(investorId, otp).ConfigureAwait(false);

    // The actual preference type change is handled by the caller or a subsequent PutInvestor call
    return "success";
  }

  private static string GenerateOtp()
  {
    return Random.Shared.Next(100000, 999999).ToString();
  }
}
