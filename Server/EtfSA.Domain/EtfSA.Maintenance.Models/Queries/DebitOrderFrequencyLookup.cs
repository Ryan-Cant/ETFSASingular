namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for DebitOrderFrequency entity.
/// </summary>
public class DebitOrderFrequencyLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="DebitOrderFrequencyLookup"/> class.
  /// </summary>
  public DebitOrderFrequencyLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="DebitOrderFrequencyLookup"/> class.
  /// </summary>
  /// <param name="entity">The debit order frequency entity.</param>
  public DebitOrderFrequencyLookup(DebitOrderFrequency entity)
  {
    DebitOrderFrequencyId = entity.DebitOrderFrequencyId;
    DebitOrderFrequencyName = entity.DebitOrderFrequencyName;
  }

  /// <summary>
  /// Gets or sets the debit order frequency ID.
  /// </summary>
  public int DebitOrderFrequencyId { get; set; }

  /// <summary>
  /// Gets or sets the debit order frequency name.
  /// </summary>
  [Display(Name = "Frequency")]
  public string DebitOrderFrequencyName { get; set; } = string.Empty;
}
