Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography.X509Certificates
Imports RestSharp
Imports Newtonsoft.Json

Namespace API

  Public Class ThisIsMeAPI
    Inherits APIBase

#Region " API Details "

    Private Shared Property API_DOMAIN As String = "https://uat.api.thisisme.com"
    Private Const CertificatePath As String = "C:\Clients\CoreShares\Certificates\mycert.pfx"
    Private Const CertificatePassword As String = "password"

    Private Const id_type As String = "ID"

#End Region

#Region " API Method Names "

    Private Const AvailableModulesMethod As String = "/available_modules/"
    Private Const VerificationStatusMethod As String = "/verification_status/"
    Private Const InviteMethod As String = "/invite/"
    Private Const IDCheckMethod As String = "/id_check/"
    Private Const GetMethod As String = "/get/"

#End Region

#Region " Get HttpWebReqeust Helpers "

    Public Shared Function GetGetRequest(address As String) As System.Net.HttpWebRequest

      Dim req As System.Net.HttpWebRequest
      If address.ToLower.StartsWith("https") Then
        req = System.Net.WebRequest.Create(address)
      Else
        req = System.Net.WebRequest.Create(API_DOMAIN + address)
      End If
      req.Method = "GET"
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificatePath, CertificatePassword)
      req.ClientCertificates.Add(certificate)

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
      req.ContentType = "application/json"
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificatePath, CertificatePassword)
      req.ClientCertificates.Add(certificate)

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

    Public Shared Sub GetAvailableModulesMethods()

      Dim address As String = String.Format("{0}{1}", API_DOMAIN, "/available_modules/")
      Dim req As System.Net.HttpWebRequest = GetGetRequest(AvailableModulesMethod)

      Dim result As String = ""
      Try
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
      End Try

    End Sub

    'Public Function Verify(IDNo As String, EmailAddress As String) As String

    '  If Authenticate() Then
    '    Dim response As String = GetHttpResponseString(BaseAddress, VerifyMethod, {"access_token", "id_number", "email", "verify_id_check"}, {access_token, IDNo, EmailAddress, "on"})

    '    Dim obj As VerifyResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(VerifyResponse), response)

    '    Return response
    '  Else
    '    Return ""
    '  End If

    'End Function

    'Public Function Invite(FirstName As String, LastName As String, EmailAddress As String, IDNumber As String, MobileNumber As String, Gender As Char)

    '  If Authenticate() Then
    '    Dim obj As New InviteRequest With {.access_token = Me.access_token,
    '                                       .country_code = "ZA",
    '                                        .email_address = EmailAddress,
    '                                        .last_name = LastName,
    '                                       .BirthDate = New Date(1983, 3, 19),
    '                                       .first_name = FirstName,
    '                                       .gender = Gender,
    '                                       .identity_number = IDNumber,
    '                                       .mobile_number = MobileNumber,
    '                                       .notify_on_registration = False,
    '                                       .perform_identity_check = True}

    '    'Dim js As New Singular.Web.Data.JS.StatelessJSSerialiser(obj) With {.RenderGuid = False}
    '    Dim data = New System.Text.StringBuilder
    '    data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
    '    data.Append("&last_name=" + System.Net.WebUtility.UrlEncode(obj.last_name))
    '    data.Append("&country_code=" + System.Net.WebUtility.UrlEncode(obj.country_code))
    '    data.Append("&email_address=" + System.Net.WebUtility.UrlEncode(obj.email_address))

    '    Dim response As String = GetHttpResponseString(BaseAddress, InviteMethod, data.ToString)
    '    Return response

    '  End If
    '  Return ""

    'End Function

    Public Function GetFICA(TimID As String) As String

      'If Authenticate() Then
      'Dim data = New System.Text.StringBuilder
      'data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      'data.Append("&tim_id=" + System.Net.WebUtility.UrlEncode(TimID))
      'data.Append("&modules=" + System.Net.WebUtility.UrlEncode("fica"))
      'Dim response As String = GetHttpResponseString(BaseAddress, GetMethod, data.ToString)
      'Return response
      'End If
      'Return Nothing

    End Function

    Public Shared Function IDCheck(IDNumber As String) As IDCheckResponse

      'If Authenticate() Then
      Dim data = New System.Text.StringBuilder
      'data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      data.Append("identity_number=" + System.Net.WebUtility.UrlEncode(IDNumber))
      data.Append("&country_code=" + System.Net.WebUtility.UrlEncode("za"))
      data.Append("&identity_type=" + System.Net.WebUtility.UrlEncode(ThisIsMeAPI.id_type))
      'data.Append("&callback_url =" + System.Net.WebUtility.UrlEncode("https://192.168.16.7/HttpHandlers/IdentityCheckHandler.ashx/?response"))
      Dim response As String = GetHttpResponseString(IDCheckMethod,
                                                     {"identity_number", "country_code", "identity_type"},
                                                     {IDNumber, "ZA", "ID"}, Nothing)
      Return Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(IDCheckResponse), response)
      'End If
      'Return Nothing

    End Function

    Public Shared Function Invite() As InviteResponse

      Dim inv As New InviteRequest With {.first_name = "Andrew", .gender = "M", .last_name = "Cronwright", .email_address = "acronwright@singular.co.za",
                                           .title = "Mr"}
      inv.SetIdentity_country_code("ZA")
      inv.SetIdentity_identity_number("8303195068085")
      inv.SetMobileNumber_mobile_number("0836523379")
      Dim p() = inv.GetType.GetProperties(System.Reflection.BindingFlags.Instance + System.Reflection.BindingFlags.Public)
      Dim ParamNames(p.Length - 1) As String, ParamValues(p.Length - 1) As String
      For i As Integer = 0 To p.Length - 1
        ParamNames(i) = p(i).Name
        ParamValues(i) = CallByName(inv, p(i).Name, Microsoft.VisualBasic.CallType.Get, Nothing)
      Next
      Dim response As String = GetHttpResponseString(IDCheckMethod, ParamNames, ParamValues, inv.GetModules)
      Return Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(InviteResponse), response)

    End Function

    Public Function VerificationStatus(IDNumber As String, Optional TimID As String = "") As VerificationStatusResponse

      'If Authenticate() Then
      'Dim data = New System.Text.StringBuilder
      'data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      'If Not String.IsNullOrEmpty(TimID) Then data.Append("&tim_id=" + System.Net.WebUtility.UrlEncode(TimID))
      'If String.IsNullOrEmpty(TimID) Then data.Append("&identity_number=" + System.Net.WebUtility.UrlEncode(IDNumber))
      'data.Append("&identity_type=" + System.Net.WebUtility.UrlEncode(ThisIsMeAPI.id_type))
      'data.Append("&notify_on_update=" + System.Net.WebUtility.UrlEncode("True"))
      'Dim response As String = GetHttpResponseString(BaseAddress, VerificationStatusMethod, data.ToString)
      'Return Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(VerificationStatusResponse), response)
      'End If
      'Return Nothing

    End Function

    Public Function UpdateAddress(TimID As String, AppendAddressData As AppendAddressData) As AppendAddressResponse

      'If Authenticate() Then
      'Dim data = New System.Text.StringBuilder
      'data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      'data.Append("&tim_id=" + System.Net.WebUtility.UrlEncode(TimID))
      'Dim js As New Singular.Web.Data.JS.StatelessJSSerialiser(AppendAddressData)
      'data.Append("&data=" + System.Net.WebUtility.UrlEncode(js.GetJSon))
      'data.Append("&notify_on_action=" + System.Net.WebUtility.UrlEncode("True"))
      'Dim response As String = GetHttpResponseString(BaseAddress, VerificationStatusMethod, data.ToString)
      'Return Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(AppendAddressResponse), response)
      'End If
      'Return Nothing

    End Function

    'Public Async Sub TestInvite()

    '  If Not Authenticate() Then Exit Sub
    '  Dim address As String = "http://sandbox.thisisme.com/"
    '  'Dim Json As String = "{""access_token"":""" & access_token & """,""country_code"":""ZA"",""last_name"":""Cronwright"",""email_address"":""acronwright@singular.co.za""}"
    '  Dim obj As New InviteRequest With {.access_token = Me.access_token,
    '                                 .country_code = "ZA",
    '                                  .email_address = "acronwright@singular.co.za",
    '                                  .last_name = "Cronwright"}
    '  Using client As New HttpClient()

    '    client.BaseAddress = New Uri(address)
    '    client.DefaultRequestHeaders.Accept.Clear()
    '    client.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))

    '    'New code:
    '    Dim response As HttpResponseMessage = Await client.PostAsJsonAsync("invite/", obj)

    '    If (response.IsSuccessStatusCode) Then

    '      'Dim product as Product  = await response.Content.ReadAsAsync>Product>()

    '    End If
    '  End Using


    '  'Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(address)
    '  'req.Method = "POST"
    '  'Dim Bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(Json)

    '  'req.ContentLength = Bytes.Length
    '  'Using stream As IO.Stream = req.GetRequestStream
    '  '  stream.Write(Bytes, 0, Bytes.Length)
    '  'End Using

    '  'Dim result As String = ""
    '  'Using resp As IO.Stream = req.GetResponse.GetResponseStream()
    '  '  Using sr As New IO.StreamReader(resp)
    '  '    result = sr.ReadToEnd()
    '  '  End Using
    '  'End Using
    '  'System.Diagnostics.Debug.Print(result)

    'End Sub

#Region " Helpers "

    Public Shared Function GetHttpResponseString(MethodName As String, ParamNames() As String, ParamValues() As String, Modules As Object) As String

      Dim address As String = API_DOMAIN & MethodName
      Dim client = New RestClient(address)
      Dim request = New RestRequest(Method.POST)
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificatePath, CertificatePassword)
      client.ClientCertificates = New System.Security.Cryptography.X509Certificates.X509CertificateCollection
      client.ClientCertificates.Add(certificate)
      For i As Integer = 0 To ParamNames.Count - 1
        If Not String.IsNullOrEmpty(ParamValues(i)) Then request.AddParameter(ParamNames(i), ParamValues(i), ParameterType.RequestBody)
      Next
      If Modules IsNot Nothing Then request.AddParameter("modules", request.JsonSerializer.Serialize(Modules), ParameterType.RequestBody)
      Dim response As IRestResponse = client.Execute(request)




      Dim client1 = New RestClient("https://uat.api.thisisme.com/invite/")
      Dim request1 = New RestRequest(Method.POST)
      request1.AddHeader("postman-token", "095151b4-55e8-702a-c5ae-a39ffeb4d65b")
      request1.AddHeader("cache-control", "no-cache")
      request1.AddHeader("content-type", "multipart/form-data; boundary=---011000010111000001101001")
      request1.AddParameter("multipart/form-data; boundary=---011000010111000001101001", "-----011000010111000001101001" & "Content-Disposition: form-data; name=""email_address""" & "i@amien.net" & "-----011000010111000001101001" & "Content-Disposition: form-data; name=""title""" & "Mr" & "-----011000010111000001101001" & "Content-Disposition: form-data; name=""first_name""" & "Amien" & "-----011000010111000001101001" & "Content-Disposition: form-data; name=""last_name""" & "Phillips" & "-----011000010111000001101001" & "Content-Disposition: form-data; name=""gender""" & "M" & "-----011000010111000001101001" & "Content-Disposition: form-data; name=""country_code""" & "ZA" & "-----011000010111000001101001" & "Content-Disposition: form-data; name=""modules""" & "[{""module"": ""identity"", ""data"": {""identity_number"": ""7812095178084"", ""identity_type"": ""ID"", ""country_code"": ""ZA""}}, {""module"": ""mobile_number"",""data"": {""mobile_number"": ""27835330575"",""country_code"": ""ZA""}}]" & "-----011000010111000001101001--", ParameterType.RequestBody)
      Dim response1 As IRestResponse = client1.Execute(request)

    End Function

    Public Shared Function GetHttpResponseString(MethodName As String, JsonModel As Object) As String

      Dim address As String = API_DOMAIN & MethodName
      Dim client = New RestClient(address)
      Dim request = New RestRequest(Method.POST)
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificatePath, CertificatePassword)
      client.ClientCertificates = New System.Security.Cryptography.X509Certificates.X509CertificateCollection
      client.ClientCertificates.Add(certificate)
      request.AddJsonBody(JsonModel)
      Dim response As IRestResponse = client.Execute(request)
      Return response.Content

    End Function

    Public Shared Function GetHttpResponseString(BaseURL As String, MethodName As String, ParamNames() As String, ParamValues() As String) As String

      Dim address As String = API_DOMAIN
      If Not address.EndsWith("/") Then address &= "/"
      address &= MethodName
      If Not address.EndsWith("/") Then address &= "/"

      If Not address.EndsWith("?") Then address &= "?"

      For i As Integer = 0 To ParamNames.Count - 1
        address = String.Format("{0}{1}={2}&", address, ParamNames(i), ParamValues(i))
      Next
      If address.EndsWith("&") Then address = address.Substring(0, address.Length - 1)

      Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(address)
      req.ClientCertificates.Add(System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromCertFile(CertificatePath))

      req.Method = "GET"
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Using sr As New IO.StreamReader(resp)
          Return sr.ReadToEnd()
        End Using
      End Using

    End Function

