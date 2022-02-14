namespace ET.Api.Controllers
{
  using System.Collections.Generic;
  using System.Web.Http;

  public class DocumentTypeController : APIControllerBase<ET.Lib.Maintenance.DocumentType, ET.Lib.Maintenance.DocumentTypeList, Models.DocumentType>
  {
    /// <summary>
    /// Returns all Document Types
    /// </summary>
    [HttpGet]
    public List<Models.DocumentType> GetDocumentTypeList()
    {
      return GetList(ET.Lib.Maintenance.DocumentTypeList.GetDocumentTypeList());
    }
  }
}