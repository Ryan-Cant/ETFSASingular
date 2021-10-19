namespace ET.Api.Controllers
{
  using ET.Api.Library;
  using System;
  using System.Collections.Generic;
  using System.Collections.Specialized;
  using System.IO;
  using System.Net;
  using System.Net.Http;
  using System.Threading.Tasks;
  using System.Web.Http;
  using iText.Kernel.Pdf;
  using iText.Kernel.Utils;
  using System.Net.Http.Headers;
  using System.Drawing;
  using System.Drawing.Imaging;
  using System.Data;

  [RoutePrefix("api/document")]
  public class DocumentController : System.Web.Http.ApiController
  {

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type ID Document
    /// </summary>
    /// <param name="form"></param>
    [System.Web.Http.HttpPost]
    [Route("insert-id-document")]
    public async Task<APIResponse> InsertIDDocument()
    {
      _ = Request ?? throw new ArgumentNullException(nameof(Request));

      // Check if the request contains multipart/form-data.
      if (!Request.Content.IsMimeMultipartContent())
      {
        throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
      }

      var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());

      //access form data
      NameValueCollection formData = provider.FormData;

      //access files
      IList<HttpContent> files = provider.Files;

      //Example: reading a file's stream like below
      HttpContent uploadedFile = files[0];
      Stream stream = await uploadedFile.ReadAsStreamAsync();

      string IDNumber = provider.FormData.Keys[0] == "IDNo" ? provider.FormData[0] : throw new Exception("ID No not provided for");
      var IDType = provider.FormData.Keys[1] == "IDType" ? provider.FormData[1] : throw new Exception("ID Type not provided for");

      if(Int32.Parse(IDType) != 2)
      {
        var cProc = new Singular.CommandProc("[cmdProcs].[cmdRemoveOldInvestorIDDocuments]");
        cProc.Parameters.AddWithValue("@InvestorID", ET.Lib.Security.ETWebSecurity.CurrentIdentity().InvestorID);
        cProc.CommandType = CommandType.StoredProcedure;
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow;
        cProc = cProc.Execute();
      }

      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();
      var NewDocument = new Singular.Documents.Document();
      using (var memoryStream = new MemoryStream())
      {
        stream.CopyTo(memoryStream);
        NewDocument.Document = memoryStream.ToArray();
        NewDocument.DocumentName = uploadedFile.Headers.ContentDisposition.FileName.Trim('_');
        NewDocument.DocumentName = NewDocument.DocumentName.Trim('_');
      }

      try
      {
        // First Save Document
        var Doc = NewDocument.Save();
        if (Doc != null)
        {

          var Investor = ET.Lib.Investors.Investor.GetInvestor();
          Investor.ForeignInvestor = Int32.Parse(IDType) == 3 ? true : false;
          Investor.IDNo = IDNumber;
          Investor.IDTypeID = Int32.Parse(IDType) == 3 ? (int)ET.Lib.CommonData.Enums.IDType.IDBook : (int)ET.Lib.CommonData.Enums.IDType.Passport;

          var investorSave = Investor.TrySave(typeof(ET.Lib.Investors.InvestorList));

          if (investorSave.Success)
          {

            var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
            InvestorDocument.DocumentID = Doc.DocumentID;
            InvestorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.DocumentType.Identity;

            var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
            Response.Success = save.Success;
            Response.GUID = InvestorDocument.Guid;
            Response.AdditionalData = Doc.DocumentID.ToString();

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
                  //ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 1);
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
            throw new System.Web.HttpException((int)HttpStatusCode.NotFound, investorSave.ErrorText);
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

    [System.Web.Http.HttpGet]
    [Route("combine-id-card-documents")]
    public APIResponse combineIDCardDocuments([FromUri] int IDFront, int IDBack)
    {
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      var FrontDocument = Singular.Documents.Document.GetDocument(IDFront);
      var BackDocument = Singular.Documents.Document.GetDocument(IDBack);

      var NewDocument = new Singular.Documents.Document();

      if (MimeTypes.MimeTypeMap.GetMimeType(FrontDocument.DocumentName) != MimeTypes.MimeTypeMap.GetMimeType(BackDocument.DocumentName))
      {
        throw new Exception("Unable to combine pdf and jpeg files. Please ensure both uploads are of the same file type.");
      }

      string FrontDocumentName = FrontDocument.DocumentName.Replace(".pdf", "").Replace(".jpeg", "");
      string BackDocumentName = BackDocument.DocumentName.Replace(".pdf", "").Replace(".jpeg", "");

      if (FrontDocument.DocumentName.Contains(".pdf") || BackDocument.DocumentName.Contains(".pdf"))
      {
        NewDocument.Document = CombinePDFs(FrontDocument, BackDocument);
        NewDocument.DocumentName = FrontDocumentName + " " + BackDocumentName + ".pdf";
      }

      if (FrontDocument.DocumentName.Contains(".jpeg") || BackDocument.DocumentName.Contains(".jpeg"))
      {
        NewDocument.Document = CombineImages(FrontDocument.Document, BackDocument.Document);
        NewDocument.DocumentName = FrontDocumentName + " " + BackDocumentName + ".jpeg";
      }



      var Doc = NewDocument.Save();
      if (Doc != null)
      {

        var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
        InvestorDocument.DocumentID = Doc.DocumentID;
        InvestorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.IDType.IDBook;

        var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
        if (save.Success)
        {
          Response.AdditionalData = Doc.DocumentID.ToString();
          Response.Success = true;
          FrontDocument.DeleteSelfGeneric();
          BackDocument.DeleteSelfGeneric();
        }
        else
        {
          if (save.Error != null)
          {
            throw save.Error;
          }
          APIHelpers.BuildErrorLists(ApiErrorList, InvestorDocument);
          Response.APIValidationMessageList = ApiErrorList;
        }
      }
      return Response;
    }

    public byte[] CombinePDFs(Singular.Documents.Document FrontDocument, Singular.Documents.Document BackDocument)
    {
      try
      {

        using (MemoryStream Ms = new MemoryStream())
        using (PdfDocument Pdf = new PdfDocument(new PdfWriter(Ms).SetSmartMode(true)))
        {
          // Create reader from bytes
          using (MemoryStream MemoryStream = new MemoryStream(FrontDocument.Document))
          {
            // Create reader from bytes
            using (PdfReader Reader = new PdfReader(MemoryStream))
            {
              PdfDocument FrontCardDoc = new PdfDocument(Reader);
              FrontCardDoc.CopyPagesTo(1, FrontCardDoc.GetNumberOfPages(), Pdf);
            }
          }

          // Create reader from bytes
          using (MemoryStream MemoryStream = new MemoryStream(BackDocument.Document))
          {
            // Create reader from bytes
            using (PdfReader Reader = new PdfReader(MemoryStream))
            {
              PdfDocument BackCardDocument = new PdfDocument(Reader);
              BackCardDocument.CopyPagesTo(1, BackCardDocument.GetNumberOfPages(), Pdf);
            }
          }

          // Close pdf
          Pdf.Close();

          // Return array
          return Ms.ToArray();
        }

      }
      catch (Exception ex)
      {

        throw new Exception(ex.InnerException.ToString());
      }
    }

    private byte[] CombineImages(byte[] DocumentFront, byte[] DocumentBack)
    {
      byte[] mergedImageData = new byte[0];
      using (var msBase = new MemoryStream(DocumentBack))
      {
        System.Drawing.Image imgBase = System.Drawing.Image.FromStream(msBase);
        Graphics gBase = Graphics.FromImage(imgBase);
        using (var msInfo = new MemoryStream(DocumentFront))
        {
          Image imgInfo = Image.FromStream(msInfo);
          Graphics gInfo = Graphics.FromImage(imgInfo);
          gBase.DrawImage(imgInfo, new Point(0, 0));
          MemoryStream mergedImageStream = new MemoryStream();
          imgBase.Save(mergedImageStream, ImageFormat.Png);
          mergedImageData = mergedImageStream.ToArray();
          mergedImageStream.Close();
        }
      }
      return mergedImageData;
    }

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type ID Document
    /// </summary>
    /// <param name="form"></param>
    [System.Web.Http.HttpPost]
    [Route("upload-proof-of-address")]
    public async Task<APIResponse> UploadProofOfAddress()
    {
      _ = Request ?? throw new ArgumentNullException(nameof(Request));

      // Check if the request contains multipart/form-data.
      if (!Request.Content.IsMimeMultipartContent())
      {
        throw new HttpResponseException(HttpStatusCode.UnsupportedMediaType);
      }

      var provider = await Request.Content.ReadAsMultipartAsync<InMemoryMultipartFormDataStreamProvider>(new InMemoryMultipartFormDataStreamProvider());

      //access form data
      NameValueCollection formData = provider.FormData;

      //access files
      IList<HttpContent> files = provider.Files;

      //Example: reading a file's stream like below
      HttpContent uploadedFile = files[0];
      Stream stream = await uploadedFile.ReadAsStreamAsync();

      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();
      var NewDocument = new Singular.Documents.Document();
      using (var memoryStream = new MemoryStream())
      {
        stream.CopyTo(memoryStream);
        NewDocument.Document = memoryStream.ToArray();
        NewDocument.DocumentName = uploadedFile.Headers.ContentDisposition.FileName.Trim('_');
        NewDocument.DocumentName = NewDocument.DocumentName.Trim('_');
      }

      try
      {
        // First Save Document
        var Doc = NewDocument.Save();
        if (Doc != null)
        {

          var Investor = ET.Lib.Investors.Investor.GetInvestor();

          var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
          InvestorDocument.DocumentID = Doc.DocumentID;
          InvestorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.DocumentType.ProofOfAddress;

          var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
          Response.Success = save.Success;
          Response.GUID = InvestorDocument.Guid;
          Response.AdditionalData = Doc.DocumentID.ToString();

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
                //ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 1);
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

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type Proof of Residence Document
    /// </summary>
    /// <param name="document"></param>
    [System.Web.Http.HttpPost]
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
                { }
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
    [System.Web.Http.HttpGet]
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