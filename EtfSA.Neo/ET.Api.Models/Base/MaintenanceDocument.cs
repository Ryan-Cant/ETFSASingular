namespace ET.Api.Models
{
  public class MaintenanceDocument : APIModelBase
  {
    public int MaintenanceDocumentID { get; set; }
    public int? DocumentID { get; set; }
    public int? MaintenanceDocTypeID { get; set; }
    public string DocumentName { get; set; }
    // public Singular.Documents.TemporaryDocumentNotRequired Document { get; set; }
  }
}