Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace GlobalAPI

  Friend Enum HttpWebRequestType
    [GET]
    POST
    DELETE
  End Enum

  Public Class GlobalAPI
    Inherits APIBase

#Region " API Details "

    Private Shared API_USERNAME As String = "Singular_CoreShares"
    Private Shared API_PASSWORD As String = "Password1"
    Private Shared API_DOMAIN As String = "https://tau-gfa-demo.lautus.net"

#End Region

#Region " Get HttpWebRequest Helpers "

    Public Shared Function GetAuthStringEnc() As String

      Dim authString As String = API_USERNAME + ":" + API_PASSWORD
      Dim authStringEnc = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(authString))
      Return authStringEnc

    End Function

    Private Shared Function GetRequest(address As String, HttpWebRequestType As HttpWebRequestType, Json As String) As System.Net.HttpWebRequest

      Dim req As System.Net.HttpWebRequest
      If address.ToLower.StartsWith("https") Then
        req = System.Net.WebRequest.Create(address)
      Else
        req = System.Net.WebRequest.Create(API_DOMAIN + address)
      End If
      req.Method = HttpWebRequestType.ToString
      req.Headers.Add("Authorization", ("Basic " + GetAuthStringEnc()))
      req.ContentType = "application/json"

      If Not String.IsNullOrEmpty(Json) Then
        Dim Bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(Json)
        req.ContentLength = Bytes.Length
        Using stream As IO.Stream = req.GetRequestStream
          stream.Write(Bytes, 0, Bytes.Length)
        End Using
      End If

      Return req

    End Function

    Public Shared Function GetGetRequest(address As String) As System.Net.HttpWebRequest

      'Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(API_DOMAIN + address)
      Dim req As System.Net.HttpWebRequest
      If address.ToLower.StartsWith("https") Then
        req = System.Net.WebRequest.Create(address)
      Else
        req = System.Net.WebRequest.Create(API_DOMAIN + address)
      End If
      req.Method = "GET"
      req.Headers.Add("Authorization", ("Basic " + GetAuthStringEnc()))
      req.ContentType = "application/json"
      Return req

    End Function

    Public Shared Function GetPostRequest(address As String, Optional Json As String = "") As System.Net.HttpWebRequest

      Dim req As System.Net.HttpWebRequest
      If address.ToLower.StartsWith("https") Then
        req = System.Net.WebRequest.Create(address)
      Else
        req = System.Net.WebRequest.Create(API_DOMAIN + address)
      End If
      req.Method = "POST"
      req.Headers.Add("Authorization", ("Basic " + GetAuthStringEnc()))
      req.ContentType = "application/json"

      If Not String.IsNullOrEmpty(Json) Then
        Dim Bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(Json)
        req.ContentLength = Bytes.Length
        Using stream As IO.Stream = req.GetRequestStream
          stream.Write(Bytes, 0, Bytes.Length)
        End Using
      End If

      Return req

    End Function

#End Region

    Public Shared Sub GetCountries()

      Dim req As System.Net.HttpWebRequest = GetGetRequest("/role/investors/options")
      Dim result As String = ""
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Using sr As New IO.StreamReader(resp)
          result = sr.ReadToEnd()
        End Using
      End Using

    End Sub

    Public Shared Sub GetPartyIFAOptions()

      Try
        Dim req As System.Net.HttpWebRequest = GetGetRequest("/rest/party/ifas/options/advisor_id=urn:tau:natural:ifa:IFA-123!")
        Dim result As String = ""
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
          End Using
        End Using
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      Catch ex As Exception
      End Try

    End Sub

    Public Shared Sub GetContractOptions()
      Try
        Dim req As System.Net.HttpWebRequest = GetGetRequest("https://tau-gfa-demo.lautus.net/rest/contracts/options/?advisor_id=urn:tau:natural:ifa:IFA-123!")
        Dim result As String = ""
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
          End Using
        End Using
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      Catch ex As Exception
      End Try

    End Sub

    Public Shared Sub GetStatement()
      '
      Try
        Dim req As System.Net.HttpWebRequest = GetGetRequest("https://tau-gfa-demo.lautus.net/rest/statements/data/investor/urn:tau:natural:contract:201512140001/?start_date=2015-12-01&end_date=2015-12-14")
        Dim result As String = ""
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
          End Using
        End Using
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      Catch ex As Exception
      End Try

    End Sub

    'Public Shared Sub GetInvestor()

    '  Dim investor As New investor With {.Id = "162411061562065234"}

    '  Dim address = API_DOMAIN + "/rest/role/investors/urn:tau:persistent:" + investor.Id + ":0"
    '  address = "https://tau-gfa-demo.lautus.net/rest/party/people/urn:tau:natural:person:8107255385085"
    '  Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(address)
    '  req.Method = "GET"
    '  req.Headers.Add("Authorization", ("Basic " + GetAuthStringEnc()))

    '  'Dim certificate As X509Certificates.X509Certificate = New X509Certificates.X509Certificate()
    '  'req.ClientCertificates.Add(certificate)

    '  Try
    '    Dim respStr As String = ""
    '    Using resp As IO.Stream = req.GetResponse.GetResponseStream()
    '      Using sr As New IO.StreamReader(resp)
    '        respStr = sr.ReadToEnd()
    '        System.Diagnostics.Debug.Print(respStr)
    '      End Using
    '    End Using

    '  Catch ex As Net.WebException
    '    Dim err As String = ""
    '    Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
    '      err = sr.ReadToEnd()
    '      System.Diagnostics.Debug.Print(err)
    '    End Using
    '  End Try


    'End Sub

