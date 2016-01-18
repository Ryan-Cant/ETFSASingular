Imports System.Net
Imports System.Net.Http

Public Class FileMediaFormatter
  Inherits Http.Formatting.MediaTypeFormatter

  Public Sub New()
    SupportedMediaTypes.Add(New Http.Headers.MediaTypeHeaderValue("application/octet-stream"))
    SupportedMediaTypes.Add(New Http.Headers.MediaTypeHeaderValue("multipart/form-data"))
  End Sub

  Public Overrides Function CanReadType(type As Type) As Boolean
    Return type Is GetType(Singular.Documents.TemporaryDocument)
  End Function

  Public Overrides Function CanWriteType(type As Type) As Boolean
    Return False
  End Function

  Public Overrides Async Function ReadFromStreamAsync(type As Type, readStream As IO.Stream, content As Http.HttpContent, formatterLogger As Http.Formatting.IFormatterLogger) As Threading.Tasks.Task(Of Object)

    Dim FileName As String = ""
    Dim FileBytes As Byte() = {}

    If Not content.IsMimeMultipartContent() Then

      FileBytes = Await content.ReadAsByteArrayAsync
      FileName = HttpContext.Current.Request.Headers("X_FILENAME")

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

    Return New Singular.Documents.TemporaryDocument(FileName, FileBytes)



  End Function

End Class