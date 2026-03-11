namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InvestableType entity.
/// </summary>
public class InvestableTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InvestableTypeLookup"/> class.
  /// </summary>
  public InvestableTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InvestableTypeLookup"/> class.
  /// </summary>
  /// <param name="investableType">The investable type entity.</param>
  public InvestableTypeLookup(InvestableType investableType)
  {
    InvestableTypeId = investableType.InvestableTypeId;
    InvestableTypeName = investableType.InvestableTypeName;
  }

  /// <summary>
  /// Gets or sets the investable type ID.
  /// </summary>
  public int InvestableTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investable type name.
  /// </summary>
  [Display(Name = "Investable Type")]
  public string InvestableTypeName { get; set; } = string.Empty;
}
