Imports System.Net

Namespace API.GlobalAPI

  Public Class GlobalAPI
    Inherits APIBase

#Region " API Details "

    Private Shared ReadOnly API_USERNAME As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).API_UserName
    Private Shared ReadOnly API_PASSWORD As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).API_Password
    Private Shared ReadOnly API_DOMAIN As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).API_Domain

#End Region

#Region " Get HttpWebRequest Helpers "

    Private Shared Function GetAuthStringEnc() As String

      Dim authString As String = API_USERNAME + ":" + API_PASSWORD
      Dim authStringEnc = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(authString))
      Return authStringEnc

    End Function

    Friend Shared Function GetRequest(address As String, HttpWebRequestType As HttpWebRequestType, Json As String) As System.Net.HttpWebRequest

      ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11

      Dim req As System.Net.HttpWebRequest
      If address.ToLower.StartsWith("https") Then
        req = System.Net.WebRequest.Create(address)
      Else
        req = System.Net.WebRequest.Create(API_DOMAIN + address)
      End If
      req.Method = HttpWebRequestType.ToString
      req.Headers.Add("Authorization", "Basic " + GetAuthStringEnc())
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

    Friend Shared Function GetResponseStream(address As String, HttpWebRequestType As HttpWebRequestType, Optional Json As String = "", Optional ByRef [error] As String = "") As IO.Stream

      Dim req = GlobalAPI.GetRequest(address, HttpWebRequestType, Json)
      Dim result As String = ""
      Try
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, Json, result)
          Return resp
        End Using
      Catch ex As Net.WebException
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          [error] = sr.ReadToEnd()
          GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, String.Format("Error: {0}", Json), result)
          System.Diagnostics.Debug.Print([error])
        End Using
      End Try
      Return Nothing

    End Function

    Public Shared Function GetResponseStreamResult(address As String, HttpWebRequestType As HttpWebRequestType, Optional Json As String = "", Optional ByRef [error] As String = "") As String

      Dim req = GlobalAPI.GetRequest(address, HttpWebRequestType, Json)
      Dim result As String = ""
      Try
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, Json, result)
          End Using
        End Using
      Catch ex As Net.WebException
        If ex.Response IsNot Nothing Then
          Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
            [error] = sr.ReadToEnd()
          End Using
        Else
          [error] = String.Format("See WebErrors, ErrorID: {0}", Singular.Web.WebError.LogError(ex))
        End If
        GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, String.Format("Error: {0}", Json), [error])

        Select Case ex.Status
          Case WebExceptionStatus.NameResolutionFailure,
            WebExceptionStatus.ConnectionClosed,
            WebExceptionStatus.ConnectFailure,
            WebExceptionStatus.SecureChannelFailure

            Throw New BrokerConnectionException(ex.Message)
          Case WebExceptionStatus.ProtocolError
            Dim ExResponse = TryCast(ex.Response, HttpWebResponse)

            If ExResponse IsNot Nothing AndAlso ExResponse.StatusCode <> HttpStatusCode.Conflict Then
              Throw New BrokerConnectionException(ex.Message)
            End If
        End Select
      End Try
      Return result

    End Function

#End Region

    Public Shared Function GetCountryOID(Optional Country As String = "South Africa") As Object

      Dim obj = System.Web.Helpers.Json.Decode(GlobalAPI.GetResponseStreamResult("/rest/party/people/options", API.HttpWebRequestType.GET))
      Dim c_oid As String = CType(obj.country.elements, System.Web.Helpers.DynamicJsonArray).Where(Function(f) f.text = Country).FirstOrDefault.id
      Return c_oid.Split(":")(3)

    End Function

    Public Shared Function GetPartyIFAOptions() As Object

      Return GetResponseStreamResult(String.Format("/rest/party/ifas/options/advisor_id=urn:tau:natural:ifa:{0}", Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).IFAName), HttpWebRequestType.GET)

    End Function

    Public Shared Function GetContractOptions() As Object

      Return GetResponseStreamResult(String.Format("/rest/contracts/options/?advisor_id=urn:tau:natural:{0}", Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).IFAName), HttpWebRequestType.GET)

    End Function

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

      If Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).EnableGlobalAPILogging Then

        Dim cmd As New Singular.CommandProc("CmdProcs.cmdLogJsonResponse",
                                            {"@Address", "@InputJson", "@OutputJson", "@CreatedBy"},
                                            {Address, InputJson, OutputJson, Singular.Misc.ZeroDBNull(Settings.CurrentUserID)})
        Try
          cmd.Execute()
        Catch ex As Exception
          'don't do anything with the catch as we don't want the program to break if loggin fails
        End Try

      End If

    End Sub

    Friend Shared Function GetLink(links As System.Web.Helpers.DynamicJsonArray, LinkName As String) As String

      If links Is Nothing Then Return ""
      Dim l = links.Where(Function(f) f.rel = LinkName).FirstOrDefault
      Dim link As String = l.href
      Return link

    End Function

    Friend Shared Function GetAndExecuteLink(links As System.Web.Helpers.DynamicJsonArray, LinkName As String) As String

      If links Is Nothing Then Return ""

      Dim result As String = ""
      Dim l = links.Where(Function(f) f.rel = LinkName).FirstOrDefault
      Dim link As String = l.href

      If link.Contains("/submit") Then
        result = GetResponseStreamResult(link, HttpWebRequestType.POST, "{}")
      Else
        result = GetResponseStreamResult(link, HttpWebRequestType.POST)
      End If

      Return result

    End Function

    Friend Shared Function GetPortfolioTypeIdFromProductName(ProductName As String) As CommonData.Enums.PortfolioType
      Dim ApiSettings = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings)

      If String.Equals(ProductName, ApiSettings.NormalInvestmentPlanName, StringComparison.OrdinalIgnoreCase) Then
        Return CommonData.Enums.PortfolioType.Discretionary
      ElseIf String.Equals(ProductName, ApiSettings.TaxFreeSavingsPlanName, StringComparison.OrdinalIgnoreCase) Then
        Return CommonData.Enums.PortfolioType.TaxFree
      ElseIf String.Equals(ProductName, ApiSettings.RetirementAnnuityPlanName, StringComparison.OrdinalIgnoreCase) Then
        Return CommonData.Enums.PortfolioType.RetirementAnnuity
      End If

      Return -1

    End Function

    Friend Shared Function GetProductName(PortfolioTypeID As Integer) As String

      Dim product_name As String = ""

      Select Case PortfolioTypeID
        Case CommonData.Enums.PortfolioType.Discretionary
          product_name = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).NormalInvestmentPlanName
        Case CommonData.Enums.PortfolioType.TaxFree
          product_name = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).TaxFreeSavingsPlanName
        Case CommonData.Enums.PortfolioType.RetirementAnnuity
          product_name = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).RetirementAnnuityPlanName
      End Select
      Return product_name

    End Function

