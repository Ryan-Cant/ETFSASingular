Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API

  Public Class GlobalAPI
    Inherits APIBase

#Region " API Details "

    Private Shared API_USERNAME As String = "Singular_CoreShares"
    Private Shared API_PASSWORD As String = "Password1"
    Private Shared API_DOMAIN As String = "https://tau-gfa-demo.lautus.net"

#End Region

#Region " Get HttpWebReqeust Helpers "

    Public Shared Function GetAuthStringEnc() As String

      Dim authString As String = API_USERNAME + ":" + API_PASSWORD
      Dim authStringEnc = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(authString))
      Return authStringEnc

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

    Public Shared Sub GetPeopleOptions()

      Try
        Dim req As System.Net.HttpWebRequest = GetGetRequest("/rest/party/people/options")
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

    Public Shared Sub PostPerson()

      Dim result As String = ""

      Try
        Dim person As New Person("Chase", "Gunther", "8407225060000", "C", New Date(1984, 7, 22), "Male", "English", "Single", "Mr")
        'Dim person As New Person("Andrew", "Cronwright", "8303195060000", "AD", New Date(1983, 3, 19), "Male", "English", "Married", "Mr")
        Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(person, , False)
        Dim req As System.Net.HttpWebRequest = GetPostRequest(person.GetMethod, InputJson)
        'create the party
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
        Dim o As Object = System.Web.Helpers.Json.Decode(result)
        Dim ids As System.Web.Helpers.DynamicJsonArray = o.all_ids
        Dim person_oid As String = ids(0).split(":")(3)
        Dim links As System.Web.Helpers.DynamicJsonArray = o.personal_detail.person.links
        Dim sumbit_request As String = ""
        Dim l = links.Where(Function(f) f.rel = "submit_request").FirstOrDefault
        If l IsNot Nothing Then sumbit_request = l.href
        'confirm the create party by caling submit
        req = GetPostRequest(sumbit_request)

        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            LogJsonResponse(req.Address.AbsoluteUri, "", result)
          End Using
        End Using

        'create the investor using the oid from the party
        Dim investor As New Investor(person_oid, "South Africa", "456", person.personal_detail.id_number, "Email")
        InputJson = Singular.Web.Data.JSonWriter.SerialiseObject(investor, , False)
        req = GetPostRequest(investor.GetMethod, InputJson)

        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
        o = System.Web.Helpers.Json.Decode(result)
        ids = o.all_ids
        Dim investor_oid As String = ids(0).split(":")(3)

        'now create the contract
        Dim agency_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).AgencyName '"CIA!" '"87538717757028807" '"Peaceful Valley (PVC)"
        Dim ifa_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).IFAName '"IFA-123!" '86975767803606690
        Dim fee_split_name As String = "177329235327730624" '"Standard"
        Dim fee_structure_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).FeeStructureName '"Default Fee Structure"
        Dim product_name As String = "Prime Investment Plan" '"Prime Investment Plan"
        Dim contract As New Contract(Now.Date, agency_name, ifa_name, investor_oid, fee_split_name, fee_structure_name, product_name)
        InputJson = Singular.Web.Data.JSonWriter.SerialiseObject(contract, , False)
        req = GetPostRequest(contract.GetMethod, InputJson)

        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
        o = System.Web.Helpers.Json.Decode(result)
        links = o.links
        sumbit_request = ""
        l = links.Where(Function(f) f.rel = "submit_request").FirstOrDefault
        If l IsNot Nothing Then sumbit_request = l.href
        'confirm the create contract by caling submit
        req = GetPostRequest(sumbit_request)

        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            LogJsonResponse(req.Address.AbsoluteUri, "", result)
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

#End Region

  End Class

