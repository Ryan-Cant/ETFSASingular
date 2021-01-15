namespace ET.Api.Models
{
  public class TradeType : APIModelBase
  {
    /// <summary>
    /// The unique identifier to identify the Trade Type
    /// </summary>
    public int TradeTypeID { get; set; }
    public string TradeTypeName { get; set; }
  }
}