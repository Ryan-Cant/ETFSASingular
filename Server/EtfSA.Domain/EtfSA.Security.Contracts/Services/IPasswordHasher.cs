namespace EtfSA.Security.Contracts.Services;

/// <summary>
/// Service for hashing and verifying user passwords.
/// </summary>
public interface IPasswordHasher
{
  /// <summary>
  /// Hashes a password using PBKDF2-HMAC-SHA256 with a random salt.
  /// </summary>
  (byte[] Hash, byte[] Salt) HashPassword(string password);

  /// <summary>
  /// Verifies a password against a stored PBKDF2 hash and salt.
  /// Uses a constant-time comparison to prevent timing attacks.
  /// </summary>
  bool VerifyPbkdf2(string password, byte[] hash, byte[] salt);

  /// <summary>
  /// Verifies a password against a legacy SHA-1 hash.
  /// <para>
  /// This method is intentionally retained for backward-compatible verification during migration
  /// from the old authentication system. It should not be used for new passwords.
  /// Once all users have logged in and had their passwords transparently re-hashed with PBKDF2,
  /// this method and its callers can be removed.
  /// </para>
  /// </summary>
  bool VerifySha1Legacy(string password, byte[] hash);
}
