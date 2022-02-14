namespace ET.Api.Models
{
  public class MaintenanceDocType : APIModelBase
  {
    /// <summary>
    /// Unique identifier used to identify a maintenance Document Type
    /// </summary>
    public int MaintenanceDocTypeID { get; set; }

    /// <summary>
    /// The type of Maintenance document
    /// </summary>
    public object MaintenanceID { get; set; }
    public string MaintenanceDocumentType { get; set; }
    public bool PublicInd { get; set; }
  }
}