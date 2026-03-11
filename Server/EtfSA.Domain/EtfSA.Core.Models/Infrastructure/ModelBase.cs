namespace EtfSA.Core.Models.Infrastructure;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text.Json.Serialization;

/// <summary>
/// Base class for all domain entities.
/// </summary>
/// <typeparam name="T">The type of the entity.</typeparam>
public abstract class ModelBase<T> : ITrackable where T : ModelBase<T>
{
  /// <summary>
  /// Gets or sets the unique identifier for this entity.
  /// </summary>
  [JsonIgnore]
  [NotMapped]
  public Guid RecordUid { get; set; } = Guid.NewGuid();

  /// <summary>
  /// Gets or sets the tracking state for change tracking.
  /// </summary>
  [NotMapped]
  public TrackingState TrackingState { get; set; } = TrackingState.Unchanged;

  /// <summary>
  /// Gets or sets the concurrency stamp for optimistic concurrency control.
  /// </summary>
  [Timestamp]
  [JsonIgnore]
  public byte[]? ConcurrencyStamp { get; set; }

  /// <summary>
  /// Validates the entity using data annotations.
  /// </summary>
  /// <returns>A collection of validation results.</returns>
  public virtual IEnumerable<ValidationResult> Validate()
  {
    var context = new ValidationContext(this);
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(this, context, results, validateAllProperties: true);
    return results;
  }

  /// <summary>
  /// Checks if the entity is valid according to data annotations.
  /// </summary>
  public bool IsValid => !Validate().Any();

  /// <summary>
  /// Override to add custom business rules.
  /// </summary>
  protected virtual void AddBusinessRules()
  {
  }
}
