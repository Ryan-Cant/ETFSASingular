namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.IO;
  using System.Net;
  using System.Net.Http;
  using System.Net.Http.Headers;
  using System.Web.Http;

  public class DocumentController : System.Web.Http.ApiController
  {
    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type ID Document
    /// </summary>
    /// <param name="document"></param>
    [HttpPost]
    public APIResponse InsertIDDocument(Singular.Documents.Document document)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      try
      {
        // First Save Document
        var Doc = document.Save();
        if (Doc != null)
        {
          var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
          InvestorDocument.DocumentID = Doc.DocumentID;
          InvestorDocument.DocumentTypeID = 1; // ID

          var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
          Response.Success = save.Success;
          Response.GUID = InvestorDocument.Guid;

          if (!save.Success)
          {
            if (save.Error != null)
            {
              throw save.Error;
            }

            APIHelpers.BuildErrorLists(ApiErrorList, InvestorDocument);
            Response.APIValidationMessageList = ApiErrorList;
          }
          else
          {
            // Verify Document using This Is Me Method
            Singular.SystemSettings.General.ResetSettings<ET.Lib.SystemSettings.CodeFuncAPISettings>();
            if (!Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CodeFuncAPISettings>().BypassFicaSubmit)
            {
              try
              {
                ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 1);
              }
              catch (Exception)
              {
                throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Automated FICA Verification Failed: Please Contact the call center for manual document verification.");
              }
            }
          }
        }
        else
        {
          throw new System.Web.HttpException((int)HttpStatusCode.NotFound, "Document Not Found");
        }
      }
      catch (Exception ex)
      {
        if (ex is System.Web.HttpException)
        {
          throw;
        }
        else
        {
          throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Document Failed to save");
        }
      }

      return Response;
    }

    [HttpGet]
    [AllowAnonymous]
    public HttpResponseMessage GetImage(int DocumentID)
    {
      var Image = Singular.Documents.Document.GetDocument(DocumentID);
      var ImageStream = new MemoryStream(Image.Document);
      var result = new HttpResponseMessage(HttpStatusCode.OK);

      result.Content = new StreamContent(ImageStream);
      result.Content.Headers.ContentType = new MediaTypeHeaderValue(Singular.Web.WebServices.FileDownloadHandler.GetMimeType(Image.DocumentName));
      result.Headers.CacheControl = new CacheControlHeaderValue();
      result.Headers.CacheControl.Public = true;
      result.Headers.CacheControl.MaxAge = TimeSpan.FromDays(180d);

      return result;
    }

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type Proof of Residence Document
    /// </summary>
    /// <param name="document"></param>
    [HttpPost]
    public APIResponse InsertPoRDocument(Singular.Documents.Document document)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      try
      {
        // First Save Document
        var Doc = document.Save();
        if (Doc != null)
        {
          var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
          InvestorDocument.DocumentID = Doc.DocumentID;
          InvestorDocument.DocumentTypeID = 2;

          var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
          Response.Success = save.Success;
          Response.GUID = InvestorDocument.Guid;

          if (!save.Success)
          {
            if (save.Error != null)
            {
              throw save.Error;
            }

            APIHelpers.BuildErrorLists(ApiErrorList, InvestorDocument);
            Response.APIValidationMessageList = ApiErrorList;
          }
          else
          {
            // Verify Document using This Is Me Method
            Singular.SystemSettings.General.ResetSettings<ET.Lib.SystemSettings.CodeFuncAPISettings>();
            if (!Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CodeFuncAPISettings>().BypassFicaSubmit)
            {
              try
              {
                ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 2);
              }
              catch (Exception)
              {
                throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Automated FICA Verification Failed: Please Contact the call center for manual document verification.");
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        if (ex is System.Web.HttpException)
        {
          throw ;
        }
        else
        {
          throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Document Failed to save");
        }
      }

      return Response;
    }

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type Tax Document
    /// </summary>
    /// <param name="document"></param>
    [HttpPost]
    public APIResponse InsertTaxDocument(Singular.Documents.Document document)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();
      try
      {
        // First Save Document
        var Doc = document.Save();
        if (Doc != null)
        {
          var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
          InvestorDocument.DocumentID = Doc.DocumentID;
          InvestorDocument.DocumentTypeID = 5;

          var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
          Response.Success = save.Success;
          Response.GUID = InvestorDocument.Guid;

          if (!save.Success)
          {
            if (save.Error != null)
            {
              throw save.Error;
            }

            APIHelpers.BuildErrorLists(ApiErrorList, InvestorDocument);
            Response.APIValidationMessageList = ApiErrorList;
          }
          else
          {
            // Verify Document using This Is Me Method
            Singular.SystemSettings.General.ResetSettings<ET.Lib.SystemSettings.CodeFuncAPISettings>();
            if (!Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CodeFuncAPISettings>().BypassFicaSubmit)
            {
              try
              {
                ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 5);
              }
              catch (Exception)
              {
                throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Tax document upload failed.");
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        if (ex is System.Web.HttpException)
        {
          throw;
        }
        else
        {
          throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Document Failed to save");
        }
      }

      return Response;
    }

    /// <summary>
    /// Returns Maintenance Document of a specific Type ID
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    public HttpResponseMessage GetMaintenanceDocument(int MaintanaceDocumentTypeID)
    {
      var MaintenanceDocumentList = ET.Lib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList();
      var MaintDoc = MaintenanceDocumentList.GetItemByMaintenanceDocumentTypeID(MaintanaceDocumentTypeID);

      // --------------For testing --------------------------
      Singular.Documents.Document doc;
      doc = Singular.Documents.Document.GetDocument((int)MaintDoc.DocumentID);

      if (doc is null)
      {
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, $"Maintenance document not found for MaintenanceDocumentTypeID {MaintanaceDocumentTypeID}.");
      }

      return Request.CreateResponse(HttpStatusCode.OK, doc, new FileMediaFormatter());
    }
  }
}