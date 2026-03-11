namespace EtfSA.Security.App.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Dtos;
using EtfSA.Security.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Neo.Sms;

public class OtpService(
  SecurityDbContext dbContext,
  IEmailService emailService,
  ISmsSender smsSender,
  ILogger<OtpService> logger
) : IOtpService
{
  private readonly SecurityDbContext dbContext = dbContext;
  private readonly IEmailService emailService = emailService;
  private readonly ISmsSender smsSender = smsSender;
  private readonly ILogger<OtpService> logger = logger;

  private const int OtpExpiryMinutes = 30;

  private const int MaxRegistrationOtpAttempts = 5;

  public async Task<ApiResponse> VerifyRegistrationOtpAsync(OtpVerificationRequest request)
  {
    var registration = await this.dbContext.Registrations
      .FirstOrDefaultAsync(r => r.RegistrationId == request.RegistrationId && !r.Activated);

    if (registration == null)
      return ApiResponse.Fail("Registration not found.");

    // Brute-force protection: invalidate OTP after too many failed attempts
    if (registration.FailedOtpCount >= MaxRegistrationOtpAttempts)
    {
      registration.OTP = null;
      registration.OTPExpiryDate = null;
      await this.dbContext.SaveChangesAsync();
      return ApiResponse.Fail("Too many failed OTP attempts. Please request a new OTP.");
    }

    if (registration.OTPExpiryDate < DateTime.UtcNow)
      return ApiResponse.Fail("OTP has expired. Please request a new one.");

    if (!string.Equals(registration.OTP, request.Otp, StringComparison.OrdinalIgnoreCase))
    {
      registration.FailedOtpCount++;
      await this.dbContext.SaveChangesAsync();
      return ApiResponse.Fail("Invalid OTP.");
    }

    // OTP verified - clear it
    registration.OTP = null;
    registration.OTPExpiryDate = null;
    registration.FailedOtpCount = 0;
    await this.dbContext.SaveChangesAsync();

    return ApiResponse.Ok();
  }

  public async Task<ApiResponse> ResendRegistrationOtpAsync(OtpVerificationRequest request)
  {
    var registration = await this.dbContext.Registrations
      .FirstOrDefaultAsync(r => r.RegistrationId == request.RegistrationId && !r.Activated);

    if (registration == null)
      return ApiResponse.Fail("Registration not found.");

    // Generate new OTP and reset failure counter so user can attempt verification
    var otp = SecurityHelpers.GenerateOtp();
    registration.OTP = otp;
    registration.OTPExpiryDate = DateTime.UtcNow.AddMinutes(OtpExpiryMinutes);
    registration.FailedOtpCount = 0;
    await this.dbContext.SaveChangesAsync();

    // Send OTP based on preference
    var otpType = (OtpType?)registration.OTPTypeID ?? OtpType.Email;
    if (otpType == OtpType.Email || otpType == OtpType.Both)
    {
      await this.emailService.SendOtpEmailAsync(registration.EmailAddress, registration.FirstName, otp);
    }

    if ((otpType == OtpType.CellNo || otpType == OtpType.Both)
        && !string.IsNullOrWhiteSpace(registration.CellNo))
    {
      await this.SendSmsAsync(registration.CellNo, otp).ConfigureAwait(false);
    }

    return ApiResponse.Ok();
  }

  public async Task SendOtpAsync(int investorId, int userId)
  {
    var investor = await this.dbContext.Investors
      .FirstOrDefaultAsync(i => i.InvestorId == investorId && i.UserID == userId && !i.Inactive)
      ?? throw new Core.Models.Infrastructure.InvalidDomainOperationException("Investor not found.");

    // Check lockout using exponential backoff: POWER(8, failCount+1) / 4 seconds
    if (investor.OTPLockoutTime.HasValue && investor.OTPLockoutTime > DateTime.UtcNow)
    {
      throw new Core.Models.Infrastructure.InvalidDomainOperationException(
        "Too many OTP requests. Please try again later.");
    }

    var otp = SecurityHelpers.GenerateOtp();
    investor.OTP = otp;
    investor.OTPExpiryDate = DateTime.UtcNow.AddMinutes(OtpExpiryMinutes);
    await this.dbContext.SaveChangesAsync();

    // Send OTP based on investor preference
    var otpType = (OtpType?)investor.OTPCommunicationPreferenceTypeID ?? OtpType.Email;
    if (otpType == OtpType.Email || otpType == OtpType.Both)
    {
      if (!string.IsNullOrWhiteSpace(investor.EmailAddress))
      {
        await this.emailService.SendOtpEmailAsync(investor.EmailAddress, investor.FirstNames, otp);
      }
    }

    if ((otpType == OtpType.CellNo || otpType == OtpType.Both)
        && !string.IsNullOrWhiteSpace(investor.CellphoneNo))
    {
      await this.SendSmsAsync(investor.CellphoneNo, otp).ConfigureAwait(false);
    }
  }

  public async Task<ApiResponse> VerifyOtpAsync(int investorId, string otp)
  {
    var investor = await this.dbContext.Investors
      .FirstOrDefaultAsync(i => i.InvestorId == investorId && !i.Inactive);

    if (investor == null)
      return ApiResponse.Fail("Investor not found.");

    // Check lockout
    if (investor.OTPLockoutTime.HasValue && investor.OTPLockoutTime > DateTime.UtcNow)
      return ApiResponse.Fail("Too many failed OTP attempts. Please try again later.");

    if (investor.OTPExpiryDate < DateTime.UtcNow)
      return ApiResponse.Fail("OTP has expired. Please request a new one.");

    if (!string.Equals(investor.OTP, otp, StringComparison.OrdinalIgnoreCase))
    {
      // Increment failed count and apply exponential backoff lockout (capped at 1 hour)
      investor.FailedCount++;
      var lockoutSeconds = Math.Min(Math.Pow(8, investor.FailedCount + 1) / 4, 3600);
      investor.OTPLockoutTime = DateTime.UtcNow.AddSeconds(lockoutSeconds);
      await this.dbContext.SaveChangesAsync();

      return ApiResponse.Fail("Invalid OTP.");
    }

    // OTP verified - reset
    investor.OTP = null;
    investor.OTPExpiryDate = null;
    investor.FailedCount = 0;
    investor.OTPLockoutTime = null;
    await this.dbContext.SaveChangesAsync();

    return ApiResponse.Ok();
  }

  private async Task SendSmsAsync(string cellNumber, string otp)
  {
    try
    {
      var result = await this.smsSender.SendSmsAsync(
        new SmsMessage(cellNumber, $"Your etfSA OTP is: {otp}. Valid for {OtpExpiryMinutes} minutes.", "OTP")
      ).ConfigureAwait(false);

      if (!result.Sent)
      {
        this.logger.LogWarning("SMS delivery failed for {CellNumber}: {Error}", cellNumber, result.ErrorMessage);
      }
    }
    catch (Exception ex)
    {
      this.logger.LogError(ex, "Error sending OTP SMS to {CellNumber}", cellNumber);
    }
  }
}
