namespace EtfSA.Investors.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Lookup DTO for InvestorLink entity.
/// </summary>
public class InvestorLinkLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorLinkLookup"/> class.
  /// </summary>
  public InvestorLinkLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorLinkLookup"/> class from an InvestorLink entity.
  /// </summary>
  /// <param name="link">The investor link entity.</param>
  public InvestorLinkLookup(InvestorLink link)
  {
    InvestorLinkId = link.InvestorLinkId;
    InvestorId = link.InvestorId;
    LinkedInvestorId = link.LinkedInvestorId;
    LinkedFirstName = link.LinkedInvestor?.FirstNames ?? string.Empty;
    LinkedSurname = link.LinkedInvestor?.Surname ?? string.Empty;
    LinkedIDNo = link.LinkedInvestor?.IDNumber ?? string.Empty;
    Capacity = link.Capacity;
    CreatedDate = link.CreatedDate;
    InactiveDate = link.InactiveDate;
    IsAuthorisedPerson = link.IsAuthorisedPerson;
    IsMember = link.IsMember;
    IsControllingMember = link.IsControllingMember;
    OwnershipPercentage = link.OwnershipPercentage;
  }

  /// <summary>
  /// Gets or sets the investor link ID.
  /// </summary>
  public int InvestorLinkId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the linked investor ID.
  /// </summary>
  [Display(Name = "Linked Investor")]
  public int LinkedInvestorId { get; set; }

  /// <summary>
  /// Gets or sets the linked investor's first name.
  /// </summary>
  [Display(Name = "First Name")]
  public string LinkedFirstName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the linked investor's surname.
  /// </summary>
  [Display(Name = "Surname")]
  public string LinkedSurname { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the linked investor's ID number.
  /// </summary>
  [Display(Name = "ID Number")]
  public string LinkedIDNo { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the capacity.
  /// </summary>
  [Display(Name = "Capacity")]
  public string? Capacity { get; set; }

  /// <summary>
  /// Gets or sets the created date.
  /// </summary>
  [Display(Name = "Created Date")]
  public DateTime CreatedDate { get; set; }

  /// <summary>
  /// Gets or sets the inactive date.
  /// </summary>
  [Display(Name = "Inactive Date")]
  public DateTime? InactiveDate { get; set; }

  /// <summary>
  /// Gets or sets whether this is an authorised person.
  /// </summary>
  [Display(Name = "Authorised Person")]
  public bool IsAuthorisedPerson { get; set; }

  /// <summary>
  /// Gets or sets whether this is a member.
  /// </summary>
  [Display(Name = "Member")]
  public bool IsMember { get; set; }

  /// <summary>
  /// Gets or sets whether this is a controlling member.
  /// </summary>
  [Display(Name = "Controlling Member")]
  public bool IsControllingMember { get; set; }

  /// <summary>
  /// Gets or sets the ownership percentage.
  /// </summary>
  [Display(Name = "Ownership %")]
  public decimal? OwnershipPercentage { get; set; }
}
