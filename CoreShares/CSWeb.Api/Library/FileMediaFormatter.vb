Imports System.Net
Imports System.Net.Http

Public Class FileMediaFormatter
  Inherits Http.Formatting.MediaTypeFormatter

  Const FILENAME_HEADER = "X_FILENAME"

  Public Sub New()
    SupportedMediaTypes.Add(New Http.Headers.MediaTypeHeaderValue("application/octet-stream"))
    SupportedMediaTypes.Add(New Http.Headers.MediaTypeHeaderValue("multipart/form-data"))
    'SupportedMediaTypes.Add(New Http.Headers.MediaTypeHeaderValue("text/html"))
  End Sub

  Public Overrides Function CanReadType(type As Type) As Boolean
    Return type Is GetType(Singular.Documents.Document)
  End Function

  Public Overrides Function CanWriteType(type As Type) As Boolean
    Return type Is GetType(Singular.Documents.Document)
  End Function

  Public Overrides Async Function ReadFromStreamAsync(type As Type, readStream As IO.Stream, content As Http.HttpContent, formatterLogger As Http.Formatting.IFormatterLogger) As Threading.Tasks.Task(Of Object)

    Dim FileName As String = ""
    Dim FileBytes As Byte() = {}

    If Not content.IsMimeMultipartContent() Then

      FileBytes = Await content.ReadAsByteArrayAsync
      FileName = HttpContext.Current.Request.Headers(FILENAME_HEADER)

    Else

      Dim Parts = Await content.ReadAsMultipartAsync()
      Dim FileContent = Parts.Contents.First(Function(c) SupportedMediaTypes.Contains(c.Headers.ContentType))

      FileName = FileContent.Headers.ContentDisposition.FileName
      FileBytes = Await FileContent.ReadAsByteArrayAsync()

    End If

    If FileName = "" Then
      Throw New Exception("Missing Filename")
    End If

    FileName = IO.Path.GetFileName(FileName)

    'Check max file size is less than maximum allowed size (5BM)
    If FileBytes.Length > 5242880 Then
      Throw New HttpException(HttpStatusCode.RequestEntityTooLarge, "File Too Large, file must be less than 5MB")
    End If

    'Verify file type against supported list, using binary file check for Mime type.
    Dim MimeType = CSLib.MimeTypeHandler.getMimeFromFileBytes(FileBytes)
    If Not CSLib.MimeTypeHandler.CheckAllowedFileType(MimeType) Then
      Throw New HttpException(HttpStatusCode.UnsupportedMediaType, "File type not supported, please upload a file from the supported file list.")
    End If

    '' Check that extension matches mime type
    'Dim FileExtensionMimeType = Singular.Web.WebServices.FileDownloadHandler.GetMimeType(FileName)
    'If FileExtensionMimeType <> MimeType Then
    '  Throw New HttpException(HttpStatusCode.UnsupportedMediaType, "File type does not match file, please ensure that this file is in the correct format.")
    'End If

    Return New Singular.Documents.Document(FileName, FileBytes)

  End Function

  Public Overrides Function WriteToStreamAsync(type As Type, value As Object, writeStream As IO.Stream, content As HttpContent, transportContext As TransportContext) As Threading.Tasks.Task

    Dim Doc As Singular.Documents.Document = value
    HttpContext.Current.Response.Headers.Add(FILENAME_HEADER, Doc.DocumentName)

    HttpContext.Current.Response.ContentType = Singular.Web.WebServices.FileDownloadHandler.GetMimeType(Doc.DocumentName)

    Return writeStream.WriteAsync(Doc.Document, 0, Doc.Document.Length)

  End Function

End Class