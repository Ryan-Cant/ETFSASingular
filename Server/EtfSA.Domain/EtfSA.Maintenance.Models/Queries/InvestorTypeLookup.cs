namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InvestorType entity.
/// </summary>
public class InvestorTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorTypeLookup"/> class.
  /// </summary>
  public InvestorTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestorTypeLookup"/> class.
  /// </summary>
  /// <param name="entity">The investor type entity.</param>
  public InvestorTypeLookup(InvestorType entity)
  {
    InvestorTypeId = entity.InvestorTypeId;
    InvestorTypeName = entity.InvestorTypeName;
    WorkflowId = entity.WorkflowId;
  }

  /// <summary>
  /// Gets or sets the investor type ID.
  /// </summary>
  public int InvestorTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investor type name.
  /// </summary>
  [Display(Name = "Investor Type")]
  public string InvestorTypeName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the workflow ID.
  /// </summary>
  public int? WorkflowId { get; set; }
}
