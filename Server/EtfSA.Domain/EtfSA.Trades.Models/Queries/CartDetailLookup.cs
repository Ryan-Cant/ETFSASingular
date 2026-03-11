namespace EtfSA.Trades.Models.Queries;

using System.ComponentModel.DataAnnotations;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Lookup DTO for CartDetail entity.
/// </summary>
public class CartDetailLookup
{
  /// <summary>
  /// Initializes a new instance of the <see cref="CartDetailLookup"/> class.
  /// </summary>
  public CartDetailLookup()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CartDetailLookup"/> class from a CartDetail entity.
  /// </summary>
  /// <param name="cartDetail">The cart detail entity.</param>
  public CartDetailLookup(CartDetail cartDetail)
  {
    CartDetailId = cartDetail.CartDetailId;
    CartId = cartDetail.CartId;
    InstrumentName = cartDetail.Instrument?.InstrumentName ?? string.Empty;
    Amount = cartDetail.Amount;
  }

  /// <summary>
  /// Gets or sets the cart detail ID.
  /// </summary>
  public int CartDetailId { get; set; }

  /// <summary>
  /// Gets or sets the cart ID.
  /// </summary>
  public int CartId { get; set; }

  /// <summary>
  /// Gets or sets the instrument name.
  /// </summary>
  [Display(Name = "Instrument")]
  public string InstrumentName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the investment amount.
  /// </summary>
  [Display(Name = "Amount")]
  public decimal Amount { get; set; }
}
