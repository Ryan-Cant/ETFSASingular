namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class MaintenanceDocTypeController : APIControllerBase<ET.Lib.Maintenance.MaintenanceDocType, ET.Lib.Maintenance.MaintenanceDocTypeList, Models.MaintenanceDocType>
  {
    /// <summary>
    /// Returns all the Maintenance Document Types
    /// </summary>
    [HttpGet]
    [System.Web.Http.AllowAnonymous]
    public List<Models.MaintenanceDocType> GetMaintenanceDocumentTypeList()
    {
      return this.GetList(ET.Lib.Maintenance.MaintenanceDocTypeList.GetMaintenanceDocTypeList());
    }
  }
}