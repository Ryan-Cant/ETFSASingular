Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Person

    Public Shared Sub PostPerson(I As Investors.Investor, P As Investors.Portfolio)

      Dim result As String = ""

      Try

        Dim person As New c_person_post(I.FirstName, I.Surname, I.IDNo, I.FirstName(0), I.BirthDate, I.Gender, "English", "Single", I.Title)
        Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(person, , False)

        Dim person_oid As String = ""
        Dim o As Object
        Dim ids As System.Web.Helpers.DynamicJsonArray
        Dim investor_oid As String
        If Not PersonExists(I.IDNo, person_oid) Then
          'create the party
          result = GlobalAPI.GetResponseStreamResult(person.GetMethod, HttpWebRequestType.POST, InputJson)
          If String.IsNullOrEmpty(result) Then Throw New Exception(String.Format("Unable to post new person {0} to Global", I.IDNo))
          o = System.Web.Helpers.Json.Decode(result)
          'confirm the create party by caling submit
          If Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.APISettings).AutoApprovePerson Then result = GlobalAPI.GetAndExecuteLink(o.links, "submit_request")
          ids = o.all_ids
          person_oid = ids(0).split(":")(3)
          'create the investor using the oid from the party
          Dim investor As New Investor(person_oid, GlobalAPI.GetCountries, I.TaxNumber, person.personal_detail.id_number, "Email")
          InputJson = Singular.Web.Data.JSonWriter.SerialiseObject(investor, , False)
          result = GlobalAPI.GetResponseStreamResult(investor.GetMethod, HttpWebRequestType.POST, InputJson)

          o = System.Web.Helpers.Json.Decode(result)
          ids = o.all_ids
          investor_oid = ids(0).split(":")(3)
        Else
          investor_oid = GetInvestorOID(I.IDNo)
        End If
        'now create the contract
        Threading.Thread.Sleep(1000)
        Contract.PostContract(person.personal_detail.id_number, CommonData.Lists.PortFolioTypeList.GetItem(P.PortfolioTypeID).TaxFree, investor_oid)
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

  End Class

#Region " Models "

  Public Class c_person_post
    Inherits Base.GlobalAPIModelBase

    Public Sub New(first_names As String, surname As String, id_number As String, initials As String, date_of_birth As Date,
                   gender As String, language As String, marital_status As String, title As String)

      Me.personal_detail = New c_personal_detail(first_names, surname, id_number, initials, date_of_birth, gender, language, marital_status, title)

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.person.Person+json"
    Public Property personal_detail As c_personal_detail

    Public Overrides Function GetMethod() As String
      Return "/rest/party/people"
    End Function

  End Class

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

  Public Class c_person_get

  End Class

#End Region

End Namespace
