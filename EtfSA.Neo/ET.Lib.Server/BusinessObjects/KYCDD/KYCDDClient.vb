Imports System.Net
Imports System.Net.Http
Imports System.Threading.Tasks
Imports ET.Lib.API
Imports ET.Lib.RequestModels
Imports Newtonsoft.Json

Public Class KYCDDClient

  Private ReadOnly KYCDDAPIKey As String
  Private ReadOnly RequestUri As String

  Public Sub New(RequestUri As String)
    Me.KYCDDAPIKey = "7b34dc99-6b85-4da9-878b-f10df4b437c7" 'TODO: Fetch from WebConfig
    Me.RequestUri = RequestUri
  End Sub

  Public Function InsertClient(InsertClientRequest As InsertClientRequest) As InsertClientResponse

    Dim RequestBody = JsonConvert.SerializeObject(InsertClientRequest)

    Dim Request = CreateHttpRequest(HttpWebRequestType.POST).GetResponse()

    Using ResponseStream = Request.GetResponseStream()
      Using sr As New IO.StreamReader(ResponseStream)
        Dim Result As String = sr.ReadToEnd
        Return JsonConvert.DeserializeObject(Of InsertClientResponse)(Result)
      End Using
    End Using

  End Function

  Public Function GetClientURL(ClientURLRequest As ClientURLRequest) As ClientURLResponse

    Dim RequestBody = JsonConvert.SerializeObject(ClientURLRequest)

    Dim Request = CreateHttpRequest(HttpWebRequestType.POST).GetResponse()

    Using ResponseStream = Request.GetResponseStream()
      Using sr As New IO.StreamReader(ResponseStream)
        Dim Result As String = sr.ReadToEnd
        Return JsonConvert.DeserializeObject(Of ClientURLResponse)(Result)
      End Using
    End Using

  End Function

  Private Function CreateHttpRequest(RequestType As ET.Lib.API.HttpWebRequestType) As HttpWebRequest

    Dim request As HttpWebRequest
    request = WebRequest.Create(RequestUri)
    request.Headers.Add("Authorization", KYCDDAPIKey)
    request.Method = RequestType
    request.ContentType = "application/json"

    Return request
  End Function

End Class