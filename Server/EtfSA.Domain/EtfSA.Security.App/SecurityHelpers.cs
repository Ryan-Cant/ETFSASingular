namespace EtfSA.Security.App;

using System;
using System.Linq;
using System.Security.Cryptography;

/// <summary>
/// Shared internal helpers for the Security domain.
/// </summary>
internal static class SecurityHelpers
{
  /// <summary>
  /// Generates a cryptographically random 4-digit OTP.
  /// </summary>
  internal static string GenerateOtp()
  {
    return RandomNumberGenerator.GetInt32(1000, 10000).ToString();
  }

  /// <summary>
  /// Validates a password against the application password policy.
  /// Returns an error message if invalid, or <c>null</c> if valid.
  /// </summary>
  internal static string? ValidatePasswordPolicy(string password)
  {
    if (password.Length < 8)
      return "Password must be at least 8 characters long.";
    if (password.Length > 128)
      return "Password must not exceed 128 characters.";
    if (!password.Any(char.IsUpper))
      return "Password must contain at least one uppercase letter.";
    if (!password.Any(char.IsLower))
      return "Password must contain at least one lowercase letter.";
    if (!password.Any(char.IsDigit))
      return "Password must contain at least one digit.";

    return null;
  }
}
