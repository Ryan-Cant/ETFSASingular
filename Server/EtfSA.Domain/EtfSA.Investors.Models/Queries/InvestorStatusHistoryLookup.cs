namespace EtfSA.Investors.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Lookup DTO for InvestorStatusHistory entity.
/// </summary>
public class InvestorStatusHistoryLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorStatusHistoryLookup"/> class.
  /// </summary>
  public InvestorStatusHistoryLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorStatusHistoryLookup"/> class from an InvestorStatusHistory entity.
  /// </summary>
  /// <param name="statusHistory">The status history entity.</param>
  public InvestorStatusHistoryLookup(InvestorStatusHistory statusHistory)
  {
    InvestorStatusHistoryId = statusHistory.InvestorStatusHistoryId;
    InvestorId = statusHistory.InvestorId;
    InvestorStatusName = statusHistory.InvestorStatus?.InvestorStatusName ?? string.Empty;
    CreatedDate = statusHistory.CreatedDate;
  }

  /// <summary>
  /// Gets or sets the investor status history ID.
  /// </summary>
  public int InvestorStatusHistoryId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor status name.
  /// </summary>
  [Display(Name = "Status")]
  public string InvestorStatusName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the created date.
  /// </summary>
  [Display(Name = "Created Date")]
  public DateTime CreatedDate { get; set; }
}
