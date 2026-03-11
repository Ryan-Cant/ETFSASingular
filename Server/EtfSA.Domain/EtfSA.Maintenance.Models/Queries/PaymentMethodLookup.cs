namespace EtfSA.Maintenance.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Maintenance.Models.Models;

/// <summary>
/// Lookup DTO for PaymentMethod entity.
/// </summary>
public class PaymentMethodLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="PaymentMethodLookup"/> class.
  /// </summary>
  public PaymentMethodLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="PaymentMethodLookup"/> class.
  /// </summary>
  /// <param name="entity">The payment method entity.</param>
  public PaymentMethodLookup(PaymentMethod entity)
  {
    PaymentMethodId = entity.PaymentMethodId;
    PaymentMethodName = entity.PaymentMethodName;
  }

  /// <summary>
  /// Gets or sets the payment method ID.
  /// </summary>
  public int PaymentMethodId { get; set; }

  /// <summary>
  /// Gets or sets the payment method name.
  /// </summary>
  [Display(Name = "Payment Method")]
  public string PaymentMethodName { get; set; } = string.Empty;
}
