namespace EtfSA.Security.App.Services;

using System.Net;
using System.Threading.Tasks;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models;
using EtfSA.Security.Models.Models;

public class EmailService(SecurityDbContext dbContext) : IEmailService
{
  private readonly SecurityDbContext dbContext = dbContext;

  public async Task QueueEmailAsync(string to, string subject, string body)
  {
    var email = new Email
    {
      ToEmailAddress = to,
      Subject = subject,
      EmailBody = body
    };

    this.dbContext.Emails.Add(email);
    await this.dbContext.SaveChangesAsync();
  }

  public Task SendRegistrationVerificationEmailAsync(string toEmail, string firstName, string verificationUrl)
  {
    var safeName = WebUtility.HtmlEncode(firstName);
    var safeUrl = WebUtility.HtmlEncode(verificationUrl);
    var body = $@"
      <html>
      <body>
        <p>Dear {safeName},</p>
        <p>Thank you for registering with etfSA.</p>
        <p>Please click the link below to verify your email address and complete your registration:</p>
        <p><a href=""{safeUrl}"">{safeUrl}</a></p>
        <p>If you did not register on etfSA, please ignore this email.</p>
        <p>Kind regards,<br/>The etfSA Team</p>
      </body>
      </html>";

    return QueueEmailAsync(toEmail, "etfSA - Email Verification", body);
  }

  public Task SendForgotPasswordEmailAsync(string toEmail, string firstName, string resetUrl)
  {
    var safeName = WebUtility.HtmlEncode(firstName);
    var safeUrl = WebUtility.HtmlEncode(resetUrl);
    var body = $@"
      <html>
      <body>
        <p>Dear {safeName},</p>
        <p>We received a request to reset your password.</p>
        <p>Please click the link below to reset your password:</p>
        <p><a href=""{safeUrl}"">{safeUrl}</a></p>
        <p>If you did not request a password reset, please ignore this email.</p>
        <p>Kind regards,<br/>The etfSA Team</p>
      </body>
      </html>";

    return QueueEmailAsync(toEmail, "etfSA - Password Reset", body);
  }

  public Task SendOtpEmailAsync(string toEmail, string firstName, string otp)
  {
    var safeName = WebUtility.HtmlEncode(firstName);
    var safeOtp = WebUtility.HtmlEncode(otp);
    var body = $@"
      <html>
      <body>
        <p>Dear {safeName},</p>
        <p>Your One-Time Pin (OTP) is: <strong>{safeOtp}</strong></p>
        <p>This OTP is valid for 30 minutes.</p>
        <p>If you did not request this OTP, please ignore this email.</p>
        <p>Kind regards,<br/>The etfSA Team</p>
      </body>
      </html>";

    return QueueEmailAsync(toEmail, "etfSA - One-Time Pin", body);
  }

  public Task SendForgotUsernameEmailAsync(string toEmail, string firstName, string userName)
  {
    var safeName = WebUtility.HtmlEncode(firstName);
    var safeUserName = WebUtility.HtmlEncode(userName);
    var body = $@"
      <html>
      <body>
        <p>Dear {safeName},</p>
        <p>Your username is: <strong>{safeUserName}</strong></p>
        <p>If you did not request this information, please ignore this email.</p>
        <p>Kind regards,<br/>The etfSA Team</p>
      </body>
      </html>";

    return QueueEmailAsync(toEmail, "etfSA - Username Reminder", body);
  }
}