#End Region

#Region " JSON Objects "

#Region " Response Base Objects "

    Public MustInherit Class ThisIsMeBase

      Public Property timestamp As Date
      Public Property request_id As String
      Public Property status As String
      Public Property [error] As String

    End Class

    Public MustInherit Class ThisIsMeResponseBase(Of C As ResponseObjectClassBase(Of C))
      Inherits ThisIsMeBase

      Private _response As C = Nothing
      Public Property response As C
        Get
          Return mResponseObject
        End Get
        Set(value As C)
          mResponseObject = value 'Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(C), value)
          _response = value
        End Set
      End Property

      Private mResponseObject As C
      Public Function ResponseObject() As C
        Return mResponseObject
      End Function

      Public Class ResponseObjectClassBase(Of T As ResponseObjectClassBase(Of T))

      End Class

    End Class

#End Region

    Public Class InviteRequest

      Public Sub New()
        modules = {}
        ReDim Preserve modules(modules.Length)
        modules(modules.Length - 1) = New c_module("identity", New c_identity)
      End Sub

      Public Property first_name As String = ""
      Public Property last_name As String = ""
      Public Property email_address As String = ""
      Public Property gender As String = ""
      Public Property title As String = ""
      Public Property files As String()
      Public Property callback As String = ""
      Public Property activation_link As String = ""
      Public Property reason_text As String = ""

      Private Property modules() As c_module()
      Public Function GetModules() As c_module()
        Return modules
      End Function

