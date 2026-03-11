namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for CallType entity.
/// </summary>
public class CallTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CallTypeLookup"/> class.
  /// </summary>
  public CallTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CallTypeLookup"/> class.
  /// </summary>
  /// <param name="entity">The call type entity.</param>
  public CallTypeLookup(CallType entity)
  {
    CallTypeId = entity.CallTypeId;
    CallTypeName = entity.CallTypeName;
  }

  /// <summary>
  /// Gets or sets the call type ID.
  /// </summary>
  public int CallTypeId { get; set; }

  /// <summary>
  /// Gets or sets the call type name.
  /// </summary>
  [Display(Name = "Call Type")]
  public string CallTypeName { get; set; } = string.Empty;
}
