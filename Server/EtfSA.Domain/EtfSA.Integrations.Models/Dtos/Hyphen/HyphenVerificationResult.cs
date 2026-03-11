namespace EtfSA.Integrations.Models.Dtos.Hyphen;

/// <summary>
/// Result data returned from a Hyphen bank account verification request or query.
/// </summary>
public class HyphenVerificationResult
{
  /// <summary>Gets or sets a value indicating whether the Hyphen API call succeeded.</summary>
  public bool Success { get; set; }

  /// <summary>Gets or sets a value indicating whether the bank account exists.</summary>
  public bool? AccountExists { get; set; }

  /// <summary>Gets or sets a value indicating whether the account ID matched.</summary>
  public bool? AccountIdMatch { get; set; }

  /// <summary>Gets or sets a value indicating whether the initials matched.</summary>
  public bool? InitialsMatch { get; set; }

  /// <summary>Gets or sets a value indicating whether the surname matched.</summary>
  public bool? SurnameNameMatch { get; set; }

  /// <summary>Gets or sets a value indicating whether the account is open.</summary>
  public bool? AccountOpen { get; set; }

  /// <summary>Gets or sets a value indicating whether the account accepts credits.</summary>
  public bool? AccountAcceptsCredits { get; set; }

  /// <summary>Gets or sets a value indicating whether the account accepts debits.</summary>
  public bool? AccountAcceptsDebits { get; set; }

  /// <summary>Gets or sets a value indicating whether the account has been open for more than three months.</summary>
  public bool? AccountOpenGreaterThreeMonths { get; set; }

  /// <summary>Gets or sets a value indicating whether the supplied phone number is valid.</summary>
  public bool? PhoneValid { get; set; }

  /// <summary>Gets or sets a value indicating whether the supplied email address is valid.</summary>
  public bool? EmailValid { get; set; }

  /// <summary>Gets or sets the Hyphen transaction reference for this verification.</summary>
  public string TransactionReference { get; set; } = string.Empty;

  /// <summary>Gets or sets the Hyphen result/message code.</summary>
  public string MessageCode { get; set; } = string.Empty;

  /// <summary>Gets or sets the human-readable message description from Hyphen.</summary>
  public string MessageDescription { get; set; } = string.Empty;
}
