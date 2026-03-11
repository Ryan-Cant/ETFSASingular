namespace EtfSA.Integrations.Models.Queries;

using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Lookup DTO for GlobalApiLog entity.
/// </summary>
public class GlobalApiLogLookup
{
  /// <summary>
  /// Gets or sets the Global API log ID.
  /// </summary>
  public int GlobalApiLogId { get; set; }

  /// <summary>
  /// Gets or sets the API endpoint address called.
  /// </summary>
  public string? Address { get; set; }

  /// <summary>
  /// Gets or sets the JSON payload sent to the API.
  /// </summary>
  [Display(Name = "Input JSON")]
  public string? InputJson { get; set; }

  /// <summary>
  /// Gets or sets the JSON response received from the API.
  /// </summary>
  [Display(Name = "Output JSON")]
  public string? OutputJson { get; set; }

  /// <summary>
  /// Gets or sets the ID of the user who triggered this API call.
  /// </summary>
  [Display(Name = "Created By")]
  public int? CreatedBy { get; set; }

  /// <summary>
  /// Gets or sets when this log entry was created.
  /// </summary>
  [Display(Name = "Created")]
  public DateTime CreatedDateTime { get; set; }
}
