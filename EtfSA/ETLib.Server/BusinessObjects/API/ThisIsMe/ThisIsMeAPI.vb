Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography.X509Certificates
Imports RestSharp
'Imports Newtonsoft.Json

Namespace API

  Public Class ThisIsMeAPI
    Inherits APIBase

#Region " API Details "

    'Private Shared Property API_DOMAIN As String = "https://avs.thisisme.com/callback.php?source=andrew" ' "https://uat.api.thisisme.com"
    Private Shared Property API_DOMAIN As String = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.APISettings).ThiIsMeAPI_Domain ' "https://uat.api.thisisme.com"
    'Private Const CertificatePath As String = "C:\Websites\CoreShares_Dev\bin\mycert.pfx"
    Public Shared ReadOnly Property CertificateFile As String
      Get
        If String.IsNullOrEmpty(CertificatePath) OrElse String.IsNullOrEmpty(CertificateFileName) Then Return ""
        Return IO.Path.Combine(CertificatePath, CertificateFileName)
      End Get
    End Property

    Private Shared Property CertificateFileName As String = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.APISettings).ThiIsMeAPI_CertificateFileName
    Private Shared Property CertificatePath As String = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.APISettings).ThiIsMeAPI_CertificatePath

    'Public Shared ReadOnly Property CertificatePath As String
    '  Get
    '    Select Case Environment.MachineName
    '      Case "CRONWRIGHTA", "GUNTHERCH"
    '        Return "C:\Clients\CoreShares\Development\CoreShares\ETLib.Server\mycert.pfx"
    '      Case "SINGULARWEBS1"
    '        Return "C:\Certificates\CoreShares_ThisIsMe.pfx"
    '      Case Else
    '        Return "C:\Websites\CoreShares_Dev\bin\mycert.pfx"
    '    End Select
    '  End Get
    'End Property

    Public Shared ReadOnly Property CertificatePassword As String
      Get
        If Environment.MachineName = "CRONWRIGHTA" Then
          Return "password"
        Else
          Return ""
        End If
      End Get
    End Property
    'Private CertificatePassword As String = "" ' "password"
    Public Const CallbackURL As String = "https://www.singularwebsites.co.za/CoreShares_Dev/HttpHandlers/IdentityCheckHandler.ashx/"

    Private Const id_type As String = "ID"

    Public Class AlertType
      Public Const ON_USER_REGISTRATION As String = "ON USER REGISTRATION"
      Public Const ON_USER_LOGIN As String = "ON USER LOGIN"
      Public Const ON_USER_INFORMATION_UPDATE As String = "ON USER INFORMATION UPDATE"
      Public Const WHEN_USER_ADDS_SPECIFIED_MODULE_TO_PROFILE As String = "WHEN USER ADDS SPECIFIED MODULE TO PROFILE"
      Public Const WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE As String = "WHEN USER UPDATES SPECIFIED MODULE IN PROFILE"
      Public Const WHEN_USER_UPLOADS_FILES_TO_SPECIFIED_MODULE_IN_PROFILE As String = "WHEN USER UPLOADS FILES TO SPECIFIED MODULE IN PROFILE"
      Public Const WHEN_USER_DELETES_SPECIFIED_MODULE_FROM_PROFILE As String = "WHEN USER DELETES SPECIFIED MODULE FROM PROFILE"
      Public Const WHEN_USER_EDITS_FILES_IN_SPECIFIED_MODULE_IN_PROFILE As String = "WHEN USER EDITS FILES IN SPECIFIED MODULE IN PROFILE"
      Public Const WHEN_A_USERS_VERIFICATION_STATUS_CHANGES As String = "WHEN A USER'S VERIFICATION STATUS CHANGES"
      Public Const USER_MODULE_STATUS_CHANGE As String = "MODULE_VS_UPDATE"
    End Class

    Public Class RESPONSE_STATUS
      Public Const SUCCESS As String = "SUCCESS"
      Public Const PENDING As String = "PENDING"
      Public Const [ERROR] As String = "ERROR"
    End Class

    Public Class VITAL_STATUS
      Public Const ALIVE As String = "ALIVE"
      Public Const DECEASED As String = "DECEASED"
    End Class

    Public Class VERIFIVATION_STATUS_REASONS
      Public Const VS0 As String = "verification status pending"
      Public Const VS1 As String = "The END-USER is fully verified for this item/module"
      Public Const VS2 As String = "Incomplete Verification - The user is therefore not verified for this particular item/module"
      Public Const VS3 As String = "The verification is valid, information has expired"
      Public Const VS4 As String = "The user has not yet activated his or her ThisIsMe Profile"
      Public Const VS5 As String = "User information does not match records"
      Public Const VS6 As String = "No verification data for this particular module"
      Public Const VS7 As String = "Module Data Unverified"
      Public Const VS8 As String = "Validated but unverified. Automatic Processes completed with all fields passing Validity Checks."
    End Class

    Public Class VERIFIVATION_STATUS
      Public Const VS0 As String = "VS0"
      Public Const VS1 As String = "VS1"
      Public Const VS2 As String = "VS2"
      Public Const VS3 As String = "VS3"
      Public Const VS4 As String = "VS4"
      Public Const VS5 As String = "VS5"
      Public Const VS6 As String = "VS6"
      Public Const VS7 As String = "VS7"
      Public Const VS8 As String = "VS8"
    End Class

