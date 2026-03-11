namespace EtfSA.Integrations.Models.Dtos.Hyphen;

/// <summary>
/// Request data for a Hyphen bank account verification submission.
/// </summary>
public class HyphenVerificationRequest
{
  /// <summary>Gets or sets the bank account number to verify.</summary>
  public string AccountNumber { get; set; } = string.Empty;

  /// <summary>Gets or sets the bank branch code.</summary>
  public string BranchCode { get; set; } = string.Empty;

  /// <summary>Gets or sets the account holder's ID number.</summary>
  public string IdNumber { get; set; } = string.Empty;

  /// <summary>Gets or sets the account holder's initials.</summary>
  public string Initials { get; set; } = string.Empty;

  /// <summary>Gets or sets the account holder's last name.</summary>
  public string LastName { get; set; } = string.Empty;

  /// <summary>Gets or sets the account holder's phone number.</summary>
  public string PhoneNumber { get; set; } = string.Empty;

  /// <summary>Gets or sets the account holder's email address.</summary>
  public string EmailAddress { get; set; } = string.Empty;

  /// <summary>Gets or sets a caller-supplied reference for this verification request.</summary>
  public string UserReference { get; set; } = string.Empty;
}
