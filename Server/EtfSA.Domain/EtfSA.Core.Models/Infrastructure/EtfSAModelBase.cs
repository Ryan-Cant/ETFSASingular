namespace EtfSA.Core.Models.Infrastructure;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Neo.Model;

/// <summary>
/// Project-specific base class for all domain entities.
/// Extends Neo's ModelBase with RecordUid and ConcurrencyStamp.
/// </summary>
/// <typeparam name="T">The type of the entity.</typeparam>
public abstract class EtfSAModelBase<T> : ModelBase<T> where T : EtfSAModelBase<T>
{
  /// <summary>
  /// Gets or sets the unique identifier for this entity.
  /// </summary>
  [JsonIgnore]
  [NotMapped]
  public Guid RecordUid { get; set; } = Guid.NewGuid();

  /// <summary>
  /// Gets or sets the concurrency stamp for optimistic concurrency control.
  /// </summary>
  [Timestamp]
  [JsonIgnore]
  public byte[]? ConcurrencyStamp { get; set; }
}