#End Region

#Region " API Method Names "

    Private Const AvailableModulesMethod As String = "/available_modules/"
    Private Const VerificationStatusMethod As String = "/verification_status/"
    Private Const InviteMethod As String = "/register/"
    Private Const AppendMethod As String = "/append/"
    Private Const UpdateMethod As String = "/update/"
    Private Const IDCheckMethod As String = "/id_check/"
    Private Const GetMethod As String = "/get/"
    Private Const AlertMethod As String = "/alerts/"
    Private Const AlertsList As String = "/alerts/list/"
    Private Const AlertDelete As String = "/alerts/delete/"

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
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificateFile, CertificatePassword)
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
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificateFile, CertificatePassword)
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

    Public Shared Function GetAlertsList() As AlertListResponse

      Dim response As String = GetHttpResponseString(AlertsList, Nothing)
      Dim base As AlertResponseBase = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AlertResponseBase)(response)
      If base IsNot Nothing AndAlso base.status = RESPONSE_STATUS.SUCCESS Then
        Dim obj As AlertListResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AlertListResponse)(response)
        'obj.response
        For Each item In obj.response
          'response = GetHttpResponseString(AlertDelete, {"alert_id"}, {item.alert_id})
          System.Diagnostics.Debug.Print(item.alert_id)
        Next
        Return obj
      End If
      Return Nothing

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

    Public Shared Function Invite(id_number As String, first_name As String, last_name As String, email_address As String, gender As String, title As String,
                     mobile_number As String,
                     postal_code As String, street_1 As String, street_2 As String, suburb As String, city As String, province As String, country As String,
                     account_type As String, bank_name As String, branch_code As String, account_number As String,
                     files As List(Of ThisIsMeFile), callback As String, activation_link As String, reason_text As String,
                     ByRef ErrorLog As String) As InviteResponse

      Dim inv As New InviteRequest(first_name, last_name, email_address, gender, title, files, activation_link, reason_text)
      Dim response As String
      'Dim response As String = DeleteAlert(inv.email_address, AlertType.ON_USER_REGISTRATION)
      'response = AddAlert(inv.email_address, AlertType.ON_USER_REGISTRATION)
      inv.SetIdentityModule(id_number, ThisIsMeAPI.id_type)
      If Not String.IsNullOrEmpty(mobile_number) Then inv.SetMobileNumberModule(mobile_number)
      inv.SetAddressModule(postal_code, street_1, street_2, suburb, city, province, country)
      inv.SetBankAccountModule(account_type, bank_name, branch_code, account_number)

      ErrorLog &= vbCrLf & "Before Register call"
      response = GetHttpResponseString(InviteMethod, inv.GetParamNames, inv.GetParamValues, inv.GetModules, files, ErrorLog)
      Dim ir As InviteResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(InviteResponse), response)
      ErrorLog &= vbCrLf & "After Register call"
      If ir.status <> RESPONSE_STATUS.ERROR Then
        ErrorLog &= vbCrLf & "Adding alerts"
        AddAlert(inv.email_address, AlertType.WHEN_A_USERS_VERIFICATION_STATUS_CHANGES, ir.response.tim_id)
        AddAlert(inv.email_address, AlertType.WHEN_USER_ADDS_SPECIFIED_MODULE_TO_PROFILE, ir.response.tim_id, {"identity", "mobile_number", "email_address", "bank_account", "address"})
        AddAlert(inv.email_address, AlertType.WHEN_USER_DELETES_SPECIFIED_MODULE_FROM_PROFILE, ir.response.tim_id, {"identity", "mobile_number", "email_address", "bank_account", "address"})
        AddAlert(inv.email_address, AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE, ir.response.tim_id, {"identity", "mobile_number", "email_address", "bank_account", "address"})
        'response = TokenConfirmation(ir.response.tim_id, "EAE91FA9-0F3D1690-D207F271")
      End If

      Return ir

    End Function

    Public Shared Function AppendBankDetails(tim_id As String, account_type As String, bank_name As String, branch_code As String, account_number As String) As InviteResponse

      Dim app As New AppendRequest With {.tim_id = tim_id}
      app.SetBankAccountModule(account_type, bank_name, branch_code, account_number)

      Dim response As String = GetHttpResponseString(UpdateMethod, app.GetParamNames, app.GetParamValues, app.GetModules)
      Dim ir As InviteResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(InviteResponse), response)
      If ir.status = RESPONSE_STATUS.ERROR Then
        response = GetHttpResponseString(AppendMethod, app.GetParamNames, app.GetParamValues, app.GetModules)
      End If
      response = GetHttpResponseString(AppendMethod, app.GetParamNames, app.GetParamValues, app.GetModules)

      Return ir

    End Function

    Public Shared Function VerificationStatus(tim_id As String, Optional identity_number As String = "") As VerificationStatusResponse

      Dim response As String = GetHttpResponseString(VerificationStatusMethod, {"tim_id"}, {tim_id})


      'response = GetHttpResponseString(VerificationStatusMethod, {"identity_number", "modules"}, {identity_number, "identity,address"})
      Dim obj As VerificationStatusResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(VerificationStatusResponse), response)

      Return obj

    End Function

    Public Shared Function Update(tim_id As String, modules() As ThisIsMeAPI.PersonRequestBase.c_modulebase)

      Dim upd As New UpdateRequest(tim_id, modules)
      Dim response As String
      response = GetHttpResponseString(UpdateMethod, upd.GetParamNames, upd.GetParamValues, upd.GetModules)
      Dim ir As InviteResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(InviteResponse), response)


    End Function

    Public Shared Function Append(tim_id As String)

      Dim app As New AppendRequest With {.tim_id = tim_id}
      app.SetMobileNumberModule("0845928047")
      app.SetAddressModule("1682", "2911 Midmar Drive", "Maxwell Drive", "Waterfall Country Village", "Johannesburg", "Gauteng", "South Africa")
      AddAlert("", AlertType.WHEN_USER_ADDS_SPECIFIED_MODULE_TO_PROFILE, app.tim_id)
      AddAlert("", AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE, app.tim_id)

      Dim p() = app.GetType.GetProperties(System.Reflection.BindingFlags.Instance + System.Reflection.BindingFlags.Public)
      Dim ParamNames(p.Length - 1) As String, ParamValues(p.Length - 1) As String
      For i As Integer = 0 To p.Length - 1
        ParamNames(i) = p(i).Name
        ParamValues(i) = CallByName(app, p(i).Name, Microsoft.VisualBasic.CallType.Get, Nothing)
      Next
      Dim response As String = GetHttpResponseString("/append/", ParamNames, ParamValues, app.GetModules)
      Dim ir As InviteResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(InviteResponse), response)


    End Function

    Public Shared Sub AddAlert(EmailAddress As String, AlertType As String, Optional tim_id As String = "", Optional Modules As String() = Nothing)

      If Modules IsNot Nothing AndAlso Modules.Count > 0 Then
        For Each m In Modules
          Dim response As String = GetHttpResponseString(AlertMethod, {"alert_type", "callback_url", "email_address", "tim_id", "module"}, {AlertType, CallbackURL, EmailAddress, tim_id, m})
        Next
      Else
        Dim response As String = GetHttpResponseString(AlertMethod, {"alert_type", "callback_url", "email_address", "tim_id"}, {AlertType, CallbackURL, EmailAddress, tim_id})
      End If
      'Return response

    End Sub

    Public Shared Function DeleteAlert(EmailAddress As String, AlertType As String)

      Dim response As String = GetHttpResponseString(AlertsList, Nothing)
      Dim base As AlertResponseBase = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AlertResponseBase)(response)

      If base IsNot Nothing AndAlso base.status = RESPONSE_STATUS.SUCCESS Then
        Dim obj As AlertListResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(Of AlertListResponse)(response)
        For Each item In obj.response.Where(Function(f) String.IsNullOrEmpty(AlertType) OrElse f.alert_type = AlertType) 'also need to filter on email address
          response = GetHttpResponseString(AlertDelete, {"alert_id"}, {item.alert_id})
        Next
      End If
      Return response

    End Function

    Public Shared Function TokenConfirmation(tim_id As String, token As String) As String

      Dim response As String = GetHttpResponseString("/token_confirmation/", {"tim_id", "token", "password"}, {tim_id, token, "P@ssw0rd"})
      Return response

    End Function

    Public Shared Function GetPerson(tim_id As String) As String

      Dim response As String = GetHttpResponseString("/get/",
                                                     {"tim_id", "modules"},
                                                     {tim_id, "{""optional_modules"":[""mobile_number""],""required_modules"":[""identity"",""email_address""],""include_supporting_docs"":false}"})
      Dim x As String = response
      Dim o As Object = System.Web.Helpers.Json.Decode(x)
      Dim authorisation_token As String = o.response.authorisation_token
      response = GetHttpResponseString("/get/",
                                       {"tim_id", "authorisation_token"},
                                       {tim_id, authorisation_token})


      Return response


    End Function

    Public Shared Function Invite(first_name As String, last_name As String, email_address As String, gender As String, title As String,
                     callback As String, activation_link As String, reason_text As String, ByRef ErrorLog As String) As InviteResponse

      Dim inv As New InviteRequest(first_name, last_name, email_address, gender, title, New List(Of ThisIsMeFile), activation_link, reason_text)
      Dim response As String

      ErrorLog &= vbCrLf & "Before Register call"
      response = GetHttpResponseString(InviteMethod, inv.GetParamNames, inv.GetParamValues, inv.GetModules, inv.files, ErrorLog)
      Dim ir As InviteResponse = Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(InviteResponse), response)
      ErrorLog &= vbCrLf & "After Register call"
      Return ir

    End Function

    Public Shared Function AppendIdentityModule(tim_id As String, email_address As String, id_number As String, id_copy As ThisIsMeFile)

      Dim app As New AppendRequest With {.tim_id = tim_id}

      app.SetIdentityModule(id_number, ThisIsMeAPI.id_type)
      If id_copy IsNot Nothing Then app.files = New List(Of ThisIsMeFile) From {id_copy}
      Dim response As String = GetHttpResponseString(AppendMethod, app.GetParamNames, app.GetParamValues, app.GetModules, app.files, "")

      ETLib.API.ThisIsMeAPI.AddAlert(email_address, ETLib.API.ThisIsMeAPI.AlertType.USER_MODULE_STATUS_CHANGE, tim_id, {ModuleTypeNames.identity})
      ETLib.API.ThisIsMeAPI.AddAlert(email_address, ETLib.API.ThisIsMeAPI.AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE, tim_id, {ModuleTypeNames.identity})
      Return response

    End Function

    Public Shared Function AppendAddressModule(tim_id As String, email_address As String,
                                               postal_code As String, street_1 As String, street_2 As String, suburb As String, city As String, province As String, country As String,
                                               proof_of_address As ThisIsMeFile)

      Dim app As New AppendRequest With {.tim_id = tim_id}
      app.SetAddressModule(postal_code, street_1, street_2, suburb, city, province, country)
      If proof_of_address IsNot Nothing Then app.files = New List(Of ThisIsMeFile) From {proof_of_address}
      Dim response As String = GetHttpResponseString(AppendMethod, app.GetParamNames, app.GetParamValues, app.GetModules, app.files, "")

      ETLib.API.ThisIsMeAPI.AddAlert(email_address, ETLib.API.ThisIsMeAPI.AlertType.USER_MODULE_STATUS_CHANGE, tim_id, {ModuleTypeNames.address})
      ETLib.API.ThisIsMeAPI.AddAlert(email_address, ETLib.API.ThisIsMeAPI.AlertType.WHEN_USER_UPDATES_SPECIFIED_MODULE_IN_PROFILE, tim_id, {ModuleTypeNames.address})
      Return response

    End Function


    Public Shared Function AppendTaxModule(tim_id As String, email_address As String, tax_number As String, tax_doc_copy As ThisIsMeFile)

      Dim app As New AppendRequest With {.tim_id = tim_id}

      app.SetTaxNumberModule(tax_number)
      If tax_doc_copy IsNot Nothing Then app.files = New List(Of ThisIsMeFile) From {tax_doc_copy}
      Dim response As String = GetHttpResponseString(AppendMethod, app.GetParamNames, app.GetParamValues, app.GetModules, app.files, "")

      ETLib.API.ThisIsMeAPI.AddAlert(email_address, ETLib.API.ThisIsMeAPI.AlertType.USER_MODULE_STATUS_CHANGE, tim_id, {ModuleTypeNames.taxNumber})
      ETLib.API.ThisIsMeAPI.AddAlert(email_address, ETLib.API.ThisIsMeAPI.AlertType.WHEN_A_USERS_VERIFICATION_STATUS_CHANGES, tim_id, {ModuleTypeNames.taxNumber})
      Return response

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

    Public Shared Function GetHttpResponseString(MethodName As String, ParamNames() As String, ParamValues() As String,
                                                 Optional Modules As Object = Nothing, Optional files As List(Of ThisIsMeFile) = Nothing,
                                                 Optional ByRef ErrorLog As String = "") As String

      Dim address As String = API_DOMAIN & MethodName
      Dim client = New RestClient(address)
      Dim request = New RestRequest(Method.POST)
      ErrorLog &= vbCrLf & "Creating certificate"
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificateFile, CertificatePassword)
      client.ClientCertificates = New System.Security.Cryptography.X509Certificates.X509CertificateCollection
      client.ClientCertificates.Add(certificate)
      ErrorLog &= vbCrLf & String.Format("Cert. details: {0}", certificate.ToString)
      For i As Integer = 0 To ParamNames.Count - 1
        If Not String.IsNullOrEmpty(ParamValues(i)) Then request.AddParameter(ParamNames(i), ParamValues(i), ParameterType.GetOrPost)
      Next
      If Modules IsNot Nothing AndAlso (Not Modules.GetType.IsArray OrElse Modules.GetType.IsArray AndAlso Modules.Length > 0) Then request.AddParameter("modules", request.JsonSerializer.Serialize(Modules), ParameterType.GetOrPost)
      If files IsNot Nothing Then
        For Each f In files
          request.AddFile(String.Format("{0}[]", f.module), f.file, f.filename)
        Next
      End If
      ErrorLog &= vbCrLf & "Request Parameters"
      For Each p In request.Parameters
        ErrorLog &= vbCrLf & String.Format("{0}{1}", vbTab, p.ToString)
      Next

      Dim response As IRestResponse
      Try
        response = client.Execute(request)
      Catch ex As Exception
        ErrorLog &= vbCrLf & vbCrLf & String.Format("Error during sending request: {0}", Singular.Debug.RecurseExceptionMessage(ex))
        Throw ex
      End Try
      If response.ErrorException IsNot Nothing Then
        ErrorLog &= vbCrLf & vbCrLf & String.Format("Request errors: {0} - {1}", response.ErrorMessage, Singular.Debug.RecurseExceptionMessage(response.ErrorException))
      End If
      ErrorLog &= vbCrLf & vbCrLf & String.Format("Response Content: {0}", response.Content)
      Return response.Content

    End Function

    Public Shared Function GetHttpResponseString(MethodName As String, JsonModel As Object) As String

      Dim address As String = API_DOMAIN & MethodName
      Dim client = New RestClient(address)
      Dim request = New RestRequest(Method.POST)
      Dim certificate As X509Certificate2 = New X509Certificate2(CertificateFile, CertificatePassword)
      client.ClientCertificates = New System.Security.Cryptography.X509Certificates.X509CertificateCollection
      client.ClientCertificates.Add(certificate)
      If JsonModel IsNot Nothing Then request.AddJsonBody(JsonModel)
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
      req.ClientCertificates.Add(System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromCertFile(CertificateFile))

      req.Method = "GET"
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Using sr As New IO.StreamReader(resp)
          Return sr.ReadToEnd()
        End Using
      End Using

    End Function

