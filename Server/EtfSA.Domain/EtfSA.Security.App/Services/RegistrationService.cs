namespace EtfSA.Security.App.Services;

using System;
using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Dtos;
using EtfSA.Security.Models.Models;
using EtfSA.Security.Models.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class RegistrationService(
  SecurityDbContext dbContext,
  IPasswordHasher passwordHasher,
  IEmailService emailService,
  IOtpService otpService,
  IOptions<AppOptions> appOptions
) : IRegistrationService
{
  private readonly SecurityDbContext dbContext = dbContext;
  private readonly IPasswordHasher passwordHasher = passwordHasher;
  private readonly IEmailService emailService = emailService;
  private readonly IOtpService otpService = otpService;
  private readonly string baseUrl = appOptions.Value.BaseUrl;

  public async Task<ApiResponse> RegisterAsync(RegisterRequest request)
  {
    // Validate required fields
    if (string.IsNullOrWhiteSpace(request.FirstName))
      return ApiResponse.Fail("First name is required.");
    if (string.IsNullOrWhiteSpace(request.Surname))
      return ApiResponse.Fail("Surname is required.");
    if (string.IsNullOrWhiteSpace(request.EmailAddress))
      return ApiResponse.Fail("Email address is required.");
    if (string.IsNullOrWhiteSpace(request.Password))
      return ApiResponse.Fail("Password is required.");

    // Validate password policy
    var passwordError = SecurityHelpers.ValidatePasswordPolicy(request.Password);
    if (passwordError != null)
      return ApiResponse.Fail(passwordError);

    // Check for existing user with same email - return generic success to avoid enumeration
    var existingUser = await this.dbContext.Users
      .AnyAsync(u => u.EmailAddress == request.EmailAddress && !u.Inactive);
    if (existingUser)
      return ApiResponse.Ok();

    // Check for existing pending registration
    var existingRegistration = await this.dbContext.Registrations
      .FirstOrDefaultAsync(r => r.EmailAddress == request.EmailAddress && !r.Activated);

    if (existingRegistration != null)
    {
      // Resend verification email for existing pending registration
      var existingVerification = await this.dbContext.EmailVerifications
        .FirstOrDefaultAsync(ev => ev.PrimaryKeyID == existingRegistration.RegistrationId
          && ev.EmailVerificationTypeID == 1
          && ev.VerifiedDate == null);

      if (existingVerification != null)
      {
        var existingUrl = $"{this.baseUrl}/registerActivation?token={existingVerification.Salt}";
        await this.emailService.SendRegistrationVerificationEmailAsync(
          request.EmailAddress, request.FirstName, existingUrl);

        return ApiResponse.Ok(existingRegistration.RegistrationId.ToString());
      }
    }

    // Hash password
    var (hash, salt) = this.passwordHasher.HashPassword(request.Password);

    // Generate OTP
    var otp = SecurityHelpers.GenerateOtp();

    // Create registration
    var registration = new Registration
    {
      FirstName = request.FirstName,
      Surname = request.Surname,
      EmailAddress = request.EmailAddress,
      Password = hash,
      Salt = salt,
      OTP = otp,
      OTPExpiryDate = DateTime.UtcNow.AddMinutes(30),
      InvestorTypeID = request.InvestorTypeId,
      OTPTypeID = request.OtpTypeId,
      CellNo = request.CellNo,
      SendEmailOnly = request.SendEmailOnly,
      CreatedDate = DateTime.UtcNow
    };

    this.dbContext.Registrations.Add(registration);
    await this.dbContext.SaveChangesAsync();

    // Create email verification record
    var verificationSalt = Guid.NewGuid().ToString("N");
    var emailVerification = new EmailVerification
    {
      EmailAddress = request.EmailAddress,
      EmailVerificationTypeID = 1, // Registration
      PrimaryKeyID = registration.RegistrationId,
      Salt = verificationSalt,
      CreatedDate = DateTime.UtcNow
    };

    this.dbContext.EmailVerifications.Add(emailVerification);
    await this.dbContext.SaveChangesAsync();

    // Send verification email
    var verificationUrl = $"{this.baseUrl}/registerActivation?token={verificationSalt}";
    await this.emailService.SendRegistrationVerificationEmailAsync(
      request.EmailAddress, request.FirstName, verificationUrl);

    return ApiResponse.Ok(registration.RegistrationId.ToString());
  }

  public async Task<ApiResponse> ActivateRegistrationEmailAsync(string token)
  {
    // Find the email verification by salt (expires after 48 hours)
    var verification = await this.dbContext.EmailVerifications
      .FirstOrDefaultAsync(ev => ev.Salt == token
        && ev.EmailVerificationTypeID == 1
        && ev.VerifiedDate == null
        && ev.CreatedDate > DateTime.UtcNow.AddHours(-48));

    if (verification == null)
      return ApiResponse.Fail("Invalid or expired verification link.");

    // Find the registration
    var registration = await this.dbContext.Registrations
      .FirstOrDefaultAsync(r => r.RegistrationId == verification.PrimaryKeyID && !r.Activated);

    if (registration == null)
      return ApiResponse.Fail("Registration not found or already activated.");

    // Use a transaction for the multi-step activation
    using var transaction = await this.dbContext.Database.BeginTransactionAsync();

    try
    {
      // Mark verification as verified
      verification.VerifiedDate = DateTime.UtcNow;

      // Mark registration as activated
      registration.Activated = true;

      // Create User
      var user = new User
      {
        Guid = registration.RecordUID,
        UserName = registration.EmailAddress,
        EmailAddress = registration.EmailAddress,
        FirstName = registration.FirstName,
        LastName = registration.Surname,
        Password = registration.Password,
        Salt = registration.Salt,
        PasswordChangeDate = DateTime.UtcNow,
        IsActive = true,
        FirstTimeLogin = true
      };

      this.dbContext.Users.Add(user);
      await this.dbContext.SaveChangesAsync();

      // Create Investor
      var investor = new Investor
      {
        InvestorTypeId = registration.InvestorTypeID,
        InvestorStatusId = 1, // Active
        FirstNames = registration.FirstName,
        Surname = registration.Surname,
        EmailAddress = registration.EmailAddress,
        CellphoneNo = registration.CellNo,
        UserID = user.UserId,
        OTPCommunicationPreferenceTypeID = registration.OTPTypeID
      };

      this.dbContext.Investors.Add(investor);
      await this.dbContext.SaveChangesAsync();

      // Create 5 InvestorCommunicationPreference records
      for (var typeId = 1; typeId <= 5; typeId++)
      {
        this.dbContext.InvestorCommunicationPreferences.Add(new InvestorCommunicationPreference
        {
          InvestorId = investor.InvestorId,
          CommunicationPreferenceTypeId = typeId
        });
      }

      await this.dbContext.SaveChangesAsync();
      await transaction.CommitAsync();

      return ApiResponse.Ok();
    }
    catch
    {
      await transaction.RollbackAsync();
      throw;
    }
  }

}