#Region " Helpers "

    Friend Shared Sub LogJsonResponse(Address As String, InputJson As String, OutputJson As String)

      If Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).EnableGlobalAPILogging Then

        Dim cmd As New Singular.CommandProc("CmdProcs.cmdLogJsonResponse", {"@Address", "@InputJson", "@OutputJson"}, {Address, InputJson, OutputJson})
        Try
          cmd.Execute()
        Catch ex As Exception
          'don't do anything with the catch as we don't want the program to break if loggin fails
        End Try

      End If

    End Sub

    Friend Shared Function GetAndExecuteLink(links As System.Web.Helpers.DynamicJsonArray, LinkName As String) As String

      If links Is Nothing Then Return ""

      Dim result As String = ""
      Dim l = links.Where(Function(f) f.rel = LinkName).FirstOrDefault
      Dim link As String = l.href
      result = GetResponseStreamResult(link, HttpWebRequestType.POST)
      Return result

    End Function

    Friend Shared Function GetResponseStreamResult(address As String, HttpWebRequestType As HttpWebRequestType, Optional Json As String = "", Optional ByRef [error] As String = "") As String

      Dim req = GlobalAPI.GetRequest(address, HttpWebRequestType, Json)
      Dim result As String = ""
      Try
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, "", result)
          End Using
        End Using
      Catch ex As Net.WebException
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          [error] = sr.ReadToEnd()
          GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, "Error", result)
          System.Diagnostics.Debug.Print([error])
        End Using
      End Try
      Return result

    End Function

    Public Shared Function PostResponseStreamResult(address As String, Optional Json As String = "", Optional ByRef [error] As String = "") As String

      Dim req = GlobalAPI.GetPostRequest(address, Json)
      Dim result As String = ""
      Try
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, "", result)
          End Using
        End Using
      Catch ex As Net.WebException
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          [error] = sr.ReadToEnd()
          GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, "Error", result)
          System.Diagnostics.Debug.Print([error])
        End Using
      End Try
      Return result

    End Function

    Friend Shared Function GetProductName(TaxFreeInd As Boolean) As String

      Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).NormalInvestmentPlanName
      If TaxFreeInd Then
        product_name = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).TaxFreeSavingsPlanName
      End If
      Return product_name

    End Function

#End Region

  End Class

#Region " Post Models "

  Public Class Investor
    Inherits Base.GlobalAPIModelBase_WithID

    Public Sub New(person_oid As String, country As String, tax_number As String, party As String, delivery_preference As String)

      MyBase.New(person_oid)
      Me.tax_residence_configuration = New c_tax_residence_configuration(tax_number, country)
      Me.party = New c_party(party)
      Me.delivery_preference = New c_delivery_preference(delivery_preference)

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.contract.Investor+json"
    Public Property party As c_party
    Public Property delivery_preference As c_delivery_preference
    Public Property tax_residence_configuration As c_tax_residence_configuration

    Public Class c_party
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(party As String)
        MyBase.New("party", party)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.PartySummary+json"

    End Class

    Public Class c_delivery_preference
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(delivery_preference As String)
        MyBase.New("delivery_preference", delivery_preference)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

    Public Class c_tax_residence_configuration
      Inherits Base.GlobalAPIModelBase
      Public Sub New(tax_number As String, country As String)
        Me.tax_residences = New c_tax_residences(tax_number, country)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.TaxResidenceConfiguration+json"
      Public Property tax_residences As c_tax_residences

      Public Class c_tax_residences
        Inherits Base.GlobalAPIModelBase
        Public Sub New(tax_number As String, country As String)
          elements.Add(New c_element(tax_number, country))
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
        Public Property elements As New List(Of c_element)

        Public Class c_element
          Inherits Base.GlobalAPIModelBase
          Public Sub New(tax_number As String, country As String)
            Me.tax_number = tax_number
            Me.country = New c_country(country)
          End Sub

          Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.TaxResidence+json"
          Public Property country As c_country
          Public Property tax_number As String

          Public Class c_country
            Inherits Base.GlobalAPIModelBase_WithID
            Public Sub New(country As String)
              MyBase.New("country", country)
            End Sub
            Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
          End Class
        End Class
      End Class

    End Class

    Public Function GetMethod() As String
      Return "/rest/role/investors"
    End Function

  End Class

#End Region

#Region " Get Models "

#End Region

End Namespace

Namespace GlobalAPI.Base

#Region " Base Class "

  Public MustInherit Class GlobalAPIModelBase

    MustOverride Property media_type As String

    Public Overridable Function GetMethod() As String
      Throw New Exception("GetMethod must be overridden")
    End Function

  End Class

  Public MustInherit Class GlobalAPIModelBase_WithID
    Inherits GlobalAPIModelBase

    Public Sub New(id As String)

      Me.id = String.Format("urn:tau:persistent:{0}:0", id)

    End Sub

    Public Sub New(NaturalURNKey As String, id As String)

      Me.id = String.Format("urn:tau:natural:{0}:{1}", NaturalURNKey, id)

    End Sub

    Overridable Property id As String

  End Class

  Public MustInherit Class GlobalAPIModelBase_WithID_Text
    Inherits GlobalAPIModelBase_WithID

    Public Sub New(id As String, text As String)

      MyBase.New(id)
      Me.text = text

    End Sub

    Public Sub New(NaturalURNKey As String, id As String, text As String)

      MyBase.New(NaturalURNKey, id)
      Me.text = text

    End Sub

    Overridable Property text As String

  End Class

#End Region

End Namespace