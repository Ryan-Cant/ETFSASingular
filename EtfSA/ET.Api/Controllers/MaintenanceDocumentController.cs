namespace ET.Api
{
  using System.Collections.Generic;
  using Microsoft.AspNetCore.Authorization;
  using Microsoft.AspNetCore.Mvc;

  public class MaintenanceDocumentController : APIControllerBase<ETLib.Maintenance.MaintenanceDocument, ETLib.Maintenance.MaintenanceDocumentList, Models.MaintenanceDocument>
  {
    /// <summary>
    /// Returns a list of Maintenance documents.
    /// </summary>
    [AllowAnonymous]
    [Route("api/[controller]")]
    [HttpGet]
    public List<Models.MaintenanceDocument> GetMaintenanceDocumentList()
    {
      return this.GetList(ETLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList());
    }
  }
}