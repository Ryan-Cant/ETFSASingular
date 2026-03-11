namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for BankAccountType entity.
/// </summary>
public class BankAccountTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="BankAccountTypeLookup"/> class.
  /// </summary>
  public BankAccountTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="BankAccountTypeLookup"/> class.
  /// </summary>
  /// <param name="bankAccountType">The bank account type entity.</param>
  public BankAccountTypeLookup(BankAccountType bankAccountType)
  {
    BankAccountTypeId = bankAccountType.BankAccountTypeId;
    BankAccountTypeName = bankAccountType.BankAccountTypeName;
  }

  /// <summary>
  /// Gets or sets the bank account type ID.
  /// </summary>
  public int BankAccountTypeId { get; set; }

  /// <summary>
  /// Gets or sets the bank account type name.
  /// </summary>
  [Display(Name = "Account Type")]
  public string BankAccountTypeName { get; set; } = string.Empty;
}
