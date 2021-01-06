namespace ET.Api.Models
{
  public class AssetClass : APIModelBase
  {
    /// <summary>
    /// Unique Identifier used to identify an Asset Class
    /// </summary>
    public int AssetClassID { get; set; }

    /// <summary>
    /// Name of the Asset Class
    /// </summary>
    public string AssetClassName { get; set; }
  }
}