namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for AllowedCommunicationPreferenceType entity.
/// </summary>
public class AllowedCommunicationPreferenceTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="AllowedCommunicationPreferenceTypeLookup"/> class.
  /// </summary>
  public AllowedCommunicationPreferenceTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="AllowedCommunicationPreferenceTypeLookup"/> class.
  /// </summary>
  /// <param name="entity">The allowed communication preference type entity.</param>
  public AllowedCommunicationPreferenceTypeLookup(AllowedCommunicationPreferenceType entity)
  {
    AllowedCommunicationPreferenceTypeId = entity.AllowedCommunicationPreferenceTypeId;
    CommunicationTypeId = entity.CommunicationTypeId;
    CommunicationPreferenceTypeId = entity.CommunicationPreferenceTypeId;
    CommunicationTypeName = entity.CommunicationType?.CommunicationTypeName;
    CommunicationPreferenceTypeName = entity.CommunicationPreferenceType?.CommunicationPreferenceTypeName;
  }

  /// <summary>
  /// Gets or sets the ID.
  /// </summary>
  public int AllowedCommunicationPreferenceTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication type ID.
  /// </summary>
  public int? CommunicationTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication preference type ID.
  /// </summary>
  public int? CommunicationPreferenceTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication type name.
  /// </summary>
  [Display(Name = "Communication Type")]
  public string? CommunicationTypeName { get; set; }

  /// <summary>
  /// Gets or sets the communication preference type name.
  /// </summary>
  [Display(Name = "Preference Type")]
  public string? CommunicationPreferenceTypeName { get; set; }
}