#Region " modules"

#Region " identity "

      Public Sub SetIdentity_identity_number(value As String)
        GetIdentityModule.identity_number = value
      End Sub

      Public Sub SetIdentity_country_code(value As String)
        GetIdentityModule.country_code = value
      End Sub

      Public Sub SetIdentity_identity_type(value As String)
        GetIdentityModule.identity_type = value
      End Sub

      Private Function GetIdentityModule() As c_identity
        Return modules.Where(Function(f) f.module = "identity").FirstOrDefault.data
      End Function

#End Region

#Region " mobile_number "

      Sub SetMobileNumber_mobile_number(value As String)
        GetMobileNumberModule.mobile_number = value
      End Sub

      Private Function GetMobileNumberModule() As c_mobile_number
        Dim obj As Object = modules.Where(Function(f) f.module = "mobile_number").FirstOrDefault
        If obj Is Nothing Then
          ReDim Preserve modules(modules.Length)
          modules(modules.Length - 1) = New c_module("mobile_number", New c_mobile_number)
        End If
        Return modules.Where(Function(f) f.module = "mobile_number").FirstOrDefault.data
        'If modules("mobile_number") Is Nothing Then modules.Add("mobile_number", New c_module("mobile_number", New c_mobile_number))
        'Return modules("mobile_number").data
      End Function

