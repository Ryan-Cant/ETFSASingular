namespace ET.Api
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class MaintenanceDocumentController : APIControllerBase<ET.Lib.Maintenance.MaintenanceDocument, ET.Lib.Maintenance.MaintenanceDocumentList, Models.MaintenanceDocument>
  {
    /// <summary>
    /// Returns a list of Maintenance documents.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public List<Models.MaintenanceDocument> GetMaintenanceDocumentList()
    {
      return this.GetList(ET.Lib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList());
    }
  }
}