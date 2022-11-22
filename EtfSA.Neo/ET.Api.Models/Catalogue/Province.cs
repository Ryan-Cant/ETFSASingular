namespace ET.Api.Models.Catalogue
{
  public class Province : APIModelBase
  {
    /// <summary>
    /// Unique identifier used to identify a Province
    /// </summary>
    public int ProvinceID { get; set; }

    /// <summary>
    /// The name of the province
    /// </summary>
    public string ProvinceName { get; set; }
  }
}