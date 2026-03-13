namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a politically exposed person (PEP) sensitivity record for an investor.
/// </summary>
public class PoliticalSensitivity : EtfSAModelBase<PoliticalSensitivity>, IAuditTrailEntity
{
  /// <summary>
  /// Gets or sets the political sensitivity ID.
  /// </summary>
  [Key]
  public int PoliticalSensitivityId { get; set; }

  /// <summary>
  /// Gets or sets the investor ID.
  /// </summary>
  [Required]
  [Display(Name = "Investor")]
  public int InvestorId { get; set; }

  /// <summary>
  /// Gets or sets the investor.
  /// </summary>
  [ForeignKey(nameof(InvestorId))]
  [JsonIgnore]
  public Investor? Investor { get; set; }

  /// <summary>
  /// Gets or sets whether the investor is associated with a politically exposed person.
  /// </summary>
  [Display(Name = "Associated")]
  public bool AssociatedInd { get; set; }

  /// <summary>
  /// Gets or sets the jurisdiction of political exposure.
  /// </summary>
  [MaxLength(50)]
  public string? Jurisdiction { get; set; }

  /// <summary>
  /// Gets or sets the duration of political exposure.
  /// </summary>
  [MaxLength(50)]
  public string? Duration { get; set; }

  /// <summary>
  /// Gets or sets the year of political exposure.
  /// </summary>
  [MaxLength(4)]
  public string? Year { get; set; }

  /// <summary>
  /// Gets or sets the political position held.
  /// </summary>
  [MaxLength(50)]
  public string? Position { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  public int CreatedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime CreatedOn { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
