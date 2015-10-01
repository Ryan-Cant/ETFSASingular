' Use the HttpUtility class from the System.Web namespace  
Imports System.Net
Imports System.IO
Imports System.Text

Public Class test

  Public Shared Sub test(access_token As String)

    Dim request As HttpWebRequest
    Dim response As HttpWebResponse = Nothing
    Dim reader As StreamReader
    Dim address As Uri
    Dim appId As String
    Dim context As String
    Dim query As String
    Dim data As StringBuilder
    Dim byteData() As Byte
    Dim postStream As Stream = Nothing

    address = New Uri("https://sandbox.thisisme.com/invite/")

    ' Create the web request  
    request = DirectCast(WebRequest.Create(address), HttpWebRequest)

    ' Set type to POST  
    request.Method = "POST"
    request.ContentType = "application/x-www-form-urlencoded"

    ' Create the data we want to send  
    Dim last_name = "Cronwright"
    Dim country = "ZA"
    Dim country_code = "ZA"
    Dim email_address = "acronwright@singular.co.za"

    data = New StringBuilder()
    data.Append("access_token=" + WebUtility.UrlEncode(access_token))
    data.Append("&last_name=" + WebUtility.UrlEncode(last_name))
    data.Append("&country_code=" + WebUtility.UrlEncode(country_code))
    data.Append("&country=" + WebUtility.UrlEncode(country))
    data.Append("&email_address=" + WebUtility.UrlEncode(email_address))

    ' Create a byte array of the data we want to send  
    byteData = UTF8Encoding.UTF8.GetBytes(data.ToString())

    ' Set the content length in the request headers  
    request.ContentLength = byteData.Length

    ' Write data  
    Try
      postStream = request.GetRequestStream()
      postStream.Write(byteData, 0, byteData.Length)
    Finally
      If Not postStream Is Nothing Then postStream.Close()
    End Try

    Try
      ' Get response  
      response = DirectCast(request.GetResponse(), HttpWebResponse)

      ' Get the response stream into a reader  
      reader = New StreamReader(response.GetResponseStream())

      ' Console application output  
      Dim s As String = reader.ReadToEnd()
    Finally
      If Not response Is Nothing Then response.Close()
    End Try

  End Sub

End Class