#End Region

#Region " JSON Objects "

    Public Enum [module]
      identity
      mobile_number
      email_address
      bank_account
      address
      tax
    End Enum

    Public Class ModuleTypeNames
      Public Const identity As String = "identity"
      Public Const mobile_number As String = "mobile_number"
      Public Const email_address As String = "email_address"
      Public Const bank_account As String = "bank_account"
      Public Const address As String = "address"
      Public Const taxNumber As String = "tax"
    End Class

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

    Public Class PersonRequestBase

      Public Enum ModuleTypes
        identity
        mobile_number
        email_address
        bank_account
        address
        tax
      End Enum

      Protected Sub New()
        modules = {}
      End Sub

      Protected Property modules() As c_module()
      Public Function GetModules() As c_module()
        Return modules
      End Function

      Protected Property ParamNames() As String()
      Public Function GetParamNames() As String()
        If ParamValues Is Nothing OrElse ParamNames Is Nothing Then PopulateParams()
        Return ParamNames
      End Function

      Protected Property ParamValues() As String()
      Public Function GetParamValues() As String()
        If ParamValues Is Nothing OrElse ParamNames Is Nothing Then PopulateParams()
        Return ParamValues
      End Function

      Private Sub PopulateParams()
        Dim p() = Me.GetType.GetProperties(System.Reflection.BindingFlags.Instance + System.Reflection.BindingFlags.Public).Where(Function(f) f.Name <> "files").ToArray
        ReDim ParamNames(p.Length - 1), ParamValues(p.Length - 1)
        For i As Integer = 0 To p.Length - 1
          ParamNames(i) = p(i).Name
          ParamValues(i) = CallByName(Me, p(i).Name, Microsoft.VisualBasic.CallType.Get, Nothing)
        Next
      End Sub

      Public Function GetModule(mt As ModuleTypes) As c_modulebase

        Dim obj As c_module = modules.Where(Function(f) f.ModuleType = mt).FirstOrDefault
        If obj Is Nothing Then
          ReDim Preserve modules(modules.Length)
          Select Case mt
            Case ModuleTypes.address
              obj = New c_module(mt, New c_address)
            Case ModuleTypes.bank_account
              obj = New c_module(mt, New c_bank_account)
            Case ModuleTypes.email_address
              obj = New c_module(mt, New c_email_address)
            Case ModuleTypes.identity
              obj = New c_module(mt, New c_identity)
            Case ModuleTypes.mobile_number
              obj = New c_module(mt, New c_mobile_number)
            Case ModuleTypes.tax
              obj = New c_module(mt, New c_tax_number)
          End Select
          modules(modules.Length - 1) = obj
        End If
        Return obj.data

      End Function

      Public Sub SetModule([module] As c_modulebase)
        For i As Integer = 0 To GetModules.Length - 1
          If GetModules(i).ModuleType = [module].ModuleType Then
            GetModules(i).data = [module]
            Exit Sub
          End If
        Next
        ReDim Preserve modules(modules.Length)
        modules(modules.Length - 1) = New c_module([module].ModuleType, [module])
      End Sub

