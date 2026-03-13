namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a language.
/// </summary>
[Index(nameof(LanguageName), IsUnique = true)]
[Index(nameof(CultureCode), IsUnique = true)]
public class Language : EtfSAModelBase<Language>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the language ID.
  /// </summary>
  [Key]
  public int LanguageId { get; set; }

  /// <summary>
  /// Gets or sets the language name.
  /// </summary>
  [Required]
  [MaxLength(30)]
  [Display(Name = "Language")]
  public required string LanguageName { get; set; }

  /// <summary>
  /// Gets or sets the culture code (e.g., en-ZA).
  /// </summary>
  [Required]
  [MaxLength(5)]
  [Display(Name = "Culture Code")]
  public required string CultureCode { get; set; }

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