#End Region

    Public Shadows Function CalculateTradeCosts(InstrumentCode As String, NoOfUnits As Integer, TotalAmount As Decimal)
      '•	STRATE settlement costs of 0.005459% of the value of shares traded (Min R10.92 / Max R54.59). 
      '•	Investor Protection Levy of 0.0002% of the value of shares traded. 
      '•	VAT of 14% is payable on the brokerage, the settlement costs and the protection levy. 
      '•	STT (Securities Transfer Tax) is charged at 0.25% on the value of share traded, but is levied only on share purchases.
      '•	CSDP cost of R 50 per trade (not sure when this is charged though)
      '•	Brokerage of 0.10% per trade

      Dim i = Instrument.GetInstruments(Now).Where(Function(f) f.instrument = InstrumentCode).FirstOrDefault
      If i Is Nothing Then Return 0

      If NoOfUnits = 0 And TotalAmount <> 0 And i.buy_price <> 0 Then
        NoOfUnits = Math.Floor(TotalAmount / i.buy_price)
      End If

      Return NoOfUnits

    End Function

  End Class

#Region " Post Models "

  Public Class Investor
    Inherits Base.GlobalAPIModelBase_WithID

    Public Sub New(person_oid As String, country As String, tax_number As String, delivery_preference As String)

      MyBase.New(person_oid)
      If tax_number = "0000000000" Then
        tax_number = ""
      End If
      Me.tax_residence_configuration = New c_tax_residence_configuration(tax_number, country)
      Me.party = New c_party(person_oid) 'party)
      Me.delivery_communication_preference = New c_delivery_communication_preference(delivery_preference)

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.contract.Investor+json"
    Public Property party As c_party
    Public Property delivery_communication_preference As c_delivery_communication_preference
    Public Property tax_residence_configuration As c_tax_residence_configuration

    Public Class c_party
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(party As String)
        'MyBase.New("party", party)
        MyBase.New(party)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.PartySummary+json"

    End Class

    Public Class c_delivery_communication_preference
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(delivery_preference As String)
        MyBase.New("delivery_preference", delivery_preference)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.DeliveryCommunicationPreference+json"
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
          Me.elements.Add(New c_element(tax_number, country))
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
              MyBase.New(country)
              'MyBase.New("country", country)
            End Sub
            Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
          End Class
        End Class
      End Class

      Public Function PostMethod(investorOID) As String
        Return $"/rest/role/investors/urn:tau:persistent:{investorOID}:0/tax_residences"
      End Function
    End Class

    Public Overrides Function GetMethod() As String
      Return "/rest/role/investors"
    End Function

  End Class

#End Region

#Region " Get Models "

#End Region

End Namespace

Namespace API.GlobalAPI.Base

#Region " Base Class "

  Public MustInherit Class GlobalAPIModelBase

    Public MustOverride Property media_type As String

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

    Public Overridable Property id As String

  End Class

  Public MustInherit Class GlobalAPIModelBase_WithKeyType
    Inherits GlobalAPIModelBase_WithID

    Protected Sub New(KeyType As String, NaturalURNKey As String)

      MyBase.New(KeyType, NaturalURNKey)

    End Sub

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

    Public Overridable Property text As String

  End Class

#End Region

End Namespace