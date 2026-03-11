namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for CommunicationType entity.
/// </summary>
public class CommunicationTypeLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CommunicationTypeLookup"/> class.
  /// </summary>
  public CommunicationTypeLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CommunicationTypeLookup"/> class.
  /// </summary>
  /// <param name="communicationType">The communication type entity.</param>
  public CommunicationTypeLookup(CommunicationType communicationType)
  {
    CommunicationTypeId = communicationType.CommunicationTypeId;
    CommunicationTypeName = communicationType.CommunicationTypeName;
  }

  /// <summary>
  /// Gets or sets the communication type ID.
  /// </summary>
  public int CommunicationTypeId { get; set; }

  /// <summary>
  /// Gets or sets the communication type name.
  /// </summary>
  [Display(Name = "Communication Type")]
  public string CommunicationTypeName { get; set; } = string.Empty;
}
