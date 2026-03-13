namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Represents a document associated with an investor's bank detail.
/// </summary>
public class InvestorBankDetailDocument : EtfSAModelBase<InvestorBankDetailDocument>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the investor bank detail document ID.
  /// </summary>
  [Key]
  public int InvestorBankDetailDocumentId { get; set; }

  /// <summary>
  /// Gets or sets the investor bank detail ID.
  /// </summary>
  [Required]
  [Display(Name = "Bank Detail")]
  public int InvestorBankDetailId { get; set; }

  /// <summary>
  /// Gets or sets the investor bank detail.
  /// </summary>
  [ForeignKey(nameof(InvestorBankDetailId))]
  [JsonIgnore]
  public InvestorBankDetail? InvestorBankDetail { get; set; }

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
