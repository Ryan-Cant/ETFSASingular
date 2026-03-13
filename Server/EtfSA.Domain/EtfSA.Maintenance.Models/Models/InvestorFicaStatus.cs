namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents an investor FICA status (Identity, Address, or Bank Details verification status).
/// </summary>
[Index(nameof(InvestorFicaStatusName), IsUnique = true)]
public class InvestorFicaStatus : EtfSAModelBase<InvestorFicaStatus>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor FICA status ID.
  /// </summary>
  [Key]
  public int InvestorFicaStatusId { get; set; }

  /// <summary>
  /// Gets or sets the investor FICA status name.
  /// </summary>
  [Required]
  [MaxLength(50)]
  [Display(Name = "FICA Status")]
  public required string InvestorFicaStatusName { get; set; }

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