#Region " modules"

      Public Sub SetIdentityModule(identity_number As String, identity_type As String, Optional identity_country As String = "ZA")
        DirectCast(GetModule(ModuleTypes.identity), c_identity).identity_number = identity_number
        DirectCast(GetModule(ModuleTypes.identity), c_identity).identity_country = identity_country
        DirectCast(GetModule(ModuleTypes.identity), c_identity).identity_type = identity_type
      End Sub

      Sub SetMobileNumberModule(mobile_number As String, Optional country_code As String = "ZA")
        DirectCast(GetModule(ModuleTypes.mobile_number), c_mobile_number).mobile_number = mobile_number
        DirectCast(GetModule(ModuleTypes.mobile_number), c_mobile_number).mobile_country = country_code
      End Sub

      Sub SetEmailAddressModule(email_address As String)
        DirectCast(GetModule(ModuleTypes.email_address), c_email_address).email_address = email_address
      End Sub

      Sub SetBankAccountModule(account_type As String, bank_name As String, branch_code As String, account_number As String)
        DirectCast(GetModule(ModuleTypes.bank_account), c_bank_account).account_type = account_type
        DirectCast(GetModule(ModuleTypes.bank_account), c_bank_account).bank_name = bank_name
        DirectCast(GetModule(ModuleTypes.bank_account), c_bank_account).branch_code = branch_code
        DirectCast(GetModule(ModuleTypes.bank_account), c_bank_account).account_number = account_number
      End Sub

      Sub SetAddressModule(postal_code As String, street_1 As String, street_2 As String, suburb As String, city As String, province As String, country As String)
        DirectCast(GetModule(ModuleTypes.address), c_address).postal_code = postal_code
        DirectCast(GetModule(ModuleTypes.address), c_address).street_1 = street_1
        DirectCast(GetModule(ModuleTypes.address), c_address).street_2 = street_2
        DirectCast(GetModule(ModuleTypes.address), c_address).city = city
        DirectCast(GetModule(ModuleTypes.address), c_address).suburb = suburb
        DirectCast(GetModule(ModuleTypes.address), c_address).province = province
        DirectCast(GetModule(ModuleTypes.address), c_address).country = country
      End Sub

      Sub SetTaxNumberModule(taxNumber As String)
        DirectCast(GetModule(ModuleTypes.tax), c_tax_number).tax_number = taxNumber
      End Sub

