namespace ET.Api.Models.Catalogue
{
  public class SourceOfFunds : APIModelBase
  {
    /// <summary>
    /// Unique identifier for source of funds
    /// </summary>
    public int SourceOfFundsID { get; set; }

    /// <summary>
    /// Name of the source of fund
    /// </summary>
    public string SourceOfFundsName { get; set; }

    /// <summary>
    /// indicates whether or not the record requires the free text description field
    /// </summary>
    public bool RequiresFreeText { get; set; }

    /// <summary>
    /// The description of the source of funds where RequiresFreeText is true
    /// </summary>
    public string FreeTextDescription { get; set; }

    /// <summary>
    /// Indicates whether or not the record is old
    /// </summary>
    public bool IsOld { get; set; }
  }
}
