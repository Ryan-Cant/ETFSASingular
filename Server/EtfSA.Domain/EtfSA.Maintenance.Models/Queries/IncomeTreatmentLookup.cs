namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for IncomeTreatment entity.
/// </summary>
public class IncomeTreatmentLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="IncomeTreatmentLookup"/> class.
  /// </summary>
  public IncomeTreatmentLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="IncomeTreatmentLookup"/> class.
  /// </summary>
  /// <param name="incomeTreatment">The income treatment entity.</param>
  public IncomeTreatmentLookup(IncomeTreatment incomeTreatment)
  {
    IncomeTreatmentId = incomeTreatment.IncomeTreatmentId;
    IncomeTreatmentName = incomeTreatment.IncomeTreatmentName;
  }

  /// <summary>
  /// Gets or sets the income treatment ID.
  /// </summary>
  public int IncomeTreatmentId { get; set; }

  /// <summary>
  /// Gets or sets the income treatment name.
  /// </summary>
  [Display(Name = "Income Treatment")]
  public string IncomeTreatmentName { get; set; } = string.Empty;
}
