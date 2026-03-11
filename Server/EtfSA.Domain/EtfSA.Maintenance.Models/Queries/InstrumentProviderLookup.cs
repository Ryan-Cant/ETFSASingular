namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for InstrumentProvider entity.
/// </summary>
public class InstrumentProviderLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentProviderLookup"/> class.
  /// </summary>
  public InstrumentProviderLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="InstrumentProviderLookup"/> class.
  /// </summary>
  /// <param name="provider">The instrument provider entity.</param>
  public InstrumentProviderLookup(InstrumentProvider provider)
  {
    InstrumentProviderId = provider.InstrumentProviderId;
    InstrumentProviderName = provider.InstrumentProviderName;
    IsActive = provider.IsActive;
  }

  /// <summary>
  /// Gets or sets the instrument provider ID.
  /// </summary>
  public int InstrumentProviderId { get; set; }

  /// <summary>
  /// Gets or sets the instrument provider name.
  /// </summary>
  [Display(Name = "Provider Name")]
  public string InstrumentProviderName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets whether this provider is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; }
}
