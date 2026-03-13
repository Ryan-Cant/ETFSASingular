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
/// Represents an investor's portfolio.
/// </summary>
[Index(nameof(InvestorId), nameof(PortfolioTypeId))]
public class Portfolio : EtfSAModelBase<Portfolio>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the portfolio ID.
  /// </summary>
  [Key]
  public int PortfolioId { get; set; }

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
  /// Gets or sets the portfolio type ID.
  /// </summary>
  [Required]
  [Display(Name = "Portfolio Type")]
  public int PortfolioTypeId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio type.
  /// </summary>
  [ForeignKey(nameof(PortfolioTypeId))]
  public PortfolioType? PortfolioType { get; set; }

  /// <summary>
  /// Gets or sets whether this is the primary portfolio.
  /// </summary>
  [Display(Name = "Primary")]
  public bool PrimaryInd { get; set; }

  /// <summary>
  /// Gets or sets when terms were accepted.
  /// </summary>
  [Display(Name = "Terms Accepted Date")]
  [Column(TypeName = "datetime2")]
  public DateTime? TermsAcceptedDate { get; set; }

  /// <summary>
  /// Gets or sets when the portfolio was closed.
  /// </summary>
  [Display(Name = "Closed Date")]
  [Column(TypeName = "datetime2")]
  public DateTime? ClosedDate { get; set; }

  /// <summary>
  /// Gets or sets whether to reinvest dividends.
  /// </summary>
  [Display(Name = "Reinvest Dividends")]
  public bool ReinvestDividends { get; set; }

  /// <summary>
  /// Gets or sets when the contract was created.
  /// </summary>
  [Display(Name = "Contract Created Date")]
  [Column(TypeName = "datetime2")]
  public DateTime? ContractCreatedDate { get; set; }

  /// <summary>
  /// Gets or sets the TAU contract number (e.g. "C001234").
  /// </summary>
  [MaxLength(50)]
  [Display(Name = "Contract Number")]
  public string? ContractNumber { get; set; }

  /// <summary>
  /// Gets or sets the TAU persistent contract OID — the numeric portion of
  /// <c>urn:tau:persistent:{OID}:0</c>.
  /// </summary>
  [MaxLength(100)]
  [Display(Name = "TAU Contract OID")]
  public string? TauContractOid { get; set; }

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

  /// <summary>
  /// Gets whether the portfolio is active.
  /// </summary>
  [NotMapped]
  public bool IsActive => ClosedDate == null;
}
