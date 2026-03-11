namespace EtfSA.Core.Models.Dtos;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request model for updating a server program's schedule settings.
/// </summary>
public class UpdateServerProgramRequest
{
  /// <summary>Gets or sets the execution interval in milliseconds.</summary>
  [Range(0, int.MaxValue)]
  public int IntervalMs { get; set; }

  /// <summary>Gets or sets whether the program is active.</summary>
  public bool ActiveInd { get; set; }

  /// <summary>Gets or sets additional information about the program.</summary>
  [MaxLength(500)]
  public string? Info { get; set; }
}
