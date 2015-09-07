Public Class ThisIsMe

  Private Shared Property BaseAddress As String = "https://api-test.thisisme.com/authenticate/"
  Private Shared Property consumer_key As String = "YGaymD6sMBqfBe7hP3PaQKkF"
  Private Shared Property consumer_secret As String = "cRfSA3dHCg7QffnbULpQzuM4"
  Private Shared Property consumer_id As String = "STOCKSHOP"
  Private Shared Property consumer_password As String = "LRbpDFQcHXwzJ2RafWQPDqwG"

  Private Property access_token As String = ""

  Public Shared Function Authenticate() As AuthenticationResponse

    Dim Body As String = "?consumer_key=" & consumer_key & "&consumer_secret=" & consumer_secret & "&consumer_id=" & consumer_id & "&consumer_password=" & consumer_password & ""
    Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(BaseAddress & Body)
    req.Method = "GET"
    'Dim Bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(Body)
    'req.ContentLength = Bytes.Length
    'Using stream As IO.Stream = req.GetRequestStream
    'stream.Write(Bytes, 0, Bytes.Length)
    'End Using


    Using resp As IO.Stream = req.GetResponse.GetResponseStream()
      Using sr As New IO.StreamReader(resp)

        Dim r As New AuthenticationResponse
        Dim x As New Singular.Web.Data.JS.StatelessJSSerialiser(r)
        x.Deserialise(sr.ReadToEnd)
        Return r

      End Using
    End Using

  End Function

  Public Class AuthenticationResponse

    Public Property access_token As String
    Public Property timestamp As String
    Public Property request_id As String
    Public Property success As String
    Public Property access_token_expires As String
    Public Property reason As String

  End Class

End Class