#End Region

#Region "email_address"

      Private Function GetEmailAddressModule() As c_email_address
        'If modules("email_address") Is Nothing Then modules.Add("email_address", New c_module("email_address", New c_email_address))
        'Return modules("email_address").data
      End Function

#End Region

#End Region

      Public Class c_identity

        Public Property identity_number As String = ""
        Public Property country_code As String = "ZA"
        Public Property identity_type As String = ThisIsMeAPI.id_type

      End Class

      Public Class c_email_address

        Public Property email_address As String = ""
        Public Property country_code As String = "ZA"

      End Class

      Public Class c_mobile_number

        Public Property mobile_number As String = ""
        Public Property country_code As String = "ZA"

      End Class

      Public Class c_module
        Public Sub New([module] As String, data As Object)
          Me.module = [module]
          Me.data = data
        End Sub
        Public Property [module] As String = ""
        Public Property data As Object

      End Class

    End Class

    Public Class InviteResponse
      Inherits ThisIsMeResponseBase(Of ResponseObjectClass)

      Public Class ResponseObjectClass
        Inherits ResponseObjectClassBase(Of ResponseObjectClass)

      End Class

    End Class

    Public Class IDCheckResponse
      Inherits ThisIsMeResponseBase(Of ResponseObjectClass)

      Public Class ResponseObjectClass
        Inherits ResponseObjectClassBase(Of ResponseObjectClass)

        Public Property identity_type As String '(STRING, e.g. ID, DRIVERS, PASSPORT)
        Public Property identity_number As String '
        Public Property country_of_issue As String '(ISO 3166-1 alpha-2 Country Code)
        Public Property citizenship As String '(STRING, e.g. CITIZEN, RESIDENT, NON_RESIDENT)
        Public Property first_name As String '(STRING - ALPHA, DASH and SPACE)
        Public Property second_names As String '(STRING - ALPHA, DASH and SPACE)
        Public Property last_name As String '(STRING - ALPHA, DASH and SPACE)
        Public Property gender As String '(STRING - M or F)
        Public Property date_of_birth As String '(DATE - YYYYMMDD)
        Public Property age As Integer '(INTEGER)
        Public Property deceased_status As String '(STRING, e.g DECEASED, ALIVE)
        Public Property has_tim_profile As String '(BOOL - TRUE or FALSE)
        Public Property photo As String '- URL Encoded Base64 string of the image data of the identity photo,

      End Class

    End Class

    Public Class VerificationStatusResponse
      Inherits ThisIsMeResponseBase(Of ResponseObjectClass)

      Public Class ResponseObjectClass
        Inherits ResponseObjectClassBase(Of ResponseObjectClass)

        Public Property tim_id As String '(STRING, e.g. ID, DRIVERS, PASSPORT)
        Public Property first_name As String '(STRING - ALPHA, DASH and SPACE)
        Public Property last_name As String '(STRING - ALPHA, DASH and SPACE)
        Public Property tim_status As String

      End Class

    End Class

    Public Class AppendAddressResponse
      Inherits ThisIsMeBase


    End Class

    Public Class AppendAddressData

      Public Property address_type As String = "RESIDENTIAL"
      Public Property address_title As String = "CAPE TOWN HOME"
      Public Property address_street_1 As String = "1 MANCHESTER COURT"
      Public Property address_street_2 As String = "2 ROCHESTER ROAD"
      Public Property address_suburb As String = "BANTRY BAY"
      Public Property address_city As String = "CAPE TOWN"
      Public Property address_province As String = "WESTERN CAPE"
      Public Property address_state As String = "OREGON"
      Public Property address_postal_code As String = "3089"
      Public Property banking_account_type As String = "CHEQUE"

    End Class

