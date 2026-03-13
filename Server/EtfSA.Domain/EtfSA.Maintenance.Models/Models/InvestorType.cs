namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an investor type (e.g., Individual, Trust, Company).
/// </summary>
[Index(nameof(InvestorTypeName), IsUnique = true)]
public class InvestorType : EtfSAModelBase<InvestorType>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor type ID.
  /// </summary>
  [Key]
  public int InvestorTypeId { get; set; }

  /// <summary>
  /// Gets or sets the investor type name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "Investor Type")]
  public required string InvestorTypeName { get; set; }

  /// <summary>
  /// Gets or sets the workflow ID.
  /// </summary>
  [Display(Name = "Workflow")]
  public int? WorkflowId { get; set; }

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
