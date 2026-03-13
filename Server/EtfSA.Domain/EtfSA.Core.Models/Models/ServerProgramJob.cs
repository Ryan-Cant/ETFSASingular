namespace EtfSA.Core.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a named job within a server program, tracking its last execution time.
/// </summary>
[Index(nameof(ServerProgramId), nameof(JobName), IsUnique = true)]
public class ServerProgramJob : EtfSAModelBase<ServerProgramJob>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the server program job ID.
  /// </summary>
  [Key]
  public int ServerProgramJobId { get; set; }

  /// <summary>
  /// Gets or sets the server program ID.
  /// </summary>
  [Required]
  [Display(Name = "Server Program")]
  public int ServerProgramId { get; set; }

  /// <summary>
  /// Gets or sets the server program.
  /// </summary>
  [ForeignKey(nameof(ServerProgramId))]
  [JsonIgnore]
  public ServerProgram? ServerProgram { get; set; }

  /// <summary>
  /// Gets or sets the job name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Job Name")]
  public required string JobName { get; set; }

  /// <summary>
  /// Gets or sets the date and time when the job was last run.
  /// </summary>
  [Display(Name = "Last Run Date")]
  [Column(TypeName = "datetime2")]
  public DateTime LastRunDate { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