#End Region

    'Public Class InviteRequest
    '  Inherits ThisIsMeResponseBase(Of InviteRequest)

    '  Public Property access_token As String = ""
    '  Public Property identity_number As String = ""
    '  Public Property identity_type As String = ThisIsMe.id_type
    '  Public Property identity_expiry_date As Date
    '  Public Property perform_identity_check As Boolean
    '  Public Property country_code As String = ""
    '  Public Property first_name As String = ""
    '  Public Property last_name As String = ""
    '  Public Property notify_on_registration As Boolean
    '  Public Property mobile_number As String = ""
    '  Public Property email_address As String = ""
    '  Public Property gender As String = ""

    '  Public Property BirthDate As Date

    '  Public ReadOnly Property date_of_birth As String
    '    Get
    '      Return BirthDate.ToString("yyMMdd")
    '    End Get
    '  End Property

    '  Private Property data As String = ""
    '  'Public Property files As Dictionary(Of String, Byte())

    'End Class

    'Public Class VerifyResponse

    '  Public Property status As StatusField
    '  Public Property verification_rating As Integer
    '  Public Property first_name As String
    '  Public Property last_name As String
    '  Public Property verified As Boolean
    '  Public Property id_verified_date As String
    '  Public Property success As String
    '  Public Property id_number As String
    '  Public Property timestamp As String
    '  Public Property request_id As String
    '  Public Property tim_verifications As TimVerification
    '  Public Property message As String
    '  Public Property id_verified As Boolean
    '  Public Property verification_report_url As String
    '  Public Property verification_report_status As String
    '  Public Property tim_id As String
    '  Public Property verification_report_data As VerificationReportData
    '  Public Property documents As Document
    '  Public Property reason As String
    '  Public Property verification_fields As List(Of VerificationFields)

    '  Public Class StatusField
    '    Public Property VS1 As String
    '    Public Property VS2 As String
    '    Public Property VS3 As String
    '    Public Property VS4 As String
    '    Public Property VS5 As String
    '  End Class

    '  Public Class TimVerification
    '    Public Property verified_indentity As Boolean
    '    Public Property get_verified_complete_date As String
    '    Public Property verified_bank_account As Boolean
    '    Public Property get_verified_complete As Boolean
    '    Public Property verified_mobile_account As Boolean
    '    Public Property verified_address As Boolean
    '  End Class

    '  Public Class VerificationReportData
    '    Public Property id_number
    '    Public Property result
    '    Public Property registered_names
    '    Public Property surname
    '    Public Property age
    '    Public Property gender
    '    Public Property citizenship
    '    Public Property dead_or_alive
    '    Public Property verification_service
    '  End Class

    '  Public Class Document
    '    Public Property uploaded_id_document_date
    '    Public Property uploaded_id_document_url
    '    Public Property uploaded_utility_bill_url
    '    Public Property uploaded_utility_bill_date
    '    Public Property uploaded_id_document_status
    '    Public Property uploaded_utility_bill_status
    '  End Class

    '  Public Class VerificationFields
    '    Public Property access_token As String
    '    Public Property id_number As String
    '    Public Property tim_id As String
    '    Public Property redirect_url As String
    '    Public Property country_code As String
    '    Public Property mobile_number As String
    '    Public Property email As String
    '    Public Property fields_required As List(Of FieldsRequired)
    '    Public Property fields_optional As List(Of FieldsOptional)
    '  End Class

    '  Public Class FieldsRequired
    '    Public Property bank_account As BankAccountRequired
    '    Public Property address_detail As AddressDetail
    '  End Class

    '  Public Class FieldsOptional
    '    Public Property second_name As String
    '    Public Property bank_account() As BankAccountOptional
    '  End Class

    '  Public Class BankAccountRequired
    '    Public Property account_number As String
    '    Public Property account_type As String
    '    Public Property branch_code As String
    '  End Class

    '  Public Class BankAccountOptional
    '    Public Property title As String
    '    Public Property branch_name As String
    '    Public Property institution_name As String
    '  End Class

    '  Public Class AddressDetail
    '    Public Property street_1 As String
    '    Public Property suburb As String
    '    Public Property postal_code As String
    '  End Class

    'End Class

  End Class

End Namespace