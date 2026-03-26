namespace EtfSA.Integrations.Models.Dtos.Hyphen;

/// <summary>
/// Request data for a Hyphen bank account verification submission.
/// </summary>
public class HyphenVerificationRequest
{
  /// <summary>Gets or sets the bank account number to verify.</summary>
  public required string AccountNumber { get; set; }

  /// <summary>Gets or sets the bank branch code.</summary>
  public required string BranchCode { get; set; }

  /// <summary>Gets or sets the account holder's ID number.</summary>
  public required string IdNumber { get; set; }

  /// <summary>Gets or sets the account holder's initials.</summary>
  public required string Initials { get; set; }

  /// <summary>Gets or sets the account holder's last name.</summary>
  public required string LastName { get; set; }

  /// <summary>Gets or sets the account holder's phone number.</summary>
  public required string PhoneNumber { get; set; }

  /// <summary>Gets or sets the account holder's email address.</summary>
  public required string EmailAddress { get; set; }

  /// <summary>Gets or sets a caller-supplied reference for this verification request.</summary>
  public required string UserReference { get; set; }
}
