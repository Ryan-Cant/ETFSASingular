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
  using Microsoft.AspNetCore.Mvc;
  using System.Reflection.Metadata;
  using Utf8Json.Internal;

  [RoutePrefix("api/document")]
  public class DocumentController : System.Web.Http.ApiController
  {

    /// <summary>
    /// Inserts the supplied document and creates an Investor Document of Type ID Document
    /// </summary>
    [System.Web.Http.HttpPost]
    [System.Web.Http.Route("insert-id-document")]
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

      var response = new APIResponse();
      var apiErrorList = new List<APIValidationMessage>();
      var newDocument = new Singular.Documents.Document();
      using (var memoryStream = new MemoryStream())
      {
        stream.CopyTo(memoryStream);
        newDocument.Document = memoryStream.ToArray();
        newDocument.DocumentName = uploadedFile.Headers.ContentDisposition.FileName.Trim('_');
        newDocument.DocumentName = newDocument.DocumentName.Trim('_');
      }

      try
      {
        // First Save Document
        var Doc = newDocument.Save();
        if (Doc != null)
        {
          var Investor = ET.Lib.Investors.Investor.GetInvestor();
          Investor.ForeignInvestor = Int32.Parse(IDType) == (int)ET.Lib.CommonData.Enums.IDType.Passport ? true : false;
          Investor.IDNo = IDNumber;
          Investor.IDTypeID = Int32.Parse(IDType);

          var investorSave = Investor.TrySave(typeof(ET.Lib.Investors.InvestorList));

          if (investorSave.Success)
          {

            var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
            InvestorDocument.DocumentID = Doc.DocumentID;
            InvestorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.DocumentType.Identity;

            var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
            response.Success = save.Success;
            response.GUID = InvestorDocument.Guid;
            response.AdditionalData = Doc.DocumentID.ToString();

            if (!save.Success)
            {
              if (save.Error != null)
              {
                throw save.Error;
              }

              APIHelpers.BuildErrorLists(apiErrorList, InvestorDocument);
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
                  if (Investor.IDTypeID != (int)ET.Lib.CommonData.Enums.IDType.IDCard)
                  {
                    ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, (int)ET.Lib.CommonData.Enums.DocumentType.Identity);
                  }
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

      return response;
    }

    [System.Web.Http.HttpGet]
    [System.Web.Http.Route("combine-id-card-documents")]
    public APIResponse combineIDCardDocuments([FromUri] int IDFront, int IDBack)
    {
      var response = new APIResponse();
      var apiErrorList = new List<APIValidationMessage>();

      var frontDocument = Singular.Documents.Document.GetDocument(IDFront);
      var backDocument = Singular.Documents.Document.GetDocument(IDBack);

      var newDocument = new Singular.Documents.Document();

      if (MimeTypes.MimeTypeMap.GetMimeType(frontDocument.DocumentName) != MimeTypes.MimeTypeMap.GetMimeType(backDocument.DocumentName))
      {
        throw new Exception("Unable to combine pdf and jpeg files. Please ensure both uploads are of the same file type.");
      }

      string frontDocumentName = frontDocument.DocumentName.Replace(".pdf", "").Replace(".jpeg", "");
      string backDocumentName = backDocument.DocumentName.Replace(".pdf", "").Replace(".jpeg", "");

      if (frontDocument.DocumentName.Contains(".pdf") || backDocument.DocumentName.Contains(".pdf"))
      {
        newDocument.Document = CombinePDFs(frontDocument, backDocument);
        newDocument.DocumentName = frontDocumentName + " " + backDocumentName + ".pdf";
      }

      if (frontDocument.DocumentName.Contains(".jpeg") || backDocument.DocumentName.Contains(".jpeg"))
      {

        List<byte[]> Documents = new List<byte[]> { frontDocument.Document, backDocument.Document };
        newDocument.Document = CombineImages(Documents);
        newDocument.DocumentName = frontDocumentName + " " + backDocumentName + ".jpeg";
      }

      var Doc = newDocument.Save();
      if (Doc != null)
      {

        var InvestorDocument = ET.Lib.Investors.InvestorDocument.NewInvestorDocument();
        InvestorDocument.DocumentID = Doc.DocumentID;
        InvestorDocument.DocumentTypeID = (int)ET.Lib.CommonData.Enums.IDType.IDBook;

        var save = InvestorDocument.TrySave(typeof(ET.Lib.Investors.InvestorDocumentList));
        if (save.Success)
        {
          response.AdditionalData = Doc.DocumentID.ToString();
          response.Success = true;
          frontDocument.DeleteSelfGeneric();
          backDocument.DeleteSelfGeneric();

          // Verify Document using This Is Me Method
          Singular.SystemSettings.General.ResetSettings<ET.Lib.SystemSettings.CodeFuncAPISettings>();
          if (!Singular.SystemSettings.General.GetSystemSetting<ET.Lib.SystemSettings.CodeFuncAPISettings>().BypassFicaSubmit)
          {
            try
            {
              ET.Lib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, (int)ET.Lib.CommonData.Enums.DocumentType.Identity);
            }
            catch (Exception)
            {
              throw new System.Web.HttpException((int)HttpStatusCode.InternalServerError, "Automated FICA Verification Failed: Please Contact the call center for manual document verification.");
            }
          }

        }
        else
        {
          if (save.Error != null)
          {
            throw save.Error;
          }
          APIHelpers.BuildErrorLists(apiErrorList, InvestorDocument);
          response.APIValidationMessageList = apiErrorList;
        }
      }
      return response;
    }

    public static byte[] ImageToByteArray(Image img)
    {
      using (var stream = new MemoryStream())
      {
        img.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
        return stream.ToArray();
      }
    }

    // combines two pdfs into one
    public byte[] CombinePDFs(Singular.Documents.Document FrontDocument, Singular.Documents.Document BackDocument)
    {
      try
      {

        using (MemoryStream ms = new MemoryStream())
        using (PdfDocument pdf = new PdfDocument(new PdfWriter(ms).SetSmartMode(true)))
        {
          // Create reader from bytes
          using (MemoryStream memoryStream = new MemoryStream(FrontDocument.Document))
          {
            // Create reader from bytes
            using (PdfReader Reader = new PdfReader(memoryStream))
            {
              PdfDocument frontCardDoc = new PdfDocument(Reader);
              frontCardDoc.CopyPagesTo(1, frontCardDoc.GetNumberOfPages(), pdf);
            }
          }

          // Create reader from bytes
          using (MemoryStream memoryStream = new MemoryStream(BackDocument.Document))
          {
            // Create reader from bytes
            using (PdfReader reader = new PdfReader(memoryStream))
            {
              PdfDocument backCardDocument = new PdfDocument(reader);
              backCardDocument.CopyPagesTo(1, backCardDocument.GetNumberOfPages(), pdf);
            }
          }

          // Close pdf
          pdf.Close();

          // Return array
          return ms.ToArray();
        }

      }
      catch (Exception ex)
      {

        throw new Exception(ex.InnerException.ToString());
      }
    }

    // Combines a list of images into a single image
    private byte[] CombineImages(List<byte[]> Documents)
    {

      List<System.Drawing.Bitmap> images = new List<System.Drawing.Bitmap>();
      System.Drawing.Bitmap finalImage = null;

      try
      {
        int width = 0;
        int height = 0;

        foreach (byte[] image in Documents)
        {

          var msInfo = new MemoryStream(image);
          //create a Bitmap from the file and add it to the list
          System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(msInfo);

          //update the size of the final bitmap
          width += bitmap.Width;
          height = bitmap.Height > height ? bitmap.Height : height;

          images.Add(bitmap);
        }

        //create a bitmap to hold the combined image
        finalImage = new System.Drawing.Bitmap(width, height);

        //get a graphics object from the image so we can draw on it
        using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(finalImage))
        {
          //set background color
          g.Clear(System.Drawing.Color.Black);

          //go through each image and draw it on the final image
          int offset = 0;
          foreach (System.Drawing.Bitmap image in images)
          {
            g.DrawImage(image,
              new System.Drawing.Rectangle(offset, 0, image.Width, image.Height));
            offset += image.Width;
          }
        }
        return ImageToByteArray(finalImage);
      }
      catch (Exception ex)
      {
        if (finalImage != null)
          finalImage.Dispose();

        throw ex;
      }
      finally
      {
        //clean up memory
        foreach (System.Drawing.Bitmap image in images)
        {
          image.Dispose();
        }
      }

    }
    // Converts an uploaded request into a Singular Document and removes the unapproved linked document type
    public async Task<Singular.Documents.Document> ConvertUploadedFileToSingularDocument()
    {
      // check if there is a request.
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
      var newDocument = new Singular.Documents.Document();
      using (var memoryStream = new MemoryStream())
      {
        stream.CopyTo(memoryStream);
        newDocument.Document = memoryStream.ToArray();
        newDocument.DocumentName = uploadedFile.Headers.ContentDisposition.FileName.Trim('_');
        newDocument.DocumentName = newDocument.DocumentName.Trim('_');
      }

      return newDocument;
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

      Singular.Documents.Document newDocument = await ConvertUploadedFileToSingularDocument();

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

      var maintenanceDocumentList = ET.Lib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList();
      var maintDoc = maintenanceDocumentList.GetItemByMaintenanceDocumentTypeID(MaintenanceDocTypeID);

      var doc = Singular.Documents.Document.GetDocument((int)maintDoc.DocumentID) ??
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

        Singular.Documents.Document newDocument = await ConvertUploadedFileToSingularDocument();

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
      _ = Request ?? throw new ArgumentNullException(nameof(Request));

      // Check if the request contains multipart/form-data.
      var Response = new APIResponse();
      var ApiErrorList = new List<APIValidationMessage>();

      Singular.Documents.Document NewDocument = await ConvertUploadedFileToSingularDocument();
      RemoveOldDocument((int)ET.Lib.CommonData.Enums.DocumentType.TaxDocument);

      try
      {
        // Save Document to be used by another controller
        var Doc = NewDocument.Save();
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
  }
}
