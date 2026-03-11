namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for BankBranch entity.
/// </summary>
public class BankBranchLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="BankBranchLookup"/> class.
  /// </summary>
  public BankBranchLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="BankBranchLookup"/> class.
  /// </summary>
  /// <param name="entity">The bank branch entity.</param>
  public BankBranchLookup(BankBranch entity)
  {
    BankBranchId = entity.BankBranchId;
    BankId = entity.BankId;
    BranchCode = entity.BranchCode;
    BranchName = entity.BranchName;
    BankName = entity.Bank?.BankName;
  }

  /// <summary>
  /// Gets or sets the bank branch ID.
  /// </summary>
  public int BankBranchId { get; set; }

  /// <summary>
  /// Gets or sets the bank ID.
  /// </summary>
  public int BankId { get; set; }

  /// <summary>
  /// Gets or sets the branch code.
  /// </summary>
  [Display(Name = "Branch Code")]
  public string BranchCode { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the branch name.
  /// </summary>
  [Display(Name = "Branch Name")]
  public string? BranchName { get; set; }

  /// <summary>
  /// Gets or sets the bank name.
  /// </summary>
  [Display(Name = "Bank")]
  public string? BankName { get; set; }
}
