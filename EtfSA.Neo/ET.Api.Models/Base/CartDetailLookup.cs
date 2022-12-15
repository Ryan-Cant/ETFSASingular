namespace ET.Api.Models
{

  public class CartDetailLookup : APIModelBase
  {
    public int InstrumentID { get; set; }

    public string InstrumentName { get; set; }

    public decimal Amount { get; set; }
  }
}