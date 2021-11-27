namespace ET.Api.Controllers
{
  using ET.Api.Library;
  using System;
  using System.Collections.Generic;
  using System.IO;
  using System.Net;
  using System.Net.Http;
  using System.Threading.Tasks;
  using System.Web.Http;
  using System.Net.Http.Headers;
  using ET.Lib.Documents;
  using ET.Api.Models;
  using System.Linq;

  [RoutePrefix("api/document")]
  public class DocumentController : ApiController
  {
    /// <summary>
    /// Inserts a document, and returns the document id.
    /// </summary>
    /// <returns>Document id.</returns>
    [HttpPost]
    [Route("investor-document")]
    public async Task<int> UploadInvestorDocument()
    {
      var document = await this.ConvertUploadedFileToSingularDocument<InvestorDocumentFile>().ConfigureAwait(false);
      document.InvestorId = ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID ?? throw new InvalidDomainOperationException("Investor linked user requred.");

      var documentId = document.Save().DocumentID;

      return documentId;
    }

    /// <summary>
    /// Gets an investor document.
    /// </summary>
    /// <param name="documentId"></param>
    /// <returns></returns>
    [HttpGet]
    [Route("investor-document")]
    public HttpResponseMessage GetInvestorDocument([FromUri] Models.Enums.DocumentType documentType)
    {
      var investorId = ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID ?? throw new InvalidDomainOperationException("Investor linked user requred.");

      var file = Models.Investors.InvestorFile.FetchLatest(investorId, documentType);
     
      return this.ConvertDocumentToResponse(file.Document, file.DocumentName, isAttachment: true);
    }

    private async Task<TDocument> ConvertUploadedFileToSingularDocument<TDocument>()
      where TDocument : Singular.Documents.Document, new()
    {
      // check if there is a request.
      _ = Request ?? throw new ArgumentNullException(nameof(Request));

      // Check if the request contains multipart/form-data.
      if (!Request.Content.IsMimeMultipartContent())
      {
        throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
      }

      var provider = await Request.Content.ReadAsMultipartAsync(new InMemoryMultipartFormDataStreamProvider());

      // access files
      IList<HttpContent> files = provider.Files;

      if (files.Count != 1)
      {
        throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
      }

      // Read the first file into memory.
      HttpContent uploadedFile = files[0];
      Stream stream = await uploadedFile.ReadAsStreamAsync();
      var newDocument = new TDocument();
      using (var memoryStream = new MemoryStream())
      {
        stream.CopyTo(memoryStream);
        newDocument.Document = memoryStream.ToArray();
        newDocument.DocumentName = uploadedFile.Headers.ContentDisposition.FileName.Trim('"');
      }

      return newDocument;
    }

    private HttpResponseMessage ConvertDocumentToResponse(Singular.Documents.Document document, bool isAttachment)
    {
      return this.ConvertDocumentToResponse(document.Document, document.DocumentName, isAttachment);
    }

    private HttpResponseMessage ConvertDocumentToResponse(byte[] documentData, string documentName, bool isAttachment)
    {
      var documentStream = new MemoryStream(documentData);
      var result = new HttpResponseMessage(HttpStatusCode.OK);

      result.Content = new StreamContent(documentStream);
      result.Content.Headers.ContentType = new MediaTypeHeaderValue(Singular.Web.WebServices.FileDownloadHandler.GetMimeType(documentName));
      if (isAttachment)
      {
        result.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment");
        result.Content.Headers.ContentDisposition.FileName = documentName;
      }

      // TODO: change to X_FILENAME once supported in neo.
      result.Content.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

      result.Headers.CacheControl = new CacheControlHeaderValue();
      result.Headers.CacheControl.Public = true;
      result.Headers.CacheControl.MaxAge = TimeSpan.FromDays(180d);

      return result;
    }

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type Proof of Residence Document    
    /// </summary>
    [System.Web.Http.HttpPost]
    [System.Web.Http.Route("upload-proof-of-address")]
    public async Task<APIResponse> UploadProofOfAddress()
    {

      var response = new APIResponse();
      var apiErrorList = new List<APIValidationMessage>();

      Singular.Documents.Document newDocument = await ConvertUploadedFileToSingularDocument<Singular.Documents.Document>();

      try
      {

        // First Save Document
        var doc = newDocument.Save();
        if (doc != null)
        {
          var investorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
          investorDocument.DocumentID = doc.DocumentID;
          investorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.DocumentType.ProofOfAddress;

          var save = investorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
          response.Success = save.Success;
          response.GUID = investorDocument.Guid;

          if (!save.Success)
          {
            if (save.Error != null)
            {
              throw save.Error;
            }

            APIHelpers.BuildErrorLists(apiErrorList, investorDocument);
            response.APIValidationMessageList = apiErrorList;
          }
          else
          {
            // Verify Document using This Is Me Method
            Singular.SystemSettings.General.ResetSettings<ET.Lib.SystemSettings.CodeFuncAPISettings>();
            if (!Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CodeFuncAPISettings>().BypassFicaSubmit)
            {
              try
              {
                ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(doc, (int)ET.Lib.CommonData.Enums.DocumentType.ProofOfAddress);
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
          throw;
        }
        else
        {
          throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Document Failed to save");
        }
      }

      return response;
    }

    [System.Web.Http.HttpGet]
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

    /// Inserts the supplied document and creates an Investor Document of Type Tax Document
    /// </summary>
    /// <param name="document"></param>
    [System.Web.Http.HttpPost]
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
          InvestorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.DocumentType.TaxDocument;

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
                ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, (int)ET.Lib.CommonData.Enums.DocumentType.TaxDocument);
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
    /// Inserts the supplied document and creates an Investor Document of Type Tax Document
    /// </summary>
    [System.Web.Http.HttpPost]
    [System.Web.Http.Route("get-maintenance-document")]
    public HttpResponseMessage GetMaintenanceDocument([System.Web.Http.FromUri] int MaintenanceDocTypeID)
    {
      _ = MaintenanceDocTypeID == 0 ? throw new Exception("Missing maintenane doc type") : "";

      var maintenanceDocumentList = ET.Lib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList(MaintenanceDocTypeID);
      var maintDoc = maintenanceDocumentList.Single();

      var doc = DocumentHelper.GetDocumentUnchecked((int)maintDoc.DocumentID) ??
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, $"Maintenance document not found for MaintenanceDocumentTypeID {MaintenanceDocTypeID}.");

      return Request.CreateResponse(HttpStatusCode.OK, doc, new FileMediaFormatter());
    }

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type Proof of Residence Document    
    /// </summary>
    [System.Web.Http.HttpPost]
    [System.Web.Http.Route("upload-debit-order-authority")]
    public async Task<APIResponse> UploadDebitOrderAuthority()
    {
      try
      {
        _ = Request ?? throw new ArgumentNullException(nameof(Request));

        // Check if the request contains multipart/form-data.
        var response = new APIResponse();
        var apiErrorList = new List<APIValidationMessage>();

        Singular.Documents.Document newDocument = await ConvertUploadedFileToSingularDocument<Singular.Documents.Document>();

        // Save Document to be used by another controller
        var doc = newDocument.Save();
        if (doc != null)
        {

          response.Success = true;
          response.GUID = doc.Guid;

          response.AdditionalData = doc.DocumentID.ToString();
          return response;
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
      return null;
    }

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type Tax Document    
    /// </summary>
    [System.Web.Http.HttpPost]
    [System.Web.Http.Route("upload-tax-detail-document")]
    public async Task<APIResponse> UploadTaxDetailDocument()
    {

      var response = new APIResponse();
      var apiErrorList = new List<APIValidationMessage>();

      Singular.Documents.Document newDocument = await ConvertUploadedFileToSingularDocument<Singular.Documents.Document>();

      try
      {
        // Save Document to be used by another controller
        var doc = newDocument.Save();
        if (doc != null)
        {
          var investorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
          investorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.DocumentType.TaxDocument;
          investorDocument.DocumentID = doc.DocumentID;

          var save = investorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
          response.Success = save.Success;
          response.GUID = investorDocument.Guid;

          if (!save.Success)
          {
            if (save.Error != null)
            {
              throw save.Error;
            }

            APIHelpers.BuildErrorLists(apiErrorList, investorDocument);
            response.APIValidationMessageList = apiErrorList;
          }
          else
          {
            // Verify Document using This Is Me Method
            Singular.SystemSettings.General.ResetSettings<ET.Lib.SystemSettings.CodeFuncAPISettings>();
            if (!Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CodeFuncAPISettings>().BypassFicaSubmit)
            {
              try
              {
                ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(doc, (int)ET.Lib.CommonData.Enums.DocumentType.TaxDocument);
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
      return response;
    }
  }
}
