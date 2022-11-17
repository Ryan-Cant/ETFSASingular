namespace ET.Api.Controllers
{
    using System.Collections.Generic;
    using System.Web.Http;
    using ET.Api.Models.Catalogue;

    public class DocumentTypeController : APIControllerBase<ET.Lib.Maintenance.DocumentType, ET.Lib.Maintenance.DocumentTypeList, DocumentType>
  {
    /// <summary>
    /// Returns all Document Types
    /// </summary>
    [HttpGet]
    public List<DocumentType> GetDocumentTypeList()
    {
      return GetList(ET.Lib.Maintenance.DocumentTypeList.GetDocumentTypeList());
    }
  }
}