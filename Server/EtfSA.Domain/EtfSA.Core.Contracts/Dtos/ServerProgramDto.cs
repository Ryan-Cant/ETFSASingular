namespace EtfSA.Core.Contracts.Dtos;

using System;

/// <summary>
/// Data transfer object for a server program.
/// </summary>
public class ServerProgramDto
{
  /// <summary>Gets or sets the server program ID.</summary>
  public int ServerProgramId { get; set; }

  /// <summary>Gets or sets the program name.</summary>
  public string ProgramName { get; set; } = string.Empty;

  /// <summary>Gets or sets additional information about the program.</summary>
  public string? Info { get; set; }

  /// <summary>Gets or sets the execution interval in milliseconds.</summary>
  public int IntervalMs { get; set; }

  /// <summary>Gets or sets whether the program is active.</summary>
  public bool ActiveInd { get; set; }

  /// <summary>Gets or sets the date and time of the most recent run, or <c>null</c> if never run.</summary>
  public DateTime? LastRunDate { get; set; }

  /// <summary>Gets or sets the projected next run date based on the last run and interval, or <c>null</c> if never run or inactive.</summary>
  public DateTime? NextRunDate { get; set; }
}
