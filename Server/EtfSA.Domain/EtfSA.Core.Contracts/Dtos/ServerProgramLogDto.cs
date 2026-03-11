namespace EtfSA.Core.Contracts.Dtos;

using System;

/// <summary>
/// Data transfer object for a server program log entry.
/// </summary>
public class ServerProgramLogDto
{
  /// <summary>Gets or sets the log entry ID.</summary>
  public int ServerProgramLogId { get; set; }

  /// <summary>Gets or sets the server program ID.</summary>
  public int ServerProgramId { get; set; }

  /// <summary>Gets or sets the log message.</summary>
  public string Message { get; set; } = string.Empty;

  /// <summary>Gets or sets the date and time of the log entry.</summary>
  public DateTime RunDate { get; set; }
}
