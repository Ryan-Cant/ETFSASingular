namespace EtfSA.Investors.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Lookup DTO for Investor entity.
/// </summary>
public class InvestorLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorLookup"/> class.
  /// </summary>
  public InvestorLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorLookup"/> class from an Investor entity.
  /// </summary>
  /// <param name="investor">The investor entity.</param>
  public InvestorLookup(Investor investor)
  {
    InvestorId = investor.InvestorId;
    FirstNames = investor.FirstNames;
    Surname = investor.Surname;
    FullName = investor.FullName;
    IDNumber = investor.IDNumber;
    EmailAddress = investor.EmailAddress;
    CellphoneNo = investor.CellphoneNo;
    InvestorTypeName = investor.InvestorType?.InvestorTypeName ?? string.Empty;
    InvestorStatusName = investor.InvestorStatus?.InvestorStatusName ?? string.Empty;
  }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the first names.
  /// </summary>
  [Display(Name = "First Names")]
  public string FirstNames { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the surname.
  /// </summary>
  public string Surname { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the full name.
  /// </summary>
  [Display(Name = "Full Name")]
  public string FullName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the ID number.
  /// </summary>
  [Display(Name = "ID Number")]
  public string? IDNumber { get; set; }

  /// <summary>
  /// Gets or sets the email address.
  /// </summary>
  [Display(Name = "Email")]
  public string? EmailAddress { get; set; }

  /// <summary>
  /// Gets or sets the cellphone number.
  /// </summary>
  [Display(Name = "Cellphone")]
  public string? CellphoneNo { get; set; }

  /// <summary>
  /// Gets or sets the investor type name.
  /// </summary>
  [Display(Name = "Investor Type")]
  public string InvestorTypeName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the investor status name.
  /// </summary>
  [Display(Name = "Status")]
  public string InvestorStatusName { get; set; } = string.Empty;
}
