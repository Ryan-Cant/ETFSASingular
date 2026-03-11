namespace EtfSA.Trades.Api.Controllers;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Trades.Contracts.Dtos;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Investor-facing cart endpoints matching the React CartApiClient routes.
/// </summary>
[Route("api/cart")]
[ApiController]
[Authorize]
public class CartFacadeController(
  ITradesQueryService tradesQueryService,
  ITradesCommandService tradesCommandService) : ControllerBase
{
  /// <summary>
  /// Gets the cart for a portfolio.
  /// </summary>
  [HttpGet("GetCart")]
  public async Task<ActionResult<CartResponse?>> GetCart([FromQuery] int portfolioID)
  {
    var cart = await tradesQueryService
      .GetCartWithDetailsByPortfolioIdAsync(portfolioID)
      .ConfigureAwait(false);

    if (cart == null)
    {
      return Ok(null);
    }

    var response = new CartResponse
    {
      PortfolioId = cart.PortfolioId,
      SourceOfFundsId = cart.SourceOfFundsId,
      SourceOfFundsDescription = cart.SourceOfFundsDescription,
      InvestmentType = cart.InvestmentType,
      PaymentMethodId = cart.PaymentMethodId,
      DebitOrderDay = cart.DebitOrderDay,
      SourceOfFundsDescriptionRequired = false, // TODO: derive from SourceOfFunds table when column is added
      CartDetails = cart.CartDetails.Select(d => new CartDetailResponse
      {
        CartDetailId = d.CartDetailId,
        CartId = d.CartId,
        InstrumentId = d.InstrumentId,
        Amount = d.Amount,
      }).ToList(),
    };

    return Ok(response);
  }

  /// <summary>
  /// Creates or updates a cart for a portfolio (upsert with detail merge).
  /// </summary>
  [HttpPut("PutCart")]
  public async Task<IActionResult> PutCart([FromBody] CartRequest model)
  {
    var details = model.CartDetails
      .Select(d => (d.InstrumentId, d.Amount))
      .ToList();

    await tradesCommandService.UpsertCartAsync(
      model.PortfolioId,
      model.SourceOfFundsId,
      model.SourceOfFundsDescription,
      model.InvestmentType,
      model.PaymentMethodId,
      model.DebitOrderDay,
      details).ConfigureAwait(false);

    return Ok();
  }

  /// <summary>
  /// Deletes a cart detail by portfolio and instrument.
  /// If instrumentID is null, all details are removed.
  /// </summary>
  [HttpPost("DeleteCartDetail")]
  public async Task<IActionResult> DeleteCartDetail(
    [FromQuery] int portfolioID,
    [FromQuery] int? instrumentID)
  {
    await tradesCommandService
      .DeleteCartDetailByInstrumentAsync(portfolioID, instrumentID)
      .ConfigureAwait(false);

    return Ok();
  }

  /// <summary>
  /// Gets the cart detail lookup (details with instrument names) for a portfolio.
  /// </summary>
  [HttpGet("GetCartDetailLookup")]
  public async Task<ActionResult<List<CartDetailLookup>>> GetCartDetailLookup(
    [FromQuery] int portfolioID)
  {
    var cart = await tradesQueryService
      .GetCartWithDetailsByPortfolioIdAsync(portfolioID)
      .ConfigureAwait(false);

    if (cart == null)
    {
      return Ok(new List<CartDetailLookup>());
    }

    var details = await tradesQueryService
      .GetCartDetailsAsync(cart.CartId)
      .ConfigureAwait(false);

    return Ok(details);
  }
}
