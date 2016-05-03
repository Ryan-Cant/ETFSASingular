Imports System.Net
Imports System.Net.Http

Public Class ResponseMediaFormatter
  Inherits Http.Formatting.MediaTypeFormatter

  Public Sub New()
    Me.SupportedMediaTypes.Add(New System.Net.Http.Headers.MediaTypeHeaderValue("text/json"))
    Me.SupportedMediaTypes.Add(New System.Net.Http.Headers.MediaTypeHeaderValue("application/json"))
  End Sub

  Public Overrides Function CanReadType(type As Type) As Boolean
    Return type Is GetType(APIResponse)
  End Function

  Public Overrides Function CanWriteType(type As Type) As Boolean
    Return type Is GetType(APIResponse)
  End Function

  'Public Overrides Async Function ReadFromStreamAsync(type As Type, readStream As IO.Stream, content As Http.HttpContent, formatterLogger As Http.Formatting.IFormatterLogger) As Threading.Tasks.Task(Of Object)
  'Return MyBase.ReadFromStreamAsync(type, readStream, content, formatterLogger)
  'Dim FileName As String = ""
  '  Dim FileBytes As Byte() = {}

  '  If Not content.IsMimeMultipartContent() Then

  '    FileBytes = Await content.ReadAsByteArrayAsync
  '    'FileName = HttpContext.Current.Request.Headers(FILENAME_HEADER)
  '    '
  '  Else

  '    Dim Parts = Await content.ReadAsMultipartAsync()
  '    Dim FileContent = Parts.Contents.First(Function(c) SupportedMediaTypes.Contains(c.Headers.ContentType))

  '    FileName = FileContent.Headers.ContentDisposition.FileName
  '    FileBytes = Await FileContent.ReadAsByteArrayAsync()

  '  End If

  '  If FileName = "" Then
  '    Throw New Exception("Missing Filename")
  '  End If

  '  FileName = IO.Path.GetFileName(FileName)

  '  Return New Singular.Documents.Document(FileName, FileBytes)

  'End Function

  Public Overrides Function WriteToStreamAsync(type As Type, value As Object, writeStream As IO.Stream, content As HttpContent, transportContext As TransportContext) As Threading.Tasks.Task

    If TypeOf value Is APIResponse AndAlso Not DirectCast(value, APIResponse).Success Then
      ''change responce code to 400
    Else
      ''????
      'Return writeStream.WriteAsync(
    End If

  End Function

End Class