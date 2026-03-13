namespace EtfSA.Integrations.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Represents a log entry for an outbound TAU Global API call.
/// </summary>
public class GlobalApiLog : EtfSAModelBase<GlobalApiLog>
{
  /// <summary>
  /// Gets or sets the Global API log ID.
  /// </summary>
  [Key]
  public int GlobalApiLogId { get; set; }

  /// <summary>
  /// Gets or sets the API endpoint address called.
  /// </summary>
  [MaxLength(500)]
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
  [Column(TypeName = "datetime2")]
  public DateTime CreatedDateTime { get; set; }
}