#End Region

#Region " module classes "

      Public Class c_modulebase
        Friend ModuleType As ModuleTypes
        Public Sub New(ModuleType As ModuleTypes)
          Me.ModuleType = ModuleType
        End Sub
      End Class

      Public Class c_identity
        Inherits c_modulebase

        Public Sub New()
          MyBase.New(ModuleTypes.identity)
        End Sub

        Public Property identity_number As String = ""
        Public Property identity_country As String = "ZA"
        Public Property identity_type As String = ThisIsMeAPI.id_type

      End Class

      Public Class c_email_address
        Inherits c_modulebase

        Public Sub New()
          MyBase.New(ModuleTypes.email_address)
        End Sub
        Public Property email_address As String = ""
      End Class

      Public Class c_tax_number
        Inherits c_modulebase
        Public Sub New()
          MyBase.New(ModuleTypes.tax)
        End Sub
        Public Property tax_number As String = ""
      End Class

      Public Class c_mobile_number
        Inherits c_modulebase

        Public Sub New()
          MyBase.New(ModuleTypes.mobile_number)
        End Sub

        Public Property mobile_number As String = ""
        Public Property mobile_country As String = "ZA"

      End Class

      Public Class c_address
        Inherits c_modulebase

        Public Sub New()
          MyBase.New(ModuleTypes.address)
        End Sub

        Public Property postal_code As String = "" 'required: false
        Public Property street_1 As String = "" 'required: true
        Public Property street_2 As String = "" 'required: false
        Public Property city As String = "" 'required: true
        Public Property suburb As String = "" 'required: true
        Public Property province As String = "" 'required: true
        Public Property country As String = "" 'required: true
      End Class

      Public Class c_bank_account
        Inherits c_modulebase

        Public Sub New()
          MyBase.New(ModuleTypes.bank_account)
        End Sub

        Public Property account_type As String
        Public Property bank_name As String
        Public Property branch_code As String
        Public Property account_number As String
        Public Property country_code As String = "ZA"

      End Class

      Public Class c_module
        Public Sub New(ModuleType As ModuleTypes, data As c_modulebase)
          Me.ModuleType = ModuleType
          Me.data = data
        End Sub

        Friend ModuleType As ModuleTypes
        Public ReadOnly Property [module] As String
          Get
            Return ModuleType.ToString
          End Get
        End Property
        Public Property data As c_modulebase
      End Class

