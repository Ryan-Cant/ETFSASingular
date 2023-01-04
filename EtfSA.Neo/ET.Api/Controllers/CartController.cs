namespace ET.Api.Controllers
{
  using ET.Lib.Investors;
  using System.Collections.Generic;
  using System.Linq;
  using System.Web.Http;

  [RoutePrefix("api/cart")]
  public class CartController : APIControllerBase<ET.Lib.Investors.Cart, ET.Lib.Investors.CartList, Models.Cart>
  {

    /// <summary>
    /// Returns the list of cart detail lookup linked to a portfolio.
    /// </summary>
    [HttpGet]
    public List<Models.CartDetailLookup> GetCartDetailLookup(int portfolioID)
    {
      var Cart = ET.Lib.Investors.Cart.GetCart(portfolioID);

      if (Cart == null)
      {
        return new List<Models.CartDetailLookup>();
      }

      var Instruments = ET.Lib.CommonData.Lists.InstrumentList;

      var cartDetailLookups = (from detail in Cart.CartDetailList
                  join instrument in Instruments on detail.InstrumentID equals instrument.InstrumentID
                  select new Models.CartDetailLookup()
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
    public Models.Cart GetCart(int portfolioID)
    {
      var Cart = ET.Lib.Investors.Cart.GetCart(portfolioID);

      if (Cart != null)
      {
        var CartModel = new Models.Cart()
        {
          CartID = Cart.CartID,
          PortfolioID = Cart.PortfolioID,
          SourceOfFundsID = Cart.SourceOfFundsID,
          SourceOfFundsDescription = Cart.SourceOfFundsDescription,
          InvestmentType = Cart.InvestmentType,
          PaymentMethodID = Cart.PaymentMethodID,
          DebitOrderDay = Cart.DebitOrderDay,
          SourceOfFundsDescriptionRequired = Cart.SourceOfFundsDescriptionRequired,
          ModifiedDate = Cart.ModifiedDate,
          CartDetails = Cart.CartDetailList.ConvertToApiList()
        };

        return CartModel;
      }

      return null;
    }

    /// <summary>
    /// Saves the cart linked to a portfolio.
    /// </summary>
    [HttpPut]
    public void PutCart(Models.Cart newCart)
    {
      var CurrentCart = ET.Lib.Investors.Cart.GetCart(newCart.PortfolioID);

      if (CurrentCart == null)
      {
        CurrentCart = ET.Lib.Investors.Cart.CreateNewCart(newCart);
      }
      else
      {

        CurrentCart.SetCartProps(newCart);

        var cartItemDeletedList = CurrentCart.CartDetailList.Clone();

        foreach (var instrument in newCart.CartDetails)
        {
          var cartItem = CurrentCart.CartDetailList.FirstOrDefault(c => c.InstrumentID == instrument.InstrumentID);

          if (cartItem != null)
          {
            cartItemDeletedList.Remove(cartItem);
            cartItem.Amount = instrument.Amount;
          }
          else
          {
            var newCartItem = CurrentCart.CartDetailList.AddNew();
            newCartItem.Amount = instrument.Amount;
            newCartItem.InstrumentID = instrument.InstrumentID;
          }
        }

        foreach (var deletedInstrument in cartItemDeletedList)
        {
          CurrentCart.CartDetailList.Remove(deletedInstrument);
        }

      }

       APIHelpers.AssertSaveResult(CurrentCart.TrySave());
    }

    /// <summary>
    /// Deletes a cart detail item linked to a cart.
    /// </summary>
    [HttpPost()]
    public void DeleteCartDetail([FromUri] int portfolioID, [FromUri] int? instrumentID)
    {
      var Cart = ET.Lib.Investors.Cart.GetCart(portfolioID);

      if (instrumentID != null)
      {
        if (instrumentID != 0)
        {
          var deletedCartDetail = Cart.CartDetailList.FirstOrDefault(c => c.InstrumentID == instrumentID);
          Cart.CartDetailList.Remove(deletedCartDetail);  
        }
      }
      else
      {
        Cart.CartDetailList.Clear();
      }
      
      APIHelpers.AssertSaveResult(Cart.TrySave());
    }
  }
}