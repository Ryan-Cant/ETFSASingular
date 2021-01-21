namespace ET.Api.Models
{
  public class Region : APIModelBase
  {
    /// <summary>
    /// Unique Identifier used to identify a Region
    /// </summary>
    public int RegionID { get; set; }

    /// <summary>
    /// Name of the Region
    /// </summary>
    public string RegionName { get; set; }
  }
}