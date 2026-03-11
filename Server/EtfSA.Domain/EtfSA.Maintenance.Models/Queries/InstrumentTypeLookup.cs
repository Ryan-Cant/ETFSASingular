namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InstrumentType entity.
/// </summary>
public class InstrumentTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentTypeLookup"/> class.
  /// </summary>
  public InstrumentTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentTypeLookup"/> class.
  /// </summary>
  /// <param name="instrumentType">The instrument type entity.</param>
  public InstrumentTypeLookup(InstrumentType instrumentType)
  {
    InstrumentTypeId = instrumentType.InstrumentTypeId;
    InstrumentTypeName = instrumentType.InstrumentTypeName;
  }

  /// <summary>
  /// Gets or sets the instrument type ID.
  /// </summary>
  public int InstrumentTypeId { get; set; }

  /// <summary>
  /// Gets or sets the instrument type name.
  /// </summary>
  [Display(Name = "Instrument Type")]
  public string InstrumentTypeName { get; set; } = string.Empty;
}
