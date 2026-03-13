namespace EtfSA.Investors.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;
using EtfSA.Core.Models.Models;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Operator call centre comment linked to an investor.
/// Investor-scoped so all operators can see comment history per investor.
/// </summary>
public class UserComment : EtfSAModelBase<UserComment>, ITemporalEntity
{
  /// <summary>Gets or sets the primary key.</summary>
  [Key]
  public int UserCommentId { get; set; }

  /// <summary>Gets or sets the investor this comment relates to.</summary>
  [Required]
  public int InvestorId { get; set; }

  /// <summary>Navigation property to the investor.</summary>
  [JsonIgnore]
  [ForeignKey(nameof(InvestorId))]
  public Investor? Investor { get; set; }

  /// <summary>Gets or sets the operator who created the comment.</summary>
  [Required]
  public int UserId { get; set; }

  /// <summary>Navigation property to the operator user.</summary>
  [JsonIgnore]
  [ForeignKey(nameof(UserId))]
  public User? User { get; set; }

  /// <summary>Gets or sets the call type.</summary>
  [Required]
  public int CallTypeId { get; set; }

  /// <summary>Navigation property to the call type.</summary>
  [JsonIgnore]
  [ForeignKey(nameof(CallTypeId))]
  public CallType? CallType { get; set; }

  /// <summary>Gets or sets the comment text.</summary>
  [Required]
  [MaxLength(1500)]
  public required string Comment { get; set; }

  /// <summary>Gets or sets the date/time the comment was logged.</summary>
  [Column(TypeName = "datetime2")]
  public DateTime CommentDate { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  public int ModifiedBy { get; set; }

  /// <inheritdoc/>
  [JsonIgnore]
  [Column(TypeName = "datetime2")]
  public DateTime ModifiedOn { get; set; }
}
