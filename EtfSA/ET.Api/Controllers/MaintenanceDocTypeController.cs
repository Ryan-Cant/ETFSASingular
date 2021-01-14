namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class MaintenanceDocTypeController : APIControllerBase<ETLib.Maintenance.MaintenanceDocType, ETLib.Maintenance.MaintenanceDocTypeList, Models.MaintenanceDocType>
  {
    /// <summary>
    /// Returns all the Maintenance Document Types
    /// </summary>
    [HttpGet]
    [System.Web.Http.AllowAnonymous]
    public List<Models.MaintenanceDocType> GetMaintenanceDocumentTypeList()
    {
      return GetList(ETLib.Maintenance.MaintenanceDocTypeList.GetMaintenanceDocTypeList());
    }
  }
}