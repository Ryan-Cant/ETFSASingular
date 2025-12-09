Imports System.IO
Imports System.Net
Imports ET.Lib.API
Imports ET.Lib.RequestModels
Imports ET.Lib.ResponseModels
Imports Newtonsoft.Json

Public Class KYCDDClient

  Private ReadOnly KYCDDAPIKey As String
  Private ReadOnly BaseUri As String

  Public Sub New()
    Me.KYCDDAPIKey = System.Configuration.ConfigurationManager.AppSettings("KYCDDApiKey")
    Me.BaseUri = System.Configuration.ConfigurationManager.AppSettings("KYCDDBaseUri")
  End Sub

  Public Function InsertClient(InsertClientRequest As InsertClientRequest, WorkflowID As String) As InsertClientResponse

    Dim RequestBody = JsonConvert.SerializeObject(InsertClientRequest)

    Dim Request = Me.CreateHttpRequest(HttpWebRequestType.POST, $"/client/{WorkflowID}/insert", RequestBody).GetResponse()

    Using ResponseStream = Request.GetResponseStream()
      Using sr As New IO.StreamReader(ResponseStream)
        Dim Result As String = sr.ReadToEnd
        Return JsonConvert.DeserializeObject(Of InsertClientResponse)(Result)
      End Using
    End Using

  End Function

  Public Function GetClientURL(ClientURLRequest As ClientURLRequest, WorkflowID As String) As ClientURLResponse

    Dim RequestBody = JsonConvert.SerializeObject(ClientURLRequest)

    Dim Request = Me.CreateHttpRequest(HttpWebRequestType.POST, $"/client/{WorkflowID}/get_url", RequestBody).GetResponse()

    Using ResponseStream = Request.GetResponseStream()
      Using sr As New IO.StreamReader(ResponseStream)
        Dim Result As String = sr.ReadToEnd
        Return JsonConvert.DeserializeObject(Of ClientURLResponse)(Result)
      End Using
    End Using

  End Function

  Public Function GetClientDocuments(ClientDocumentRequest As ClientDocumentRequest) As ClientDocumentsResponse

    Dim RequestBody = JsonConvert.SerializeObject(ClientDocumentRequest)

    Dim Request = Me.CreateHttpRequest(HttpWebRequestType.POST, $"/client_doc/get", RequestBody).GetResponse()

    Using ResponseStream = Request.GetResponseStream()
      Using sr As New IO.StreamReader(ResponseStream)
        Dim Result As String = sr.ReadToEnd
        Return JsonConvert.DeserializeObject(Of ClientDocumentsResponse)(Result)
      End Using
    End Using

  End Function

  Private Function CreateHttpRequest(RequestType As ET.Lib.API.HttpWebRequestType, RequestUri As String, RequestBody As String) As HttpWebRequest

    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

    Dim request As HttpWebRequest

    request = WebRequest.Create(String.Concat(Me.BaseUri, RequestUri))
    request.Headers.Add("Authorization", Me.KYCDDAPIKey)
    request.Method = RequestType
    request.ContentType = "application/json"

    If Not String.IsNullOrEmpty(RequestBody) Then
      Using streamWriter As New StreamWriter(request.GetRequestStream())
        streamWriter.Write(RequestBody)
        streamWriter.Flush()
        streamWriter.Close()
      End Using
    End If

    Return request
  End Function

End Class