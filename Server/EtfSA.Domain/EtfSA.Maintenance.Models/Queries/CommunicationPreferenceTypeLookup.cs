namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for CommunicationPreferenceType entity.
/// </summary>
public class CommunicationPreferenceTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CommunicationPreferenceTypeLookup"/> class.
  /// </summary>
  public CommunicationPreferenceTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CommunicationPreferenceTypeLookup"/> class.
  /// </summary>
  /// <param name="entity">The communication preference type entity.</param>
  public CommunicationPreferenceTypeLookup(CommunicationPreferenceType entity)
  {
    CommunicationPreferenceTypeId = entity.CommunicationPreferenceTypeId;
    CommunicationPreferenceTypeName = entity.CommunicationPreferenceTypeName;
  }

  /// <summary>
  /// Gets or sets the communication preference type ID.
  /// </summary>
  public int CommunicationPreferenceTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication preference type name.
  /// </summary>
  [Display(Name = "Preference Type")]
  public string CommunicationPreferenceTypeName { get; set; } = string.Empty;
}
