namespace EtfSA.Security.Contracts.Services;

using System.Threading.Tasks;

/// <summary>
/// Service for queuing and sending security-related emails.
/// </summary>
public interface IEmailService
{
  /// <summary>Queues an email for delivery by the background email processor.</summary>
  Task QueueEmailAsync(string to, string subject, string body);

  /// <summary>Queues a registration email verification email.</summary>
  Task SendRegistrationVerificationEmailAsync(string toEmail, string firstName, string verificationUrl);

  /// <summary>Queues a forgot-password email with a reset link.</summary>
  Task SendForgotPasswordEmailAsync(string toEmail, string firstName, string resetUrl);

  /// <summary>Queues an OTP email.</summary>
  Task SendOtpEmailAsync(string toEmail, string firstName, string otp);

  /// <summary>Queues a username reminder email.</summary>
  Task SendForgotUsernameEmailAsync(string toEmail, string firstName, string userName);
}
