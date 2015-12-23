Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace GlobalAPI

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

    Public Shared Function GetData(address As String) As String

      Dim req = GlobalAPI.GetGetRequest(address)
      Dim result As String = ""
      Try
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, "", result)
          End Using
        End Using
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try
      Return result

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

    Public Shared Sub PostLumpSumContribution(IDNo As String, TaxFreeInd As Boolean, Amount As Integer)

      Dim result As String = ""

      Try
        Dim contract_number As String = Contract.GetContract(IDNo, TaxFreeInd).number
        Dim i = Instrument.GetInstruments(0).instrument

        Dim d As Date = Now

        If TaxFreeInd Then
          Dim invetor_oid As String = Person.GetInvestorOID(IDNo)
          Dim l = String.Format("/rest/role/investors/urn:tau:persistent:{0}:0/tax_free_contributions", invetor_oid)
          l = GlobalAPI.GetData(l)
          Dim elements As System.Web.Helpers.DynamicJsonArray = System.Web.Helpers.Json.Decode(l).elements
          Dim AnnualTotal As Decimal = elements(0).year_total.number
          Dim LifetimeTotal As Decimal = elements(0).lifetime_total.number

          Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).TaxFreeSavingsPlanName
          l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_annual", product_name)
          l = GlobalAPI.GetData(l)
          elements = System.Web.Helpers.Json.Decode(l).elements
          Dim AnnualLimit As Decimal = elements(0).amount.number
          l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_lifetime", product_name)
          l = GlobalAPI.GetData(l)
          elements = System.Web.Helpers.Json.Decode(l).elements
          Dim LifetimeLimit As Decimal = elements(0).amount.number

          If AnnualLimit + Amount > AnnualTotal Then
            Throw New Exception(String.Format("Cannot load lump sum payment as this will exceed the annual limit of {0}. The maximum contribution allowed is {1}", AnnualLimit.ToString("R #,##0.00"), (AnnualLimit - AnnualTotal).ToString("R #,##0.00")))
          ElseIf LifetimeTotal + Amount > LifetimeLimit Then
            Throw New Exception(String.Format("Cannot load lump sum payment as this will exceed the lifetime limit of {0}. The maximum contribution allowed is {1}", LifetimeLimit.ToString("R #,##0.00"), (LifetimeLimit - LifetimeTotal).ToString("R #,##0.00")))
          End If

        End If


        Dim LumpSumContribution As New LumpSumContribution(Now.Date, "Premium Instruction", Now.Date, contract_number, i, 100, Amount)
        Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(LumpSumContribution, , False)
        Dim req As System.Net.HttpWebRequest = GetPostRequest(LumpSumContribution.GetMethod, InputJson)
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
        result = GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")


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

    Friend Shared Function GetAndExecuteLink(links As System.Web.Helpers.DynamicJsonArray, LinkName As String) As String

      Dim result As String = ""
      Dim l = links.Where(Function(f) f.rel = LinkName).FirstOrDefault
      Dim sumbit_request As String = l.href
      Dim req As System.Net.HttpWebRequest = GlobalAPI.GetPostRequest(sumbit_request)
      Using resp As IO.Stream = req.GetResponse.GetResponseStream()
        Using sr As New IO.StreamReader(resp)
          result = sr.ReadToEnd()
          GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, "", result)
        End Using
      End Using

      Return result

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

  Public Class LumpSumContribution
    Inherits Base.GlobalAPIModelBase

    Public Sub New(contribution_date As Date, instruction_type As String, deposit_date As Date,
                   contract As String, instrument As String, percentage_allocation As Integer, lump_sum_amount As Integer,
                   Optional premium_type As String = "Single Investment", Optional payment_method As String = "EFT")
      Me.contribution_date = contribution_date.ToString("yyyy-MM-dd")
      Me.instruction_type = instruction_type
      Me.deposit_date = deposit_date.ToString("yyyy-MM-dd")

      Me.instruction_owner = New c_instruction_owner(contract)
      Me.investable_choice = New c_investable_choice(instrument, percentage_allocation)
      Me.contribution_type = New c_contribution_type(premium_type)
      Me.lump_sum_amount = New c_lump_sum_amount(lump_sum_amount)
      Me.method_of_payment = New c_method_of_payment(payment_method)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.lumpsum.LumpSumContribution+json"
    Public Property instruction_owner As c_instruction_owner
    Public Property investable_choice As c_investable_choice
    Public Property contribution_date As String
    Public Property contribution_type As c_contribution_type
    Public Property instruction_type As String
    Public Property lump_sum_amount As c_lump_sum_amount
    Public Property method_of_payment As c_method_of_payment
    Public Property deposit_date As String

    Public Class c_instruction_owner
      Inherits Base.GlobalAPIModelBase_WithID
      Public Sub New(contract As String)
        MyBase.New("contract", contract)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

    Public Class c_investable_choice
      Inherits Base.GlobalAPIModelBase
      Public Sub New(instrument As String, percentage_allocation As Integer)
        Me.investable_selections = New c_investable_selections(instrument, percentage_allocation)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.investmentchoice.InvestableChoice+json"
      Public Property investable_selections As c_investable_selections

      Public Class c_investable_selections
        Inherits Base.GlobalAPIModelBase
        Public Sub New(instrument As String, percentage_allocation As Integer)
          elements.Add(New c_element(instrument, percentage_allocation))
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
        Public Property elements As New List(Of c_element)

        Public Class c_element
          Inherits Base.GlobalAPIModelBase
          Public Sub New(instrument As String, percentage_allocation As Integer)
            Me.investable = New c_investable(instrument)
            Me.percentage_allocation = New c_percentage_allocation(percentage_allocation)
          End Sub

          Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instrument.InvestableSelection+json"
          Public Property investable As c_investable
          Public Property percentage_allocation As c_percentage_allocation

          Public Class c_investable
            Inherits Base.GlobalAPIModelBase_WithID
            Public Sub New(instrument As String)
              MyBase.New("instrument", instrument)
            End Sub
            Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
          End Class

          Public Class c_percentage_allocation
            Inherits Base.GlobalAPIModelBase
            Public Sub New(number As Integer)
              Me.number = number
            End Sub
            Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
            Public Property number As String
            Public Property unit As c_unit = New c_unit

            Public Class c_unit
              Inherits Base.GlobalAPIModelBase
              Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Unit+json"
              Public Property code As String = "Percent"
            End Class
          End Class

        End Class

      End Class

    End Class

    Public Class c_contribution_type
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(Optional premium_type As String = "Single Investment")
        MyBase.New("premium_type", premium_type)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

    Public Class c_lump_sum_amount
      Inherits Base.GlobalAPIModelBase

      Public Sub New(lump_sum_amount As Integer)
        Me.number = lump_sum_amount
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As c_unit = New c_unit

      Public Class c_unit
        Inherits Base.GlobalAPIModelBase
        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Unit+json"
        Public Property code As String = "ZAR"
      End Class

    End Class

    Public Class c_method_of_payment
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(payment_method As String)
        MyBase.New("payment_method", payment_method)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Overrides Function GetMethod() As String
      Return "/rest/instructions/lump_sum_contributions"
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