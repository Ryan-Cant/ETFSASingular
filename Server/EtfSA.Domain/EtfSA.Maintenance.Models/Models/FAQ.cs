namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a frequently asked question.
/// </summary>
public class FAQ : EtfSAModelBase<FAQ>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the FAQ ID.
  /// </summary>
  [Key]
  public int FaqId { get; set; }

  /// <summary>
  /// Gets or sets the question.
  /// </summary>
  [Required]
  [MaxLength(500)]
  [Display(Name = "Question")]
  public required string Question { get; set; }

  /// <summary>
  /// Gets or sets the answer.
  /// </summary>
  [Required]
  [MaxLength(2000)]
  [Display(Name = "Answer")]
  public required string Answer { get; set; }

  /// <summary>
  /// Gets or sets the display order.
  /// </summary>
  [Display(Name = "Display Order")]
  public int DisplayOrder { get; set; }

  /// <summary>
  /// Gets or sets whether this FAQ is active.
  /// </summary>
  [Display(Name = "Active")]
  public bool IsActive { get; set; } = true;

  /// <summary>
  /// Gets or sets the user who last modified this record.
  /// </summary>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <summary>
  /// Gets or sets when this record was last modified.
  /// </summary>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
