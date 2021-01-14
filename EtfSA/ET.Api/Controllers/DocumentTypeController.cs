namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class DocumentTypeController : APIControllerBase<ETLib.Maintenance.DocumentType, ETLib.Maintenance.DocumentTypeList, Models.DocumentType>
  {
    /// <summary>
    /// Returns all Document Types
    /// </summary>
    [HttpGet]
    public List<Models.DocumentType> GetDocumentTypeList()
    {
      return GetList(ETLib.Maintenance.DocumentTypeList.GetDocumentTypeList());
    }
  }
}