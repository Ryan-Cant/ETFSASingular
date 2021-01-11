namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using Microsoft.AspNetCore.Authorization;
  using Microsoft.AspNetCore.Mvc;

  public class MaintenanceDocTypeController : APIControllerBase<ETLib.Maintenance.MaintenanceDocType, ETLib.Maintenance.MaintenanceDocTypeList, Models.MaintenanceDocType>
  {
    /// <summary>
    /// Returns all the Maintenance Document Types
    /// </summary>
    [Route("api/[controller]")]
    [HttpGet]
    [AllowAnonymous]
    public List<Models.MaintenanceDocType> GetMaintenanceDocumentTypeList()
    {
      return this.GetList(ETLib.Maintenance.MaintenanceDocTypeList.GetMaintenanceDocTypeList());
    }
  }
}