#Region " Models "

  Public Class Person

    Public Sub New(first_names As String, surname As String, id_number As String, initials As String, date_of_birth As Date,
                   gender As String, language As String, marital_status As String, title As String)

      Me.personal_detail = New c_personal_detail(first_names, surname, id_number, initials, date_of_birth, gender, language, marital_status, title)

    End Sub

    Public Property media_type As String = "application/vnd.net.lautus.gls.party.person.Person+json"
    Public Property personal_detail As c_personal_detail

    Public Class c_personal_detail
      Inherits Base.GlobalAPIModelBase

      Public Sub New(first_names As String, surname As String, id_number As String, initials As String, date_of_birth As Date,
                     gender As String, language As String, marital_status As String, title As String)


        Me.first_names = first_names
        Me.surname = surname
        Me.id_number = id_number
        Me.initials = initials
        Me.date_of_birth = date_of_birth.ToString("yyyy-MM-dd")
        Me.gender = New c_gender(gender, gender)
        Me.language = New c_language(language, language)
        Me.marital_status = New c_marital_status(marital_status, marital_status)
        Me.title = New c_title(title, title)

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.person.PersonalDetail+json"
      Public Property first_names As String
      Public Property surname As String
      Public Property id_number As String
      Public Property date_of_birth As String 'yyyy-MM-dd
      Public Property gender As c_gender
      Public Property initials As String
      Public Property language As c_language
      Public Property marital_status As c_marital_status
      Public Property title As c_title

      Public Class c_gender
        Inherits Base.GlobalAPIModelBase_WithID_Text

        Public Sub New(id As String, text As String)
          MyBase.New("gender", id, text)
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

      End Class

      Public Class c_language
        Inherits Base.GlobalAPIModelBase_WithID_Text

        Public Sub New(id As String, text As String)
          MyBase.New("language", id, text)
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

      End Class

      Public Class c_marital_status
        Inherits Base.GlobalAPIModelBase_WithID_Text

        Public Sub New(id As String, text As String)
          MyBase.New("marital_status", id, text)
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

      End Class

      Public Class c_title
        Inherits Base.GlobalAPIModelBase_WithID_Text

        Public Sub New(id As String, text As String)
          MyBase.New("title", id, text)
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

      End Class

    End Class

    Public Function GetMethod() As String
      Return "/rest/party/people"
    End Function

  End Class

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
          elements.Add(New c_elements(tax_number, country))
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
        Public Property elements As New List(Of c_elements)

        Public Class c_elements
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

  Public Class Contract

    Public Sub New(commencement_date As Date, agency_name As String, ifa_name As String, investor_oid As String, fee_split_name As String, fee_structure_name As String, product_name As String)
      Me.agency = New c_agency(agency_name)
      Me.commencement_date = commencement_date.ToString("yyyy-MM-dd")
      Me.ifa = New c_ifa(ifa_name)
      Me.investor = New c_investor(investor_oid)
      Me.fee_split = New c_fee_split(fee_split_name)
      Me.fee_structure_name = New c_fee_structure_name(fee_structure_name)
      Me.product = New c_product(product_name)
    End Sub

    Public Property media_type As String = "application/vnd.net.lautus.gls.contract.Contract+json"
    Public Property agency As c_agency
    Public Property commencement_date As String
    Public Property ifa As c_ifa
    Public Property investor As c_investor
    Public Property fee_split As c_fee_split
    Public Property fee_structure_name As c_fee_structure_name
    Public Property product As c_product

    Public Class c_agency
      Public Sub New(agency_name As String)
        Me.id = "urn:tau:natural:agency:" + agency_name
      End Sub

      Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
      Public Property id As String
    End Class

    Public Class c_ifa
      Public Sub New(ifa_name As String)
        Me.id = "urn:tau:natural:ifa:" + ifa_name
      End Sub

      Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
      Public Property id As String
    End Class

    Public Class c_investor
      Public Sub New(investor_oid As String)
        Me.id = "urn:tau:persistent:" + investor_oid + ":0"
      End Sub

      Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
      Public Property id As String
    End Class

    Public Class c_fee_split
      Public Sub New(fee_split_name As String)
        Me.id = "urn:tau:natural:fee_split:" + fee_split_name

        Me.id = String.Format("urn:tau:persistent:{0}:0", fee_split_name)

      End Sub

      Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
      Public Property id As String
    End Class

    Public Class c_fee_structure_name
      Public Sub New(fee_structure_name As String)
        Me.id = "urn:tau:natural:fee_structure_name:" + fee_structure_name
      End Sub

      Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
      Public Property id As String
    End Class

    Public Class c_product
      Public Sub New(product_name As String)
        Me.id = "urn:tau:natural:product:" + product_name
      End Sub

      Public Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
      Public Property id As String
    End Class

    Public Function GetMethod() As String
      Return "/rest/contracts"
    End Function

  End Class

#End Region

End Namespace

Namespace API.Base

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