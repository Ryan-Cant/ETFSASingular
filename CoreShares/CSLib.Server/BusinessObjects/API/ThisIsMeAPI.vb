Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography.X509Certificates

Namespace API

  Public Class ThisIsMeAPI
    Inherits APIBase

#Region " API Details "

    Private Shared Property BaseAddress As String = "https://uat.api.thisisme.com/" '"http://sandbox.thisisme.com"
    Private Shared Property consumer_key As String = "YQgzHn3sw5DZVn57QZf6Ad5Z"
    Private Shared Property consumer_secret As String = "krrxgdPkmVyc2KFkxDPr8Dsg"
    Private Shared Property consumer_id As String = "STOCKSHOP"
    Private Shared Property consumer_password As String = "Nrrh5wDLTsyp8XpEEBr4ZWSY"
    Private Const id_type As String = "ID,ZA"
    Private Const CertificatePath As String = "C:\Clients\CoreShares\Certificates\mail.singular.co.za.pem"

    Private Property access_token_ttl As Integer = 15 'in minutes
    Property access_token As String = ""
    Private Property access_token_expiredate As Date

#End Region

#Region " API Method Names "

    Private Const AuthenticateMethod As String = "authentication"
    Private Const AvailableModulesMethod As String = "available_calls"
    Private Const VerificationStatusMethod As String = "verification_status"
    Private Const InviteMethod As String = "invite"
    Private Const IDCheckMethod As String = "id_check"
    Private Const GetMethod As String = "get"

