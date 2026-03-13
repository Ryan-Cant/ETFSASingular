namespace EtfSA.Maintenance.Models.Models;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.AuditTrail;

/// <summary>
/// Represents a payment method (e.g., EFT, Debit Order, Card).
/// </summary>
[Index(nameof(PaymentMethodName), IsUnique = true)]
public class PaymentMethod : EtfSAModelBase<PaymentMethod>, ITemporalEntity
{
  /// <summary>
  /// Gets or sets the payment method ID.
  /// </summary>
  [Key]
  public int PaymentMethodId { get; set; }

  /// <summary>
  /// Gets or sets the payment method name.
  /// </summary>
  [Required]
  [MaxLength(100)]
  [Display(Name = "Payment Method")]
  public required string PaymentMethodName { get; set; }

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
