namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a link between two investors.
/// </summary>
public class InvestorLink : EtfSAModelBase<InvestorLink>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor link ID.
  /// </summary>
  [Key]
  public int InvestorLinkId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the linked investor ID.
  /// </summary>
  [Required]
  [Display(Name = "Linked Investor")]
  public int LinkedInvestorId { get; set; }

  /// <summary>
  /// Gets or sets the document ID.
  /// </summary>
  [Display(Name = "Document")]
  public int? DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the capacity in which the linked investor is associated.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Capacity")]
  public string? Capacity { get; set; }

  /// <summary>
  /// Gets or sets the date the link was created.
  /// </summary>
  [Required]
  [Column(TypeName = "datetime2")]
  [Display(Name = "Created Date")]
  public DateTime CreatedDate { get; set; }

  /// <summary>
  /// Gets or sets the date the link became inactive.
  /// </summary>
  [Column(TypeName = "datetime2")]
  [Display(Name = "Inactive Date")]
  public DateTime? InactiveDate { get; set; }

  /// <summary>
  /// Gets or sets whether the linked investor is an authorised person.
  /// </summary>
  [Required]
  [Display(Name = "Is Authorised Person")]
  public bool IsAuthorisedPerson { get; set; }

  /// <summary>
  /// Gets or sets whether the linked investor is a member.
  /// </summary>
  [Required]
  [Display(Name = "Is Member")]
  public bool IsMember { get; set; }

  /// <summary>
  /// Gets or sets whether the linked investor is a controlling member.
  /// </summary>
  [Required]
  [Display(Name = "Is Controlling Member")]
  public bool IsControllingMember { get; set; }

  /// <summary>
  /// Gets or sets the ownership percentage.
  /// </summary>
  [Display(Name = "Ownership Percentage")]
  [Column(TypeName = "decimal(5,2)")]
  public decimal? OwnershipPercentage { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets the linked investor.
  /// </summary>
  [ForeignKey(nameof(LinkedInvestorId))]
  public Investor? LinkedInvestor { get; set; }

  /// <summary>
  /// Gets or sets the user who last modified this record.
  /// </summary>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was last modified.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
