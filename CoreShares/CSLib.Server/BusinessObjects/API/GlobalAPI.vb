Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API

  Public Class GlobalAPI
    Inherits APIBase

    Private Shared NAME As String = "Prime_RestAPI"
    Private Shared PASSWORD As String = "Password1"
    Private Shared API_DOMAIN As String = "https://tau-gfa-demo.lautus.net"

    Public Shared Function GetAuthStringEnc() As String

      Dim NAME As String = "Prime_RestAPI"
      Dim PASSWORD As String = "Password1"
      Dim API_DOMAIN As String = "https://tau-gfa-demo.lautus.net"
      Dim authString As String = (NAME + (":" + PASSWORD))
      Dim authStringEnc = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(authString))
      Return authStringEnc

    End Function

    Public Shared Sub PostPerson()

      Dim person As New Person
      person.personal_detail = New Person.personal_detailS With {.first_names = "Andrew", .surname = "Cronwright", .id_number = "8303195060000", .initials = "AD",
                                     .date_of_birth = New Date(1983, 3, 19), .gender = "Male", .language = "English", .marital_status = "Married", .title = "Mr"}
      Dim address = API_DOMAIN + "/rest/party/people"

      Dim x As New Singular.Web.Data.JSonWriter
      Dim Json = Singular.Web.Data.JSonWriter.SerialiseObject(person, , False)

      Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(address)
      req.Method = "POST"
      Dim Bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(Json)

      req.Headers.Add("Authorization", ("Basic " + GetAuthStringEnc()))
      req.ContentLength = Bytes.Length
      Using stream As IO.Stream = req.GetRequestStream
        stream.Write(Bytes, 0, Bytes.Length)
      End Using

      Try
      Dim result As String = ""
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Using sr As New IO.StreamReader(resp)
          result = sr.ReadToEnd()
        End Using
      End Using
        System.Diagnostics.Debug.Print(result)
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try

    End Sub

    Public Shared Sub GetInvestor()

      Dim investor As New investor With {.Id = "8303195068085"}

      Dim address = API_DOMAIN + "/rest/role/investors/urn:tau:persistent:" + investor.Id + ":0"
      Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(address)
      req.Method = "GET"
      req.Headers.Add("Authorization", ("Basic " + GetAuthStringEnc()))

      'Dim certificate As X509Certificates.X509Certificate = New X509Certificates.X509Certificate()
      'req.ClientCertificates.Add(certificate)

      Try
        Dim respStr As String = ""
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            respStr = sr.ReadToEnd()
          End Using
        End Using

      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try

    
    End Sub


#Region " API Details "

    Private Shared Property BaseAddress As String = "https://tau-gfa-demo.lautus.net/rest/resources"

#End Region

  End Class

  Public Class investor

    Public Property Id As String

  End Class

  Public Class Person

    Public Property media_type As String = "application/vnd.net.lautus.gls.party.person.Person+json"
    Public Property personal_detail As personal_detailS
    Public Class personal_detailS

      Public Property media_type As String = "application/vnd.net.lautus.gls.party.person.PersonalDetail+json"
      Public Property first_names As String
      Public Property surname As String
      Public Property id_number As String

      Public Property initials As String
      Public Property date_of_birth As Date
      Public Property gender As String
      Public Property language As String
      Public Property marital_status As String
      Public Property title As String


    End Class
  End Class

End Namespace