#End Region

    '#Region " API Authentication "

    '    Public ReadOnly Property TokenExpired As Boolean
    '      Get
    '        Return access_token_expiredate.CompareTo(Now) < 0
    '      End Get
    '    End Property

    '    Public Function Authenticate() As Boolean

    '      If Security.CSWebSecurity.CurrentIdentity Is Nothing OrElse Not Security.CSWebSecurity.CurrentIdentity.IsAuthenticated Then Return False

    '      If TokenExpired OrElse String.IsNullOrEmpty(access_token) Then

    '        Dim response As String = GetHttpResponseString(BaseAddress, AuthenticateMethod,
    '                                                       {"consumer_key", "consumer_secret", "consumer_id", "consumer_password", "ttl"},
    '                                                       {consumer_key, consumer_secret, consumer_id, consumer_password, access_token_ttl})
    '        Dim token As New ThisIsMeAuthenticateToken
    '        Dim js As New Singular.Web.Data.JS.StatelessJSSerialiser(token)
    '        js.Deserialise(response)

    '        Me.access_token = ""
    '        If token.status = "SUCCESS" Then
    '          Me.access_token_expiredate = token.timestamp.ToLocalTime.AddMinutes(access_token_ttl)
    '          Me.access_token = token.access_token
    '          Return True
    '        Else
    '          Return False
    '        End If

    '      End If
    '      Return True

    '    End Function

    '#End Region

    Public Shared Function GetAvailableModulesMethod()

      'Dim address As String = BaseAddress
      'If Not address.EndsWith("/") Then address &= "/"
      'address &= AvailableModulesMethod
      'If Not address.EndsWith("/") Then address &= "/"

      'If Not address.EndsWith("?") Then address &= "?"

      'If address.EndsWith("&") Then address = address.Substring(0, address.Length - 1)

      'If Net.ServicePointManager.ServerCertificateValidationCallback Is Nothing Then
      '  Net.ServicePointManager.ServerCertificateValidationCallback = Function(sender, cert, chain, sslpolicy)
      '                                                                  Return ValidateServerCertificate(sender, cert, chain, sslpolicy)
      '                                                                End Function
      'End If
      Dim address As String = "https://uat.api.thisisme.com/available_calls/"
      Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(address)

      Dim publicCert As String = IO.File.ReadAllText("C:\Clients\CoreShares\Certificates\mail.singular.co.za.pem")
      Dim privateKey As String = IO.File.ReadAllText("C:\Clients\CoreShares\Certificates\privateKey.key")

      Dim certBuffer() As Byte = GetBytesFromPEM(publicCert, PemStringType.Certificate)
      Dim keyBuffer() As Byte = GetBytesFromPEM(privateKey, PemStringType.PrivateKey)

      Dim certificate As X509Certificate2 = New X509Certificate2(certBuffer, "")

      Dim prov As System.Security.Cryptography.RSACryptoServiceProvider = DecodeRsaPrivateKey(keyBuffer)
      certificate.PrivateKey = prov
      req.ClientCertificates.Add(certificate)

      Try
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            Return sr.ReadToEnd()
          End Using
        End Using
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try



      'If Authenticate() Then
      'Dim response As String = GetHttpResponseString(BaseAddress, AvailableModulesMethod)
      'Return response
      'Else
      'Return ""
      'End If

    End Function

    Public Shared Function GetBytesFromPEM(pemString As String, type As PemStringType) As Byte()
      Dim header As String
      Dim footer As String

      Select Case type
        Case PemStringType.Certificate
          header = "-----BEGIN CERTIFICATE-----"
          footer = "-----END CERTIFICATE-----"
          Exit Select
        Case PemStringType.RsaPrivateKey
          header = "-----BEGIN RSA PRIVATE KEY-----"
          footer = "-----END RSA PRIVATE KEY-----"
        Case PemStringType.PrivateKey
          header = "-----BEGIN PRIVATE KEY-----"
          footer = "-----END PRIVATE KEY-----"
          Exit Select
        Case Else
          Return Nothing
      End Select

      Dim start As Integer = pemString.IndexOf(header) + header.Length
      Dim [end] As Integer = pemString.IndexOf(footer, start) - start
      Return Convert.FromBase64String(pemString.Substring(start, [end]))
    End Function

    Public Enum PemStringType
      Certificate
      RsaPrivateKey
      PrivateKey
    End Enum

    Public Shared Function DecodeIntegerSize(rd As System.IO.BinaryReader) As Integer
      Dim byteValue As Byte
      Dim count As Integer

      byteValue = rd.ReadByte()
      If byteValue <> &H2 Then
        ' indicates an ASN.1 integer value follows
        Return 0
      End If

      byteValue = rd.ReadByte()
      If byteValue = &H81 Then
        ' data size is the following byte
        count = rd.ReadByte()
      ElseIf byteValue = &H82 Then
        Dim hi As Byte = rd.ReadByte()
        ' data size in next 2 bytes
        Dim lo As Byte = rd.ReadByte()
        count = BitConverter.ToUInt16({lo, hi}, 0)
      Else
        ' we already have the data size
        count = byteValue
      End If

      'remove high order zeros in data
      While rd.ReadByte() = &H0
        count -= 1
      End While
      rd.BaseStream.Seek(-1, System.IO.SeekOrigin.Current)

      Return count
    End Function

    Public Shared Function AlignBytes(inputBytes As Byte(), alignSize As Integer) As Byte()
      Dim inputBytesSize As Integer = inputBytes.Length

      If (alignSize <> -1) AndAlso (inputBytesSize < alignSize) Then
        Dim buf As Byte() = New Byte(alignSize - 1) {}
        For i As Integer = 0 To inputBytesSize - 1
          buf(i + (alignSize - inputBytesSize)) = inputBytes(i)
        Next
        Return buf
      Else
        ' Already aligned, or doesn't need alignment
        Return inputBytes
      End If
    End Function


    Public Shared Function DecodeRsaPrivateKey(privateKeyBytes As Byte()) As System.Security.Cryptography.RSACryptoServiceProvider
      Dim ms As New IO.MemoryStream(privateKeyBytes)
      Dim rd As New IO.BinaryReader(ms)

      Try
        Dim byteValue As Byte
        Dim shortValue As UShort

        shortValue = rd.ReadUInt16()

        Select Case shortValue
          Case &H8130
            ' If true, data is little endian since the proper logical seq is 0x30 0x81
            rd.ReadByte()
            'advance 1 byte
            Exit Select
          Case &H8230
            rd.ReadInt16()
            'advance 2 bytes
            Exit Select
          Case Else
            System.Diagnostics.Debug.Assert(False)
            ' Improper ASN.1 format
            Return Nothing
        End Select

        shortValue = rd.ReadUInt16()
        If shortValue <> &H102 Then
          ' (version number)
          System.Diagnostics.Debug.Assert(False)
          ' Improper ASN.1 format, unexpected version number
          Return Nothing
        End If

        byteValue = rd.ReadByte()
        If byteValue <> &H0 Then
          System.Diagnostics.Debug.Assert(False)
          ' Improper ASN.1 format
          Return Nothing
        End If

        ' The data following the version will be the ASN.1 data itself, which in our case
        ' are a sequence of integers.

        ' In order to solve a problem with instancing RSACryptoServiceProvider
        ' via default constructor on .net 4.0 this is a hack
        Dim parms As New System.Security.Cryptography.CspParameters()
        parms.Flags = System.Security.Cryptography.CspProviderFlags.NoFlags
        parms.KeyContainerName = Guid.NewGuid().ToString().ToUpperInvariant()
        parms.ProviderType = If(((Environment.OSVersion.Version.Major > 5) OrElse ((Environment.OSVersion.Version.Major = 5) AndAlso (Environment.OSVersion.Version.Minor >= 1))), &H18, 1)

        Dim rsa As New System.Security.Cryptography.RSACryptoServiceProvider(parms)
        Dim rsAparams As New System.Security.Cryptography.RSAParameters()

        rsAparams.Modulus = rd.ReadBytes(DecodeIntegerSize(rd))

        ' Argh, this is a pain.  From emperical testing it appears to be that RSAParameters doesn't like byte buffers that
        ' have their leading zeros removed.  The RFC doesn't address this area that I can see, so it's hard to say that this
        ' is a bug, but it sure would be helpful if it allowed that. So, there's some extra code here that knows what the
        ' sizes of the various components are supposed to be.  Using these sizes we can ensure the buffer sizes are exactly
        ' what the RSAParameters expect.  Thanks, Microsoft.
        Dim traits As New RSAParameterTraits(rsAparams.Modulus.Length * 8)

        rsAparams.Modulus = AlignBytes(rsAparams.Modulus, traits.size_Mod)
        rsAparams.Exponent = AlignBytes(rd.ReadBytes(DecodeIntegerSize(rd)), traits.size_Exp)
        rsAparams.D = AlignBytes(rd.ReadBytes(DecodeIntegerSize(rd)), traits.size_D)
        rsAparams.P = AlignBytes(rd.ReadBytes(DecodeIntegerSize(rd)), traits.size_P)
        rsAparams.Q = AlignBytes(rd.ReadBytes(DecodeIntegerSize(rd)), traits.size_Q)
        rsAparams.DP = AlignBytes(rd.ReadBytes(DecodeIntegerSize(rd)), traits.size_DP)
        rsAparams.DQ = AlignBytes(rd.ReadBytes(DecodeIntegerSize(rd)), traits.size_DQ)
        rsAparams.InverseQ = AlignBytes(rd.ReadBytes(DecodeIntegerSize(rd)), traits.size_InvQ)

        rsa.ImportParameters(rsAparams)
        Return rsa
      Catch generatedExceptionName As Exception
        System.Diagnostics.Debug.Assert(False)
        Return Nothing
      Finally
        rd.Close()
      End Try
    End Function

    Private Class RSAParameterTraits

      Public Sub New(modulusLengthInBits As Integer)
        ' The modulus length is supposed to be one of the common lengths, which is the commonly referred to strength of the key,
        ' like 1024 bit, 2048 bit, etc.  It might be a few bits off though, since if the modulus has leading zeros it could show
        ' up as 1016 bits or something like that.
        Dim assumedLength As Integer = -1
        Dim logbase As Double = Math.Log(modulusLengthInBits, 2)
        If logbase = CInt(logbase) Then
          ' It's already an even power of 2
          assumedLength = modulusLengthInBits
        Else
          ' It's not an even power of 2, so round it up to the nearest power of 2.
          assumedLength = CInt(logbase + 1.0)
          assumedLength = CInt(Math.Pow(2, assumedLength))
          ' Can this really happen in the field?  I've never seen it, so if it happens
          ' you should verify that this really does the 'right' thing!
          System.Diagnostics.Debug.Assert(False)
        End If

        Select Case assumedLength
          Case 1024
            Me.size_Mod = &H80
            Me.size_Exp = -1
            Me.size_D = &H80
            Me.size_P = &H40
            Me.size_Q = &H40
            Me.size_DP = &H40
            Me.size_DQ = &H40
            Me.size_InvQ = &H40
            Exit Select
          Case 2048
            Me.size_Mod = &H100
            Me.size_Exp = -1
            Me.size_D = &H100
            Me.size_P = &H80
            Me.size_Q = &H80
            Me.size_DP = &H80
            Me.size_DQ = &H80
            Me.size_InvQ = &H80
            Exit Select
          Case 4096
            Me.size_Mod = &H200
            Me.size_Exp = -1
            Me.size_D = &H200
            Me.size_P = &H100
            Me.size_Q = &H100
            Me.size_DP = &H100
            Me.size_DQ = &H100
            Me.size_InvQ = &H100
            Exit Select
          Case Else
            System.Diagnostics.Debug.Assert(False)
            ' Unknown key size?
            Exit Select
        End Select
      End Sub

      Public size_Mod As Integer = -1
      Public size_Exp As Integer = -1
      Public size_D As Integer = -1
      Public size_P As Integer = -1
      Public size_Q As Integer = -1
      Public size_DP As Integer = -1
      Public size_DQ As Integer = -1
      Public size_InvQ As Integer = -1

    End Class

    Public Shared Function ValidateServerCertificate(sender As Object, certificate As X509Certificate, chain As X509Chain, sslPolicyErrors__1 As System.Net.Security.SslPolicyErrors) As Boolean

      If sslPolicyErrors__1 = Net.Security.SslPolicyErrors.None Then
        Return True
      End If

      Dim privateChain As New X509Chain()
      privateChain.ChainPolicy.RevocationMode = X509RevocationMode.Offline

      Dim cert2 As New X509Certificate2(certificate)
      Dim signerCert2 As New X509Certificate2("C:\Clients\CoreShares\Certificates\thisisme_ca_bundle.PEM")

      privateChain.ChainPolicy.ExtraStore.Add(signerCert2)
      privateChain.Build(cert2)

      Dim isValid As Boolean = True

      For Each chainStatus As X509ChainStatus In privateChain.ChainStatus
        If chainStatus.Status <> X509ChainStatusFlags.NoError Then
          isValid = False
          Exit For
        End If
      Next

      Return isValid
    End Function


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
      Dim data = New System.Text.StringBuilder
      data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      data.Append("&tim_id=" + System.Net.WebUtility.UrlEncode(TimID))
      data.Append("&modules=" + System.Net.WebUtility.UrlEncode("fica"))
      Dim response As String = GetHttpResponseString(BaseAddress, GetMethod, data.ToString)
      Return response
      'End If
      'Return Nothing

    End Function

    Public Function IDCheck(IDNumber As String) As IDCheckResponse

      'If Authenticate() Then
      Dim data = New System.Text.StringBuilder
      data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      data.Append("&identity_number=" + System.Net.WebUtility.UrlEncode(IDNumber))
      data.Append("&identity_type=" + System.Net.WebUtility.UrlEncode(ThisIsMeAPI.id_type))
      Dim response As String = GetHttpResponseString(BaseAddress, IDCheckMethod, data.ToString)
      Return Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(IDCheckResponse), response)
      'End If
      'Return Nothing

    End Function

    Public Function VerificationStatus(IDNumber As String, Optional TimID As String = "") As VerificationStatusResponse

      'If Authenticate() Then
      Dim data = New System.Text.StringBuilder
      data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      If Not String.IsNullOrEmpty(TimID) Then data.Append("&tim_id=" + System.Net.WebUtility.UrlEncode(TimID))
      If String.IsNullOrEmpty(TimID) Then data.Append("&identity_number=" + System.Net.WebUtility.UrlEncode(IDNumber))
      data.Append("&identity_type=" + System.Net.WebUtility.UrlEncode(ThisIsMeAPI.id_type))
      data.Append("&notify_on_update=" + System.Net.WebUtility.UrlEncode("True"))
      Dim response As String = GetHttpResponseString(BaseAddress, VerificationStatusMethod, data.ToString)
      Return Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(VerificationStatusResponse), response)
      'End If
      'Return Nothing

    End Function

    Public Function UpdateAddress(TimID As String, AppendAddressData As AppendAddressData) As AppendAddressResponse

      'If Authenticate() Then
      Dim data = New System.Text.StringBuilder
      data.Append("access_token=" + System.Net.WebUtility.UrlEncode(access_token))
      data.Append("&tim_id=" + System.Net.WebUtility.UrlEncode(TimID))
      Dim js As New Singular.Web.Data.JS.StatelessJSSerialiser(AppendAddressData)
      data.Append("&data=" + System.Net.WebUtility.UrlEncode(js.GetJSon))
      data.Append("&notify_on_action=" + System.Net.WebUtility.UrlEncode("True"))
      Dim response As String = GetHttpResponseString(BaseAddress, VerificationStatusMethod, data.ToString)
      Return Singular.Web.Data.JS.StatelessJSSerialiser.DeserialiseObject(GetType(AppendAddressResponse), response)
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

    Public Shared Function GetHttpResponseString(BaseURL As String, MethodName As String, URLEncodedData As String) As String

      Dim address As String = BaseAddress
      If Not address.EndsWith("/") Then address &= "/"
      address &= MethodName
      If Not address.EndsWith("/") Then address &= "/"

      Dim req As System.Net.HttpWebRequest = System.Net.WebRequest.Create(address)
      req.Method = "POST"
      req.ContentType = "application/x-www-form-urlencoded"
      Dim Bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(URLEncodedData)
      req.ContentLength = Bytes.Length
      Using stream As IO.Stream = req.GetRequestStream
        stream.Write(Bytes, 0, Bytes.Length)
      End Using

      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Using sr As New IO.StreamReader(resp)
          Return sr.ReadToEnd()
        End Using
      End Using

    End Function

    Public Shared Function GetHttpResponseString(BaseURL As String, MethodName As String, ParamNames() As String, ParamValues() As String) As String

      Dim address As String = BaseAddress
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

    Private Class ThisIsMeAuthenticateToken
      Inherits ThisIsMeBase

      Public Property access_token As String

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