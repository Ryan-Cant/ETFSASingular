namespace EtfSA.Security.App.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Dtos;
using EtfSA.Security.Models.Models;
using EtfSA.Security.Models.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class PasswordService(
  SecurityDbContext dbContext,
  IPasswordHasher passwordHasher,
  IEmailService emailService,
  IOptions<AppOptions> appOptions
) : IPasswordService
{
  private readonly SecurityDbContext dbContext = dbContext;
  private readonly IPasswordHasher passwordHasher = passwordHasher;
  private readonly IEmailService emailService = emailService;
  private readonly string baseUrl = appOptions.Value.BaseUrl;

  public async Task<ApiResponse> ForgotPasswordAsync(ForgotPasswordRequest request)
  {
    // Always return success to avoid revealing account existence
    var user = await this.dbContext.Users
      .FirstOrDefaultAsync(u => u.UserName == request.Username && !u.Inactive);

    if (user != null)
    {
      // Invalidate any existing pending password reset tokens
      var existingResets = await this.dbContext.EmailVerifications
        .Where(ev => ev.PrimaryKeyID == user.UserId
          && ev.EmailVerificationTypeID == 2
          && ev.VerifiedDate == null)
        .ToListAsync();
      foreach (var existing in existingResets)
      {
        existing.VerifiedDate = DateTime.UtcNow;
      }

      // Create email verification for password reset
      var salt = Guid.NewGuid().ToString("N");
      var emailVerification = new EmailVerification
      {
        EmailAddress = user.EmailAddress,
        EmailVerificationTypeID = 2, // Password Reset
        PrimaryKeyID = user.UserId,
        Salt = salt,
        CreatedDate = DateTime.UtcNow
      };

      this.dbContext.EmailVerifications.Add(emailVerification);

      // Mark user as in reset state
      user.ResetState = true;
      await this.dbContext.SaveChangesAsync();

      var resetUrl = $"{this.baseUrl}/update-password/{salt}";
      await this.emailService.SendForgotPasswordEmailAsync(
        user.EmailAddress, user.FirstName ?? user.UserName, resetUrl);
    }

    return ApiResponse.Ok();
  }

  public async Task<ApiResponse> UpdatePasswordAsync(UpdatePasswordRequest request)
  {
    if (string.IsNullOrWhiteSpace(request.QueryString))
      return ApiResponse.Fail("Invalid reset link.");

    if (string.IsNullOrWhiteSpace(request.NewPassword))
      return ApiResponse.Fail("New password is required.");

    var passwordError = SecurityHelpers.ValidatePasswordPolicy(request.NewPassword);
    if (passwordError != null)
      return ApiResponse.Fail(passwordError);

    // Find the verification record (expires after 24 hours)
    var verification = await this.dbContext.EmailVerifications
      .FirstOrDefaultAsync(ev => ev.Salt == request.QueryString
        && ev.EmailVerificationTypeID == 2
        && ev.VerifiedDate == null
        && ev.CreatedDate > DateTime.UtcNow.AddHours(-24));

    if (verification == null)
      return ApiResponse.Fail("Invalid or expired reset link.");

    var user = await this.dbContext.Users
      .FirstOrDefaultAsync(u => u.UserId == verification.PrimaryKeyID && !u.Inactive);

    if (user == null)
      return ApiResponse.Fail("User not found.");

    // Hash new password
    var (hash, salt) = this.passwordHasher.HashPassword(request.NewPassword);
    user.Password = hash;
    user.Salt = salt;
    user.PasswordChangeDate = DateTime.UtcNow;
    user.ResetState = false;

    // Mark verification as used
    verification.VerifiedDate = DateTime.UtcNow;

    await this.dbContext.SaveChangesAsync();

    return ApiResponse.Ok();
  }

  public async Task<ApiResponse> ChangePasswordAsync(ChangePasswordRequest request, int userId)
  {
    if (string.IsNullOrWhiteSpace(request.OldPassword))
      return ApiResponse.Fail("Old password is required.");
    if (string.IsNullOrWhiteSpace(request.NewPassword))
      return ApiResponse.Fail("New password is required.");

    var passwordError = SecurityHelpers.ValidatePasswordPolicy(request.NewPassword);
    if (passwordError != null)
      return ApiResponse.Fail(passwordError);

    var user = await this.dbContext.Users
      .FirstOrDefaultAsync(u => u.UserId == userId && !u.Inactive);

    if (user == null)
      return ApiResponse.Fail("User not found.");

    // Verify old password
    var oldPasswordValid = false;

    if (user.Password != null && user.Salt != null && user.Salt.Length > 0)
    {
      oldPasswordValid = this.passwordHasher.VerifyPbkdf2(request.OldPassword, user.Password, user.Salt);
    }

    if (!oldPasswordValid && user.Password != null)
    {
      oldPasswordValid = this.passwordHasher.VerifySha1Legacy(request.OldPassword, user.Password);
    }

    if (!oldPasswordValid)
      return ApiResponse.Fail("Current password is incorrect.");

    // Hash new password
    var (hash, salt) = this.passwordHasher.HashPassword(request.NewPassword);
    user.Password = hash;
    user.Salt = salt;
    user.PasswordChangeDate = DateTime.UtcNow;
    user.FirstTimeLogin = false;

    await this.dbContext.SaveChangesAsync();

    return ApiResponse.Ok();
  }

  public async Task<ApiResponse> ForgotUsernameAsync(ForgotUsernameRequest request)
  {
    // Always return success to avoid revealing account existence
    if (!string.IsNullOrWhiteSpace(request.IdNo))
    {
      var investor = await this.dbContext.Investors
        .FirstOrDefaultAsync(i => i.IDNumber == request.IdNo && !i.Inactive);

      if (investor?.UserID != null && !string.IsNullOrWhiteSpace(investor.EmailAddress))
      {
        var user = await this.dbContext.Users
          .FirstOrDefaultAsync(u => u.UserId == investor.UserID && !u.Inactive);

        if (user != null)
        {
          await this.emailService.SendForgotUsernameEmailAsync(
            investor.EmailAddress, investor.FirstNames, user.UserName);
        }
      }
    }

    return ApiResponse.Ok();
  }
}
