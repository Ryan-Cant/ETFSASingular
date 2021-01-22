namespace ET.Api
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class MaintenanceDocumentController : APIControllerBase<ETLib.Maintenance.MaintenanceDocument, ETLib.Maintenance.MaintenanceDocumentList, Models.MaintenanceDocument>
  {
    /// <summary>
    /// Returns a list of Maintenance documents.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public List<Models.MaintenanceDocument> GetMaintenanceDocumentList()
    {
      return GetList(ETLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList());
    }
  }
}