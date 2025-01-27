Imports ET.Api.Models
Imports Singular.Web.Data

Namespace API.GlobalAPI

  Public Class Person

    Public Shared Sub PostPerson(Inv As ITauInvestor, Portfolio As ITauPortfolio)

      Dim result As String = ""

      Try

        Dim country = CommonData.Lists.ROCountryList.GetItem(Inv.CountryID)
        Dim passportCountryOfIssue = CommonData.Lists.ROCountryList.GetItem(Inv.PassportCountryOfIssueID)

        If country Is Nothing AndAlso passportCountryOfIssue Is Nothing Then
          Throw New NullReferenceException($"Country not found for ID {Inv.CountryID} and {Inv.PassportCountryOfIssueID}.")
        ElseIf country Is Nothing Then
          Throw New NullReferenceException($"Country not found for ID {Inv.CountryID}.")
        ElseIf passportCountryOfIssue Is Nothing Then
          Throw New NullReferenceException($"Passport Country not found for ID {Inv.PassportCountryOfIssueID}.")
        End If

        Dim countryOID As String = GlobalAPI.GetCountryOID(country.CountryName)
        Dim passportCountryOfIssueOID As String = GlobalAPI.GetCountryOID(passportCountryOfIssue.CountryName)

        Dim person As New c_person_post(Inv.FirstName, Inv.Surname, Inv.IDNo, Inv.FirstName(0), Inv.BirthDate, Inv.Gender, "English", "Single", Inv.Title,
                                        Inv.CellNo, Inv.EmailAddress, "", "", Inv.AddressLine1, Inv.AddressLine2, Inv.AddressLine3, Inv.Suburb, Inv.City, "",
                                        Inv.PostalCode, country.CountryName, countryOID, passport_number:=IIf(Inv.IDTypeID = Enums.IDType.Passport, Inv.IDNo, String.Empty),
                                        passportCountryOfIssueOID)
        Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(person, , False)

        Dim person_oid As String = ""
        Dim o As Object
        Dim ids As System.Web.Helpers.DynamicJsonArray
        Dim investor_oid As String

        If Not PersonExists(Inv.IDNo, person_oid) Then
          'create the party
          result = GlobalAPI.GetResponseStreamResult(person.GetMethod, HttpWebRequestType.POST, InputJson)
          If String.IsNullOrEmpty(result) Then Throw New Exception(String.Format("Unable to post new person {0} to Global", Inv.IDNo))
          o = System.Web.Helpers.Json.Decode(result)
          'confirm the create party by calling submit
          If Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).AutoApprovePerson Then result = GlobalAPI.GetAndExecuteLink(o.links, "submit_request")
          ids = o.all_ids
          person_oid = ids(0).split(":")(3)
          'create the investor using the oid from the party
          Dim investor As New Investor(person_oid, countryOID, Inv.TaxNumber, person.personal_detail.id_number, "Email")
          InputJson = Singular.Web.Data.JSonWriter.SerialiseObject(investor, , False)
          result = GlobalAPI.GetResponseStreamResult(investor.GetMethod, HttpWebRequestType.POST, InputJson)

          o = System.Web.Helpers.Json.Decode(result)
          ids = o.all_ids
          investor_oid = ids(0).split(":")(3)
        Else
          investor_oid = GetInvestorOID(Inv.IDNo)
        End If
        'now create the contract
        Threading.Thread.Sleep(1000)
        Contract.PostContract(person.personal_detail.id_number, Portfolio.PortfolioTypeID, investor_oid)

        If Inv.InvestorForeignTaxList.Count > 0 Then
          Dim aeoi = New Models.AutomaticExchangeOfInformation(True, Now.Date.ToString("yyyy-MM-dd"))

          InputJson = JSonWriter.SerialiseObject(aeoi, , False)
          result = GlobalAPI.GetResponseStreamResult(aeoi.PostMethod($"urn:tau:persistent:{investor_oid}:0"), HttpWebRequestType.POST, InputJson)

          If Not String.IsNullOrEmpty(result) Then
            GlobalAPI.GetAndExecuteLink(Web.Helpers.Json.Decode(result).links, "submit_request")
          End If
        End If

      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
          GlobalAPI.LogJsonResponse("Error", "", err)
        End Using
      End Try

    End Sub

    Public Shared Function PersonExists(IDNo As String, ByRef person_oid As String) As Boolean

      person_oid = GetPersonOID(IDNo)
      Return Not String.IsNullOrEmpty(person_oid)

    End Function

    Friend Shared Function GetPersonOID(IDNo As String) As String

      Dim result As String = GlobalAPI.GetResponseStreamResult(String.Format("/rest/party/people/urn:tau:natural:person:{0}", IDNo), HttpWebRequestType.GET)

      If Not String.IsNullOrEmpty(result) Then
        Dim o As Object = System.Web.Helpers.Json.Decode(result)
        Dim ids As System.Web.Helpers.DynamicJsonArray = o.all_ids
        Dim person_oid As String = ids(0).split(":")(3)
        Return person_oid
      End If

      Return ""

    End Function

    Public Shared Function GetRoles(IDNo As String) As Object

      Dim result As String = GlobalAPI.GetResponseStreamResult(String.Format("/rest/party/people/urn:tau:natural:person:{0}/roles", IDNo), HttpWebRequestType.GET)
      If Not String.IsNullOrEmpty(result) Then Return System.Web.Helpers.Json.Decode(result)

      Return Nothing

    End Function

    Public Shared Function GetInvestorNameAndAddress(IDNo As String) As Object

      Dim Roles = GetRoles(IDNo)

      If Roles IsNot Nothing Then
        Dim Result = (From e In CType(Roles.elements, Web.Helpers.DynamicJsonArray)
                      Where e.name = "PersonInvestor"
                      Select selfLink = e.party.links(0).href, name = e.party.text).FirstOrDefault()

        If Not Misc.IsNullNothingOrEmpty(Result.selfLink) Then
          Dim Party = System.Web.Helpers.Json.Decode(GlobalAPI.GetResponseStreamResult(Result.selfLink, HttpWebRequestType.GET))
          Dim AddressLines = New String() {Party.physical_address.line1, Party.physical_address.line2, Party.physical_address.line3, Party.physical_address.city, Party.physical_address.country.text}

          Return New With {
            .Address = String.Join(", ", AddressLines.Where(Function(c) Not String.IsNullOrEmpty(c))),
            .InvestorName = Result.name
          }
        End If

      End If
      Return ""

    End Function

    Public Shared Function GetRoles_Link(IDNo As String, LinkName As String) As String

      Dim o = GetRoles(IDNo)
      If o IsNot Nothing Then
        Dim elements As System.Web.Helpers.DynamicJsonArray = o.elements
        Dim link = (From e In elements
                    From l In CType(e.links, System.Web.Helpers.DynamicJsonArray)
                    Where l.rel = LinkName
                    Select CType(l.href, String)).FirstOrDefault
        Return link
      End If
      Return ""

    End Function

    Public Shared Function GetInvestorOID(IDNo As String) As String

      Dim link = Person.GetRoles_Link(IDNo, "self")
      Dim o As Object = System.Web.Helpers.Json.Decode(GlobalAPI.GetResponseStreamResult(link, HttpWebRequestType.GET))
      Return o.id.ToString.Split(":")(3)

    End Function

    Public Shared Function GetPeopleOptions() As Object

      Return System.Web.Helpers.Json.Decode(GlobalAPI.GetResponseStreamResult("/rest/party/people/options", HttpWebRequestType.GET))

    End Function

    Public Shared Sub PutPersons(LastUpdatedDate As Date?)

      Dim investorList = Investors.ReadOnly.ROInvestorList.GetROInvestorListForTauUpdate(LastUpdatedDate)

      For Each i In investorList
        Dim country = CommonData.Lists.ROCountryList.GetItem(i.CountryID)
        Dim passportCountryOfIssue = CommonData.Lists.ROCountryList.GetItem(i.PassportCountryOfIssueID)

        If country Is Nothing AndAlso passportCountryOfIssue Is Nothing Then
          Throw New NullReferenceException($"Country not found for ID {i.CountryID} and {i.PassportCountryOfIssueID}.")
        ElseIf country Is Nothing Then
          Throw New NullReferenceException($"Country not found for ID {i.CountryID}.")
        ElseIf passportCountryOfIssue Is Nothing Then
          Throw New NullReferenceException($"Passport Country not found for ID {i.PassportCountryOfIssueID}.")
        End If

        Dim countryOID As String = GlobalAPI.GetCountryOID(country.CountryName)
        Dim passportCountryOfIssueOID As String = GlobalAPI.GetCountryOID(passportCountryOfIssue.CountryName)

        Dim person As New c_person_post(i.FirstName, i.Surname, i.IDNo, i.FirstName(0), i.BirthDate, i.Gender, "English", "Single", i.Title,
                                          i.CellNo, i.EmailAddress, "", "", i.AddressLine1, i.AddressLine2, i.AddressLine3, i.Suburb, i.City, "", i.PostalCode,
                                          country.CountryName, countryOID, passport_number:=IIf(i.IDTypeID = Enums.IDType.Passport, i.IDNo, String.Empty), passportCountryOfIssueOID)
        Try
          If PersonExists(i.IDNo, "") Then
            Dim test3 = JSonWriter.SerialiseObject(person.contact_details, , False)
            Dim test1 = JSonWriter.SerialiseObject(person.personal_detail, , False)
            Dim test2 = JSonWriter.SerialiseObject(person.physical_address, , False)

            Dim result = GlobalAPI.GetResponseStreamResult(person.PutMethod(i.IDNo, "contact_detail"), HttpWebRequestType.POST, JSonWriter.SerialiseObject(person.contact_details, , False))

            If Not String.IsNullOrEmpty(result) Then
              GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")
            End If

            result = GlobalAPI.GetResponseStreamResult(person.PutMethod(i.IDNo, "personal_detail"), HttpWebRequestType.POST, JSonWriter.SerialiseObject(person.personal_detail, , False))
            If Not String.IsNullOrEmpty(result) Then
              GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")
            End If

            result = GlobalAPI.GetResponseStreamResult(person.PutMethod(i.IDNo, "physical_address"), HttpWebRequestType.POST, JSonWriter.SerialiseObject(person.physical_address, , False))
            If Not String.IsNullOrEmpty(result) Then
              GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")
            End If

            If i.HasForeignTaxDetails Then
              Dim roles = GetRoles(i.IDNo)
              Dim aeoi = New Models.AutomaticExchangeOfInformation(True, Now.Date.ToString("yyyy-MM-dd"))
              Dim inputJson = JSonWriter.SerialiseObject(aeoi, , False)

              result = GlobalAPI.GetResponseStreamResult(aeoi.PostMethod(roles.elements(0).id), HttpWebRequestType.POST, inputJson)

              If Not String.IsNullOrEmpty(result) Then
                GlobalAPI.GetAndExecuteLink(Web.Helpers.Json.Decode(result).links, "submit_request")
              End If
            End If

            Dim taxResidenceConfiguration = New Investor.c_tax_residence_configuration(i.TaxNumber, countryOID)
            result = GlobalAPI.GetResponseStreamResult(taxResidenceConfiguration.PostMethod(GetInvestorOID(i.IDNo)), HttpWebRequestType.POST, JSonWriter.SerialiseObject(taxResidenceConfiguration, , False))

            If Not String.IsNullOrEmpty(result) Then
              GlobalAPI.GetAndExecuteLink(Web.Helpers.Json.Decode(result).links, "submit_request")
            End If
          End If
        Catch ex As Exception
          Web.WebError.LogError(ex, "API.GlobalAPI.Person.PutPersons", $"IDNo: {i.IDNo}")
        End Try
      Next

    End Sub

    Public Shared Sub PostInvestors()
      Dim investorList = Investors.ReadOnly.ROInvestorList.GetROInvestorListForTauCreate()
      Dim WasAdded As Boolean
      Dim contractSummary As Contract.ContractSummary = Nothing

      For Each i In investorList
        For Each p In i.ROPortfolioList
          Try
            If p.AutoCreateContract AndAlso p.ContractCreatedDate Is Nothing Then
              Contract.CheckContract(i, p, True, WasAdded, contractSummary)

              If WasAdded OrElse contractSummary IsNot Nothing Then
                Investors.Portfolio.MarkPortfolioContractCreated(p.PortfolioID)
              End If
            End If
          Catch ex As Exception
            Web.WebError.LogError("PostInvestors", "", ex.StackTrace, $"Error posting InvestorID {i.InvestorID} for portfolioID {p.PortfolioID}.", ex.Message)
          End Try
        Next
      Next

    End Sub

  End Class

