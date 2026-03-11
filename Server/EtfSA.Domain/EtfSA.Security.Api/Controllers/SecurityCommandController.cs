namespace EtfSA.Security.Api.Controllers;

using System;
using System.Security.Claims;
using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles authentication write operations: login, registration, password management, and OTP.
/// </summary>
[Route("api/security")]
[ApiController]
public class SecurityCommandController(
  IAuthenticationCommandService authenticationCommandService,
  IRegistrationService registrationService,
  IOtpService otpService,
  IPasswordService passwordService
) : ControllerBase
{
  private readonly IAuthenticationCommandService authenticationCommandService = authenticationCommandService;
  private readonly IRegistrationService registrationService = registrationService;
  private readonly IOtpService otpService = otpService;
  private readonly IPasswordService passwordService = passwordService;

  /// <summary>Authenticates a user and returns a JWT token.</summary>
  [HttpPost("login")]
  [AllowAnonymous]
  public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
  {
    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
    var result = await this.authenticationCommandService.LoginAsync(request, ipAddress);
    return Ok(result);
  }

  /// <summary>Begins the investor registration flow by sending a verification email.</summary>
  [HttpPost("register")]
  [AllowAnonymous]
  public async Task<ActionResult<ApiResponse>> Register([FromBody] RegisterRequest request)
  {
    var result = await this.registrationService.RegisterAsync(request);
    return Ok(result);
  }

  /// <summary>Activates a registration using the token from the verification email.</summary>
  [HttpPost("register/activate-registration-email/{token}")]
  [AllowAnonymous]
  public async Task<ActionResult<ApiResponse>> ActivateRegistrationEmail(string token)
  {
    var result = await this.registrationService.ActivateRegistrationEmailAsync(token);
    return Ok(result);
  }

  /// <summary>Verifies the OTP entered during registration.</summary>
  [HttpPost("check-otp")]
  [AllowAnonymous]
  public async Task<ActionResult<ApiResponse>> CheckOtp([FromBody] OtpVerificationRequest request)
  {
    var result = await this.otpService.VerifyRegistrationOtpAsync(request);
    return Ok(result);
  }

  /// <summary>Resends a registration OTP to the user.</summary>
  [HttpPost("resend-otp")]
  [AllowAnonymous]
  public async Task<ActionResult<ApiResponse>> ResendOtp([FromBody] OtpVerificationRequest request)
  {
    var result = await this.otpService.ResendRegistrationOtpAsync(request);
    return Ok(result);
  }

  /// <summary>Sends a password reset email to the specified username.</summary>
  [HttpPost("forgot-password")]
  [AllowAnonymous]
  public async Task<ActionResult<ApiResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request)
  {
    var result = await this.passwordService.ForgotPasswordAsync(request);
    return Ok(result);
  }

  /// <summary>Resets a password using the token from the password reset email.</summary>
  [HttpPost("update-password")]
  [AllowAnonymous]
  public async Task<ActionResult<ApiResponse>> UpdatePassword([FromBody] UpdatePasswordRequest request)
  {
    var result = await this.passwordService.UpdatePasswordAsync(request);
    return Ok(result);
  }

  /// <summary>Changes the authenticated user's password.</summary>
  [HttpPost("change-password")]
  [Authorize]
  public async Task<ActionResult<ApiResponse>> ChangePassword([FromBody] ChangePasswordRequest request)
  {
    var userId = GetCurrentUserId();
    var result = await this.passwordService.ChangePasswordAsync(request, userId);
    return Ok(result);
  }

  /// <summary>Sends an OTP to the authenticated investor for trade confirmation.</summary>
  [HttpPost("send-otp")]
  [Authorize]
  public async Task<ActionResult> SendOtp([FromQuery] int investorId)
  {
    var userId = GetCurrentUserId();
    await this.otpService.SendOtpAsync(investorId, userId);
    return Ok();
  }

  /// <summary>Sends a username reminder email to the address linked to the provided ID number.</summary>
  [HttpPost("forgot-username")]
  [AllowAnonymous]
  public async Task<ActionResult<ApiResponse>> ForgotUsername([FromBody] ForgotUsernameRequest request)
  {
    var result = await this.passwordService.ForgotUsernameAsync(request);
    return Ok(result);
  }

  private int GetCurrentUserId()
  {
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
    {
      throw new UnauthorizedAccessException("Invalid user identity.");
    }

    return userId;
  }
}
