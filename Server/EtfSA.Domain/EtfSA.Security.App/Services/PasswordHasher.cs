namespace EtfSA.Security.App.Services;

using System;
using System.Security.Cryptography;
using System.Text;
using EtfSA.Security.Contracts.Services;

/// <summary>
/// PBKDF2-SHA256 password hasher with SHA-1 legacy verification support.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
  private const int SaltSize = 16;
  private const int HashSize = 32;
  private const int Iterations = 100_000;

  public (byte[] Hash, byte[] Salt) HashPassword(string password)
  {
    var salt = RandomNumberGenerator.GetBytes(SaltSize);
    var hash = Rfc2898DeriveBytes.Pbkdf2(
      Encoding.UTF8.GetBytes(password),
      salt,
      Iterations,
      HashAlgorithmName.SHA256,
      HashSize);

    return (hash, salt);
  }

  public bool VerifyPbkdf2(string password, byte[] hash, byte[] salt)
  {
    var computedHash = Rfc2898DeriveBytes.Pbkdf2(
      Encoding.UTF8.GetBytes(password),
      salt,
      Iterations,
      HashAlgorithmName.SHA256,
      HashSize);

    return CryptographicOperations.FixedTimeEquals(computedHash, hash);
  }

  public bool VerifySha1Legacy(string password, byte[] hash)
  {
    var passwordBytes = Encoding.Unicode.GetBytes(password);
    var computedHash = SHA1.HashData(passwordBytes);

    return CryptographicOperations.FixedTimeEquals(computedHash, hash);
  }
}