#Region " Models "

  Public Class c_person_post
    Inherits Base.GlobalAPIModelBase

    Public Sub New(first_names As String, surname As String, id_number As String, initials As String, date_of_birth As Date,
                   gender As String, language As String, marital_status As String, title As String,
                   cell As String, email_address As String, home_phone As String, work_phone As String,
                   line1 As String, line2 As String, line3 As String, suburb As String, city As String, region As String, code As String,
                   country As String, country_oid As String, passport_number As String, PassportCountryOfIssueOid As String)

      Me.personal_detail = New c_personal_detail(first_names, surname, id_number, initials, date_of_birth, gender, language, marital_status, title, PassportCountryOfIssueOid, passport_number)
      Me.contact_details = New c_contact_details(id_number, String.Format("{0} {1}", first_names, surname), cell, email_address, "", "", home_phone, work_phone)
      Me.physical_address = New c_address(id_number, String.Format("{0} {1}", first_names, surname), line1, line2, line3, suburb, city, region, code, country, country_oid)

      PrepareAddressLinesforTAU()
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.person.Person+json"
    Public Property personal_detail As c_personal_detail
    Property contact_details As c_contact_details
    Property physical_address As c_address

    Public Overrides Function GetMethod() As String
      Return "/rest/party/people"
    End Function

    Private Sub PrepareAddressLinesforTAU()
      Dim addressLineList As New List(Of String)({Me.physical_address.line1, Me.physical_address.line2, Me.physical_address.line3})
      Dim arrAddressLine = addressLineList.Where(Function(c) Not String.IsNullOrWhiteSpace(c)).ToArray()

      With physical_address
        .line1 = If(arrAddressLine.Count > 0, arrAddressLine(0), String.Empty)
        .line2 = If(arrAddressLine.Count > 1, arrAddressLine(1), String.Empty)
        .line3 = If(arrAddressLine.Count > 2, arrAddressLine(2), String.Empty)
      End With

      If String.IsNullOrEmpty(Me.physical_address.line1) Then
        Me.physical_address.line1 = Me.physical_address.line2
        Me.physical_address.line2 = Me.physical_address.line3
        Me.physical_address.line3 = String.Empty
      End If

    End Sub

    Public Function PutMethod(IDNo As String, pathName As String) As String
      Return $"/rest/party/people/urn:tau:natural:person:{IDNo}/{pathName}"
    End Function

  End Class

  Public Class c_personal_detail
    Inherits Base.GlobalAPIModelBase

    Public Sub New(first_names As String, surname As String, id_number As String, initials As String, date_of_birth As Date,
                   gender As String, language As String, marital_status As String, title As String, country_oid As String, passport_number As String)


      Me.first_names = first_names
      Me.surname = surname
      Me.id_number = id_number
      Me.initials = initials
      Me.date_of_birth = date_of_birth.ToString("yyyy-MM-dd")
      Me.gender = New c_gender(gender, gender)
      Me.language = New c_language(language, language)
      Me.marital_status = New c_marital_status(marital_status, marital_status)
      Me.title = New c_title(title, title)
      If Not String.IsNullOrEmpty(passport_number) Then
        Me.passport_number = passport_number
        Me.passport_country_of_issue = New c_passport_country_of_issue(country_oid)
      End If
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
    Public Property passport_number As String
    Public Property passport_country_of_issue As c_passport_country_of_issue

  End Class

  Public Class c_passport_country_of_issue
    Inherits Base.GlobalAPIModelBase_WithID

    Public Sub New(id As String)
      MyBase.New(id)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

  End Class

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

  Public Class c_country
    Inherits Base.GlobalAPIModelBase_WithID_Text

    Public Sub New(id As String, text As String)
      MyBase.New(id, text)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

  End Class

  Public Class c_contact_details
    Inherits Base.GlobalAPIModelBase

    Public Sub New(id As String, name As String, cell As String, email_address As String, fax As String, fax_recipient As String, home_phone As String, work_phone As String)

      Me.cell = cell
      Me.description = String.Format("Contact details for {0}", name)
      Me.email_address = email_address
      Me.fax = fax
      Me.fax_recipient = fax_recipient
      Me.home_phone = home_phone
      Me.work_phone = work_phone
      Me.party = New c_party(id, name)

    End Sub

    Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.ContactDetails+json"
    Property cell As String
    Property description As String
    Property email_address As String
    Property fax As String
    Property fax_recipient As String
    Property home_phone As String
    Property work_phone As String
    Property party As c_party

  End Class

  Public Class c_party
    Inherits Base.GlobalAPIModelBase_WithID_Text

    Public Sub New(id As String, text As String)
      MyBase.New("person", id, text)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

  End Class

  Public Class c_address
    Inherits Base.GlobalAPIModelBase

    Public Sub New(id As String, name As String, line1 As String, line2 As String, line3 As String, suburb As String, city As String, region As String, code As String,
                   country As String, countryOID As String)

      Me.address_owner = New c_party(id, name)
      Me.line1 = line1
      Me.line2 = line2
      Me.line3 = line3
      Me.suburb = suburb
      Me.city = city
      Me.region = region
      Me.code = code
      Me.country = New c_country(countryOID, country)

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.Address+json"
    Property address_owner As c_party
    Property line1 As String
    Property line2 As String
    Property line3 As String
    Property suburb As String
    Property city As String
    Property region As String
    Property code As String
    Property country As c_country

  End Class

  Public Class c_person_get

  End Class

#End Region

End Namespace
