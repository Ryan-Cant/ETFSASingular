namespace ET.Api.Models
{
  using ET.Api.Models.Enums;
  using System;
  using System.Collections.Generic;
  using System.Linq;

  public class Cart : APIModelBase
  {
    public int CartID { get; set; }
    public int PortfolioID { get; set; }
    public int SourceOfFundsID { get; set; }
    public string SourceOfFundsDescription { get; set; }
    public InvestmentType InvestmentType { get; set; }
    public PaymentMethod PaymentMethodID { get; set; }
    public int? DebitOrderDay { get; set; }
    public bool SourceOfFundsDescriptionRequired { get; set; }
    public DateTime ModifiedDate { get; set; }
    public List<CartDetail> CartDetails { get; set; }
  }

  public class CartDetail : APIModelBase
  {
    public int CartDetailID { get; set; }
    public int CartID { get; set; }
    public int InstrumentID { get; set; }
    public decimal Amount { get; set; }

    /// <summary>
    /// Tracking state used only for updating foreign tax details.
    /// </summary>
    //public TrackingState TrackingState { get; set; }
  }
}