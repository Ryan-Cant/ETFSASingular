namespace ET.Api.Controllers
{
  using ET.Api.Models.Cart;
  using ET.Lib.Investors;
  using System.Collections.Generic;
  using System.Linq;
  using System.Web.Http;

  [RoutePrefix("api/cart")]
  public class CartController : APIControllerBase<ET.Lib.Investors.Cart, ET.Lib.Investors.CartList, Models.Cart.Cart>
  {

    /// <summary>
    /// Returns the list of cart detail lookup linked to a portfolio.
    /// </summary>
    [HttpGet]
    public List<CartDetailLookup> GetCartDetailLookup(int portfolioID)
    {
      var Cart = ET.Lib.Investors.Cart.GetCart(portfolioID);

      if (Cart == null)
      {
        return new List<CartDetailLookup>();
      }

      var Instruments = ET.Lib.CommonData.Lists.InstrumentList;

      var cartDetailLookups = (from detail in Cart.CartDetailList
                               join instrument in Instruments on detail.InstrumentID equals instrument.InstrumentID
                               orderby detail.Amount descending
                               select new CartDetailLookup()
                               {
                                 InstrumentID = instrument.InstrumentID,
                                 InstrumentName = instrument.InstrumentName,
                                 Amount = detail.Amount,
                               }).ToList();

      return cartDetailLookups;
    }

    /// <summary>
    /// Returns the cart linked to a portfolio.
    /// </summary>
    [HttpGet]
    public Models.Cart.Cart GetCart(int portfolioID)
    {
      var Cart = ET.Lib.Investors.Cart.GetCart(portfolioID);

      if (Cart != null)
      {
        var CartModel = new Models.Cart.Cart()
        {
          PortfolioID = Cart.PortfolioID,
          SourceOfFundsID = Cart.SourceOfFundsID,
          SourceOfFundsDescription = Cart.SourceOfFundsDescription,
          InvestmentType = Cart.InvestmentType,
          PaymentMethodID = Cart.PaymentMethodID,
          DebitOrderDay = Cart.DebitOrderDay,
          SourceOfFundsDescriptionRequired = Cart.SourceOfFundsDescriptionRequired,
          CartDetails = (from detail in Cart.CartDetailList
                         select new Models.Cart.CartDetail()
                         {
                           CartDetailID = detail.CartDetailID,
                           CartID = (int)detail.CartID,
                           InstrumentID = (int)detail.InstrumentID,
                           Amount = detail.Amount,
                         }).ToList()
        };

        return CartModel;
      }

      return null;
    }

    /// <summary>
    /// Saves the cart linked to a portfolio.
    /// </summary>
    [HttpPut]
    public void PutCart(Models.Cart.Cart newCart)
    {
      var currentCart = ET.Lib.Investors.Cart.GetCart(newCart.PortfolioID);

      if (currentCart == null)
      {
        currentCart = this.CreateNewCart(newCart);
      }
      else
      {
        currentCart.SourceOfFundsID = newCart.SourceOfFundsID;
        currentCart.SourceOfFundsDescription = newCart.SourceOfFundsDescription;
        currentCart.InvestmentType = newCart.InvestmentType;
        currentCart.PaymentMethodID = newCart.PaymentMethodID;
        currentCart.DebitOrderDay = newCart.DebitOrderDay;

        foreach (var newCartDetail in newCart.CartDetails)
        {
          var cartItem = currentCart.CartDetailList.FirstOrDefault(c => c.InstrumentID == newCartDetail.InstrumentID);

          if (cartItem != null)
          {
            cartItem.Amount = newCartDetail.Amount;
          }
          else
          {
            var newCartItem = currentCart.CartDetailList.AddNew();
            newCartItem.Amount = newCartDetail.Amount;
            newCartItem.InstrumentID = newCartDetail.InstrumentID;
          }
        }
      }

      APIHelpers.AssertSaveResult(currentCart.TrySave());
    }

    /// <summary>
    /// Deletes a cart detail item linked to a cart.
    /// </summary>
    [HttpPost()]
    public void DeleteCartDetail([FromUri] int portfolioID, [FromUri] int? instrumentID)
    {
      var Cart = ET.Lib.Investors.Cart.GetCart(portfolioID);

      if (Cart != null)
      {

        if (instrumentID != null)
        {
          var deletedCartDetail = Cart.CartDetailList.FirstOrDefault(c => c.InstrumentID == instrumentID);
          Cart.CartDetailList.Remove(deletedCartDetail);
        }
        else
        {
          Cart.CartDetailList.Clear();
        }

        APIHelpers.AssertSaveResult(Cart.TrySave());
      }
    }

    private ET.Lib.Investors.Cart CreateNewCart(ET.Api.Models.Cart.Cart cart)
    {
      var newCart = new ET.Lib.Investors.Cart();
      newCart.PortfolioID = cart.PortfolioID;
      newCart.SourceOfFundsID = cart.SourceOfFundsID;
      newCart.SourceOfFundsDescription = cart.SourceOfFundsDescription;
      newCart.InvestmentType = cart.InvestmentType;
      newCart.PaymentMethodID = cart.PaymentMethodID;
      newCart.DebitOrderDay = cart.DebitOrderDay;

      foreach (var cartDetail in cart.CartDetails)
      {
        var newCartDetail = newCart.CartDetailList.AddNew();
        newCartDetail.InstrumentID = cartDetail.InstrumentID;
        newCartDetail.Amount = cartDetail.Amount;
      }

      return newCart;
    }
  }
}