namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Core.Models.Models;

/// <summary>
/// Represents a log entry recording a field-level change to an investor.
/// </summary>
public class InvestorChangeLog : EtfSAModelBase<InvestorChangeLog>
{
  /// <summary>
  /// Gets or sets the change log ID.
  /// </summary>
  [Key]
  public int ChangeLogId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Display(Name = "Investor")]
  public int? InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the name of the field that was changed.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "Field Changed")]
  public string? FieldChanged { get; set; }

  /// <summary>
  /// Gets or sets the new value of the changed field.
  /// </summary>
  [MaxLength(200)]
  [Display(Name = "New Value")]
  public string? NewValue { get; set; }

  /// <summary>
  /// Gets or sets the user ID of the person who made the change.
  /// </summary>
  [Display(Name = "Changed By User")]
  public int? UserIDChanged { get; set; }

  /// <summary>
  /// Gets or sets when the change was created.
  /// </summary>
  [Column(TypeName = "datetime2")]
  [Display(Name = "Create Date Time")]
  public DateTime? CreateDateTime { get; set; }

  /// <summary>
  /// Gets or sets the user ID of the person who authorised the change.
  /// </summary>
  [Display(Name = "Authorised By User")]
  public int? UserIDAuthorised { get; set; }

  /// <summary>
  /// Gets or sets when the change was authorised.
  /// </summary>
  [Column(TypeName = "datetime2")]
  [Display(Name = "Authorization Date Time")]
  public DateTime? AuthDateTime { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets the user who made the change.
  /// </summary>
  [ForeignKey(nameof(UserIDChanged))]
  public User? ChangedByUser { get; set; }

  /// <summary>
  /// Gets or sets the user who authorised the change.
  /// </summary>
  [ForeignKey(nameof(UserIDAuthorised))]
  public User? AuthorisedByUser { get; set; }
}
