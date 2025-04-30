namespace ET.Api.Models.Catalogue
{
  public class TradeType : APIModelBase
  {
    /// <summary>
    /// The unique identifier to identify the Trade Type
    /// </summary>
    public int TradeTypeID { get; set; }

    /// <summary>
    /// The name of the Trade Type
    /// </summary>
    public string TradeTypeName { get; set; }
  }
}