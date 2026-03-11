namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for Bank entity.
/// </summary>
public class BankLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="BankLookup"/> class.
  /// </summary>
  public BankLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="BankLookup"/> class from a Bank entity.
  /// </summary>
  /// <param name="bank">The bank entity.</param>
  public BankLookup(Bank bank)
  {
    BankId = bank.BankId;
    BankName = bank.BankName;
    DefaultBranchCode = bank.DefaultBranchCode;
  }

  /// <summary>
  /// Gets or sets the bank ID.
  /// </summary>
  public int BankId { get; set; }

  /// <summary>
  /// Gets or sets the bank name.
  /// </summary>
  [Display(Name = "Bank Name")]
  public string BankName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the default branch code.
  /// </summary>
  [Display(Name = "Branch Code")]
  public string DefaultBranchCode { get; set; } = string.Empty;
}
