namespace ET.Api
{
  using System;
  using System.Linq;
  using System.Net;
  using System.Net.Http;

  public class FileMediaFormatter : System.Net.Http.Formatting.MediaTypeFormatter
  {
    private const string FILENAME_HEADER = "X_FILENAME";

    public FileMediaFormatter()
    {
      this.SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream"));
      this.SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("multipart/form-data"));
      this.SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg"));
    }

    public override bool CanReadType(Type type)
    {
      return type == typeof(Singular.Documents.Document);
    }

    public override bool CanWriteType(Type type)
    {
      return type == typeof(Singular.Documents.Document);
    }

    public override async System.Threading.Tasks.Task<object> ReadFromStreamAsync(Type type, System.IO.Stream readStream, HttpContent content, System.Net.Http.Formatting.IFormatterLogger formatterLogger)
    {
      string FileName = "";
      var FileBytes = Array.Empty<byte>();

      if (!content.IsMimeMultipartContent())
      {

        FileBytes = await content.ReadAsByteArrayAsync();
        FileName = System.Web.HttpContext.Current.Request.Headers[FILENAME_HEADER];
      }
      else
      {
        var Parts = await content.ReadAsMultipartAsync();
        var FileContent = Parts.Contents.First(c => this.SupportedMediaTypes.Contains(c.Headers.ContentType));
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
        throw new System.Web.HttpException((int)HttpStatusCode.RequestEntityTooLarge, "File Too Large, file must be less than 5MB");
      }

      // Verify file type against supported list, using binary file check for Mime type.
      string MimeType = ET.Lib.MimeTypeHandler.GetMimeFromFileBytes(FileBytes);
      if (!ET.Lib.MimeTypeHandler.CheckAllowedFileType(MimeType))
      {
        throw new System.Web.HttpException((int)HttpStatusCode.UnsupportedMediaType, "File type not supported, please upload a file from the supported file list.");
      }

      return new Singular.Documents.Document(FileName, FileBytes);
    }

    public override System.Threading.Tasks.Task WriteToStreamAsync(Type type, object value, System.IO.Stream writeStream, HttpContent content, TransportContext transportContext)
    {
      Singular.Documents.Document Doc = (Singular.Documents.Document)value;
      System.Web.HttpContext.Current.Response.Headers.Add(FILENAME_HEADER, Doc.DocumentName);
      System.Web.HttpContext.Current.Response.ContentType = Singular.Web.WebServices.FileDownloadHandler.GetMimeType(Doc.DocumentName);
      return writeStream.WriteAsync(Doc.Document, 0, Doc.Document.Length);
    }
  }
}