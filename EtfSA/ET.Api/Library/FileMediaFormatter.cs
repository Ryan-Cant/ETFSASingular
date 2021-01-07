namespace ET.Api
{
  using Microsoft.AspNetCore.Http;
  using System;
  using System.Linq;
  using System.Net;
  using System.Net.Http;

  public class FileMediaFormatter : System.Net.Http.Formatting.MediaTypeFormatter
  {
    private const string FILENAME_HEADER = "X_FILENAME";
    private IHttpContextAccessor httpContextAccessor;
    public FileMediaFormatter()
    {
      SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream"));
      SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("multipart/form-data"));
      SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg"));
      // SupportedMediaTypes.Add(New Http.Headers.MediaTypeHeaderValue("text/html"))
      httpContextAccessor = new HttpContextAccessor();
    }

    public override bool CanReadType(Type type)
    {
      return ReferenceEquals(type, typeof(Singular.Documents.Document));
    }

    public override bool CanWriteType(Type type)
    {
      return ReferenceEquals(type, typeof(Singular.Documents.Document));
    }

    public override async System.Threading.Tasks.Task<object> ReadFromStreamAsync(Type type, System.IO.Stream readStream, HttpContent content, System.Net.Http.Formatting.IFormatterLogger formatterLogger)
    {
      string FileName = "";
      var FileBytes = Array.Empty<byte>();
      if (!content.IsMimeMultipartContent())
      {

        FileBytes = await content.ReadAsByteArrayAsync();
        FileName = httpContextAccessor.HttpContext.Request.Headers[FILENAME_HEADER];
      }
      else
      {
        var Parts = await content.ReadAsMultipartAsync();
        var FileContent = Parts.Contents.First(c => SupportedMediaTypes.Contains(c.Headers.ContentType));
        FileName = FileContent.Headers.ContentDisposition.FileName;
        FileBytes = await FileContent.ReadAsByteArrayAsync();
      }

      if (string.IsNullOrEmpty(FileName))
      {
        throw new Exception("Missing Filename");
      }

      FileName = System.IO.Path.GetFileName(FileName);

      // Check max file size is less than maximum allowed size (20MB)
      if (FileBytes.Length > 20971520)
      {
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.RequestEntityTooLarge}. File Too Large, file must be less than 5MB");
      }

      // Verify file type against supported list, using binary file check for Mime type.
      string MimeType = ETLib.MimeTypeHandler.getMimeFromFileBytes(FileBytes);
      if (!ETLib.MimeTypeHandler.CheckAllowedFileType(MimeType))
      {
        throw new BadHttpRequestException($"Status Code: {(int)HttpStatusCode.UnsupportedMediaType}. File type not supported, please upload a file from the supported file list.");
      }

      return new Singular.Documents.Document(FileName, FileBytes);
    }

    public override System.Threading.Tasks.Task WriteToStreamAsync(Type type, object value, System.IO.Stream writeStream, HttpContent content, TransportContext transportContext)
    {
      Singular.Documents.Document Doc = (Singular.Documents.Document)value;
      content.Headers.Add(FILENAME_HEADER, Doc.DocumentName);
      content.Headers.Add("ContentType", Singular.Web.WebServices.FileDownloadHandler.GetMimeType(Doc.DocumentName));
      return writeStream.WriteAsync(Doc.Document, 0, Doc.Document.Length);
    }
  }
}