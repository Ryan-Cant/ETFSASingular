namespace EtfSA.Core.Models.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a scheduled background service program.
/// </summary>
public class ServerProgram : EtfSAModelBase<ServerProgram>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the server program ID (manually assigned).
  /// </summary>
  [Key]
  [DatabaseGenerated(DatabaseGeneratedOption.None)]
  public int ServerProgramId { get; set; }

  /// <summary>
  /// Gets or sets the program name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Program Name")]
  public required string ServerProgramName { get; set; }

  /// <summary>
  /// Gets or sets additional information about the program.
  /// </summary>
  [MaxLength(500)]
  public string? Info { get; set; }

  /// <summary>
  /// Gets or sets whether the program is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool ActiveInd { get; set; } = true;

  /// <summary>
  /// Gets or sets the execution interval in milliseconds.
  /// </summary>
  [Display(Name = "Interval (ms)")]
  public int IntervalMs { get; set; } = 60000;

  /// <summary>
  /// Gets or sets the jobs associated with this program.
  /// </summary>
  [JsonIgnore]
  public ICollection<ServerProgramJob> ServerProgramJobs { get; set; } = [];

  /// <inheritdoc/>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
