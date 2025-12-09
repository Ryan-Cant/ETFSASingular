namespace ET.Api.Controllers
{
  using System;
  using System.Collections.Generic;
  using System.IO;
  using System.Linq;
  using System.Net;
  using System.Net.Http;
  using System.Net.Http.Headers;
  using System.Threading.Tasks;
  using System.Web.Http;
  using ET.Api.Library;
  using ET.Api.Models;
  using ET.Lib.Documents;
  using Singular.Rules;

  [RoutePrefix("api/document")]
  public class DocumentController : ApiController
  {
    /// <summary>
    /// Inserts a document, and returns the document id.
    /// </summary>
    /// <returns>Document id.</returns>
    [HttpPost]
    [Route("investor-document")]
    public async Task<int> UploadInvestorDocument([FromUri] int investorId)
    {
      ET.Lib.Security.ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorId);

      var document = await this.ConvertUploadedFileToSingularDocument<InvestorDocumentFile>().ConfigureAwait(false);
      document.InvestorId = investorId;

      var documentId = document.Save().DocumentID;

      return documentId;
    }

    /// <summary>
    /// Gets an investor document.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [Route("investor-document")]
    public HttpResponseMessage GetInvestorDocument([FromUri] Models.Enums.DocumentType documentType, [FromUri] int investorId)
    {
      ET.Lib.Security.ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorId);

      var file = Models.Investors.InvestorFile.FetchLatest(investorId, documentType);

      return ConvertDocumentToResponse(file.Document, file.DocumentName, isAttachment: true, false);
    }

    /// <summary>
    /// Gets an investor document by ID
    /// </summary>
    [HttpGet]
    [Route("investor-document")]
    public HttpResponseMessage GetInvestorDocumentById([FromUri] int documentID, [FromUri] int investorId)
    {
      ET.Lib.Security.ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorId);

      var file = Models.Investors.InvestorFile.FetchDocument(investorId, documentID, (int)DocumentType.Investor);

      return ConvertDocumentToResponse(file.Document, file.DocumentName, isAttachment: true, false);
    }

    private async Task<TDocument> ConvertUploadedFileToSingularDocument<TDocument>()
      where TDocument : Singular.Documents.Document, new()
    {
      // check if there is a request.
      _ = this.Request ?? throw new ArgumentNullException(nameof(this.Request));

      // Check if the request contains multipart/form-data.
      if (!this.Request.Content.IsMimeMultipartContent())
      {
        throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
      }

      var provider = await this.Request.Content.ReadAsMultipartAsync(new InMemoryMultipartFormDataStreamProvider());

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
      return ConvertDocumentToResponse(document.Document, document.DocumentName, isAttachment);
    }

    public static HttpResponseMessage ConvertDocumentToResponse(byte[] documentData, string documentName, bool isAttachment, bool isCached = true)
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

      if (isCached)
      {
        result.Headers.CacheControl = new CacheControlHeaderValue();
        result.Headers.CacheControl.Public = true;
        result.Headers.CacheControl.MaxAge = TimeSpan.FromDays(180d);
      }

      return result;
    }

    [HttpGet]
    [Route("instrument-provider-image")]
    [AllowAnonymous]
    public HttpResponseMessage GetInstrumentProviderImage([FromUri] int instrumentProviderId)
    {
      if (Lib.CommonData.Lists.InstrumentProviderList.Index.TryGetValue(instrumentProviderId, out var instrumentProvider))
      {
        var image = DocumentHelper.GetDocumentUnchecked(instrumentProvider.ImageID.Value);
        var imageStream = new MemoryStream(image.Document);
        var result = new HttpResponseMessage(HttpStatusCode.OK);

        result.Content = new StreamContent(imageStream);
        result.Content.Headers.ContentType = new MediaTypeHeaderValue(Singular.Web.WebServices.FileDownloadHandler.GetMimeType(image.DocumentName));
        result.Headers.CacheControl = new CacheControlHeaderValue();
        result.Headers.CacheControl.Public = true;
        result.Headers.CacheControl.MaxAge = TimeSpan.FromDays(180d);

        return result;
      }
      else
      {
        return this.Request.CreateResponse(HttpStatusCode.BadRequest, "Instrument provider not found.");
      }
    }

    /// <summary>
    /// Returns Maintenance Document of a specific Type ID
    /// This is used for maintenance documents that only investors/ admins can access
    /// </summary>
    [HttpGet]
    [Route("maintenance-document")]
    public HttpResponseMessage GetMaintenanceDocument([FromUri] int MaintenanceDocTypeID)
    {
      _ = MaintenanceDocTypeID == 0 ? throw new Exception("Missing maintenane doc type") : "";

      return this.GetValidatedMaintenanceDocument(MaintenanceDocTypeID);
    }

    /// <summary>
    /// Returns Maintenance Document of a specific Type ID
    /// Checks to see if the document requested in valid for public consumption
    /// </summary>
    [HttpGet]
    [Route("public-maintenance-document")]
    [AllowAnonymous]
    public HttpResponseMessage GetPublicMaintenanceDocument([FromUri] int MaintenanceDocTypeID)
    {
      _ = MaintenanceDocTypeID == 0 ? throw new Exception("Missing maintenane doc type") : "";

      _ = ET.Lib.CommonData.Lists.ROMaintenanceDocTypeList.FirstOrDefault(c => c.MaintenanceDocTypeID == MaintenanceDocTypeID && c.PublicInd) ?? throw new Exception("Invalid maintenance document type");

      return this.GetValidatedMaintenanceDocument(MaintenanceDocTypeID);
    }

    /// <summary>
    /// Fetches the valid maintenance document based on the maintenance document type id supplied
    /// </summary>

    private HttpResponseMessage GetValidatedMaintenanceDocument(int MaintenanceDocTypeID)
    {
      var maintenanceDocumentList = ET.Lib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList(MaintenanceDocTypeID);
      var maintDoc = maintenanceDocumentList.Single();

      var doc = DocumentHelper.GetDocumentUnchecked((int)maintDoc.DocumentID) ??
        throw new System.Web.HttpException((int)HttpStatusCode.Gone, $"Maintenance document not found for MaintenanceDocumentTypeID {MaintenanceDocTypeID}.");

      return this.Request.CreateResponse(HttpStatusCode.OK, doc, new FileMediaFormatter());
    }

    /// <summary>
    /// Returns a trade debit order mandate document
    /// </summary>
    [HttpGet]
    [Route("investor-document")]
    public HttpResponseMessage GetTradeDebitOrderMandateDocument([FromUri] string ContractNo, string selfLink, int investorId)
    {
      var investorInfo = ET.Lib.Security.ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(investorId);

      _ = selfLink == "" ? throw new Exception("self link not found") : "";

      var TradeDebitOrderMandate = new ET.Reports.InvestorReports.DebitOrderMandate(ContractNo, selfLink, investorInfo.IDNo);

      var ms = TradeDebitOrderMandate.GetDocumentFile(Singular.Reporting.ReportDocumentType.PDF);

      return ConvertDocumentToResponse(ms.FileStream.ToArray(), ms.FileName, true);
    }
  }
}