namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Represents a historical record of an investor's status changes.
/// </summary>
public class InvestorStatusHistory : EtfSAModelBase<InvestorStatusHistory>
{
  /// <summary>
  /// Gets or sets the investor status history ID.
  /// </summary>
  [Key]
  public int InvestorStatusHistoryId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor status ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor Status")]
  public int InvestorStatusId { get; set; }

  /// <summary>
  /// Gets or sets the date the status was created.
  /// </summary>
  [Required]
  [Column(TypeName = "datetime2")]
  [Display(Name = "Created Date")]
  public DateTime CreatedDate { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets the investor status.
  /// </summary>
  [ForeignKey(nameof(InvestorStatusId))]
  public InvestorStatus? InvestorStatus { get; set; }
}
