namespace EtfSA.Core.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Represents a log entry for a server program execution.
/// </summary>
/// <remarks>
/// This is a lightweight append-only log table. It does not inherit
/// <c>ModelBase&lt;T&gt;</c> as it does not require concurrency control or tracking.
/// </remarks>
[Index(nameof(ServerProgramId))]
[Index(nameof(LogDateTime))]
public class ServerProgramLog
{
  /// <summary>
  /// Gets or sets the server program log ID.
  /// </summary>
  [Key]
  public int ServerProgramLogId { get; set; }

  /// <summary>
  /// Gets or sets the server program ID.
  /// </summary>
  [Required]
  public int ServerProgramId { get; set; }

  /// <summary>
  /// Gets or sets the log message.
  /// </summary>
  [Required]
  [MaxLength(2000)]
  [Display(Name = "Log Message")]
  public required string LogMessage { get; set; }

  /// <summary>
  /// Gets or sets the date and time of the log entry.
  /// </summary>
  [Display(Name = "Log Date Time")]
  [Column(TypeName = "datetime2")]
  public DateTime LogDateTime { get; set; } = DateTime.UtcNow;
}
