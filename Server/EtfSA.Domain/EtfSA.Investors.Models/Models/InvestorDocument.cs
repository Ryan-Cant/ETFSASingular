namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Maintenance.Models.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Represents a document associated with an investor.
/// </summary>
[Index(nameof(InvestorId), nameof(DocumentTypeId))]
public class InvestorDocument : EtfSAModelBase<InvestorDocument>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor document ID.
  /// </summary>
  [Key]
  public int InvestorDocumentId { get; set; }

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
  /// Gets or sets the document ID (file reference).
  /// </summary>
  [Display(Name = "Document")]
  public int? DocumentId { get; set; }

  /// <summary>
  /// Gets or sets the document type ID.
  /// </summary>
  [Required]
  [Display(Name = "Document Type")]
  public int DocumentTypeId { get; set; }

  /// <summary>
  /// Gets or sets the document type.
  /// </summary>
  [ForeignKey(nameof(DocumentTypeId))]
  public DocumentType? DocumentType { get; set; }

  /// <summary>
  /// Gets or sets the document name.
  /// </summary>
  [MaxLength(200)]
  [Display(Name = "Document Name")]
  public string? DocumentName { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type ID this document belongs to.
  /// </summary>
  [Display(Name = "Portfolio Type")]
  public int? PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type.
  /// </summary>
  [ForeignKey(nameof(PortfolioTypeId))]
  public PortfolioType? PortfolioType { get; set; }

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
