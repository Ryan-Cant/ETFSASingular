namespace EtfSA.Trades.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Lookup DTO for Cart entity.
/// </summary>
public class CartLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CartLookup"/> class.
  /// </summary>
  public CartLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CartLookup"/> class from a Cart entity.
  /// </summary>
  /// <param name="cart">The cart entity.</param>
  public CartLookup(Cart cart)
  {
    CartId = cart.CartId;
    PortfolioId = cart.PortfolioId;
    SourceOfFundsName = cart.SourceOfFunds?.SourceOfFundsName;
    InvestmentType = cart.InvestmentType;
    PaymentMethodId = cart.PaymentMethodId;
    DebitOrderDay = cart.DebitOrderDay;
    DetailCount = cart.CartDetails.Count;
  }

  /// <summary>
  /// Gets or sets the cart ID.
  /// </summary>
  public int CartId { get; set; }

  /// <summary>
  /// Gets or sets the portfolio ID.
  /// </summary>
  public int PortfolioId { get; set; }

  /// <summary>
  /// Gets or sets the source of funds name.
  /// </summary>
  [Display(Name = "Source of Funds")]
  public string? SourceOfFundsName { get; set; }

  /// <summary>
  /// Gets or sets the investment type.
  /// </summary>
  [Display(Name = "Investment Type")]
  public int InvestmentType { get; set; }

  /// <summary>
  /// Gets or sets the payment method ID.
  /// </summary>
  [Display(Name = "Payment Method")]
  public int PaymentMethodId { get; set; }

  /// <summary>
  /// Gets or sets the debit order day of month.
  /// </summary>
  [Display(Name = "Debit Day")]
  public int? DebitOrderDay { get; set; }

  /// <summary>
  /// Gets or sets the number of cart line items.
  /// </summary>
  [Display(Name = "Items")]
  public int DetailCount { get; set; }
}
