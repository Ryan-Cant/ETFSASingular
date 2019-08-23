Imports Newtonsoft.Json
Imports System.Net
Imports System.Net.Http

Public Class ResponseMediaFormatter
  Inherits Http.Formatting.MediaTypeFormatter

  Public Sub New()
    SupportedMediaTypes.Add(New System.Net.Http.Headers.MediaTypeHeaderValue("text/json"))
    SupportedMediaTypes.Add(New System.Net.Http.Headers.MediaTypeHeaderValue("application/json"))
    SupportedMediaTypes.Add(New Headers.MediaTypeHeaderValue("image/jpeg"))
  End Sub

  Public Overrides Function CanReadType(type As Type) As Boolean
    Return False
  End Function

  Public Overrides Function CanWriteType(type As Type) As Boolean
    Return type Is GetType(APIResponse)
  End Function

  Public Overrides Function WriteToStreamAsync(type As Type, value As Object, writeStream As IO.Stream, content As HttpContent, transportContext As TransportContext) As Threading.Tasks.Task

    If TypeOf value Is APIResponse AndAlso Not DirectCast(value, APIResponse).Success Then
      HttpContext.Current.Response.StatusCode = 400
    End If

    'Dim a = content.

    Dim jsonFormatter As System.Net.Http.Formatting.JsonMediaTypeFormatter = System.Web.Http.GlobalConfiguration.Configuration.Formatters.Where(Function(f) TypeOf f Is System.Net.Http.Formatting.JsonMediaTypeFormatter).FirstOrDefault

    Return jsonFormatter.WriteToStreamAsync(type, value, writeStream, content, transportContext)

  End Function

End Class