#End Region

    End Class

    Public Class UpdateRequest
      Inherits PersonRequestBase

      Public Sub New(tim_id As String, modules() As c_modulebase)

        Me.tim_id = tim_id
        For i As Integer = 0 To modules.Length - 1
          Me.SetModule(modules(i))
        Next

      End Sub

      Public Property tim_id As String = ""

    End Class

    Public Class InviteRequest
      Inherits PersonRequestBase

      Public Sub New(first_name As String, last_name As String, email_address As String, gender As String, title As String,
                     files As List(Of ThisIsMeFile), activation_link As String, reason_text As String)

        Me.first_name = first_name
        Me.last_name = last_name
        Me.email_address = email_address
        Me.gender = gender
        Me.title = title
        Me.files = files
        Me.activation_link = activation_link
        Me.reason_text = reason_text

        modules = {}
        'ReDim Preserve modules(modules.Length)
        'modules(modules.Length - 1) = New c_module(ModuleTypes.identity, New c_identity)

      End Sub

      Public Property first_name As String = ""
      Public Property last_name As String = ""
      Public Property email_address As String = ""
      Public Property gender As String = ""
      Public Property title As String = ""
      Public Property files As List(Of ThisIsMeFile)
      Public Property activation_link As String = ""
      Public Property reason_text As String = ""
      Public Property password As String = "P@ssw0rd"

    End Class

    Public Class InviteResponse
      Inherits ThisIsMeResponseBase(Of ResponseObjectClass)

      Public Class ResponseObjectClass
        Inherits ResponseObjectClassBase(Of ResponseObjectClass)

        Public Property tim_id As String
        Public Property error_code As String
        Public Property description As String
        Public Property extended_info As String

      End Class

    End Class

    Public Class AlertResponseBase
      Inherits ThisIsMeBase
    End Class

    Public Class AlertListResponse
      Inherits ThisIsMeBase
      Public Property response As AlertResponse()

      Public Class AlertResponse
        Public Property alert_id As String
        Public Property end_user As String
        Public Property alert_type As String
        Public Property [module] As Object
        Public Property callback_url As String
      End Class

    End Class

    Public Class AppendRequest
      Inherits PersonRequestBase

      Public Property tim_id As String = ""
      Public Property files As List(Of ThisIsMeFile)

    End Class

    Public Class IDCheckResponse
      Inherits ThisIsMeResponseBase(Of ResponseObjectClass)

      Public Class ResponseObjectClass
        Inherits ResponseObjectClassBase(Of ResponseObjectClass)

        Public Property identity_type As String '(STRING, e.g. ID, DRIVERS, PASSPORT)
        Public Property identity_number As String '
        Public Property issuing_country As String '(ISO 3166-1 alpha-2 Country Code)
        Public Property citizenship As String '(STRING, e.g. CITIZEN, RESIDENT, NON_RESIDENT)
        Public Property first_name As String '(STRING - ALPHA, DASH and SPACE)
        Public Property second_names As String '(STRING - ALPHA, DASH and SPACE)
        Public Property surname As String '(STRING - ALPHA, DASH and SPACE)
        Public Property gender As String '(STRING - M or F)
        Public Property date_of_birth As Date '(DATE - YYYYMMDD)
        Public Property age As Integer '(INTEGER)
        Public Property vital_status As String '(STRING, e.g DECEASED, ALIVE)
        Public ReadOnly Property has_tim_profile As Boolean '(BOOL - TRUE or FALSE)
          Get
            Return Not String.IsNullOrEmpty(tim_id)
          End Get
        End Property
        Public Property photo As String '- URL Encoded Base64 string of the image data of the identity photo,
        Public Property tim_id As String '(STRING, e.g. ID, DRIVERS, PASSPORT)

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
        Public Property verification_status As String

      End Class

    End Class

    Public Class AppendAddressResponse
      Inherits ThisIsMeBase


    End Class

    Public Class ThisIsMeFile

      Public [module] As String
      Public file() As Byte
      Public filename As String

      Public Sub New([module] As [module], file() As Byte, filename As String)
        Select Case [module]
          Case ThisIsMeAPI.module.address
            Me.module = ModuleTypeNames.address
          Case ThisIsMeAPI.module.bank_account
            Me.module = ModuleTypeNames.bank_account
          Case ThisIsMeAPI.module.email_address
            Me.module = ModuleTypeNames.email_address
          Case ThisIsMeAPI.module.identity
            Me.module = ModuleTypeNames.identity
          Case ThisIsMeAPI.module.mobile_number
            Me.module = ModuleTypeNames.mobile_number
        End Select
        'Me.module = [module]
        Me.file = file
        Me.filename = filename
      End Sub

    End Class

    Public Class Callback
      Public Property timestamp As String
      Public Property tim_id As String
      Public Property [event] As String
      Public Property trigger_parameters As CallbackParameter()

      Public Class CallbackParameter
        Public Property field As String
        Public Property term As String
      End Class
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