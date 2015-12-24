Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace GlobalAPI

  Public Class Person

    Public Shared Sub PostPerson()

      Dim result As String = ""

      Try
        Dim person As New c_person_post("Chase", "Gunther", "8407225060000", "C", New Date(1984, 7, 22), "Male", "English", "Single", "Mr")
        'Dim person As New Person("Andrew", "Cronwright", "8303195060000", "AD", New Date(1983, 3, 19), "Male", "English", "Married", "Mr")
        Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(person, , False)
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetPostRequest(person.GetMethod, InputJson)

        'create the party
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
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
        req = GlobalAPI.GetPostRequest(sumbit_request)

        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, "", result)
          End Using
        End Using

        'create the investor using the oid from the party
        Dim investor As New Investor(person_oid, "South Africa", "456", person.personal_detail.id_number, "Email")
        InputJson = Singular.Web.Data.JSonWriter.SerialiseObject(investor, , False)
        req = GlobalAPI.GetPostRequest(investor.GetMethod, InputJson)

        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
        o = System.Web.Helpers.Json.Decode(result)
        ids = o.all_ids
        Dim investor_oid As String = ids(0).split(":")(3)

        'now create the contract
        Contract.PostContract(person.personal_detail.id_number, investor_oid, False)

      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
          GlobalAPI.LogJsonResponse("Error", "", err)
        End Using
      End Try

    End Sub

    Public Shared Function GetPerson(IDNo As String) As String

      Try
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetGetRequest(String.Format("/rest/party/people/urn:tau:natural:person:{0}", IDNo))
        'Dim req As System.Net.HttpWebRequest = GlobalAPI.GetGetRequest("https://tau-gfa-demo.lautus.net/rest/party/people/urn:tau:persistent:844424930150313:0/roles")
        Dim result As String = ""
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
          End Using
        End Using
        Dim o As Object = System.Web.Helpers.Json.Decode(result)
        Dim ids As System.Web.Helpers.DynamicJsonArray = o.all_ids
        Dim person_oid As String = ids(0).split(":")(3)
        Return person_oid
      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
          GlobalAPI.LogJsonResponse("Error", "", err)
        End Using
      End Try
      Return ""

    End Function

    Public Shared Function GetRoles(IDNo As String) As Object

      Try
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetGetRequest(String.Format("/rest/party/people/urn:tau:natural:person:{0}/roles", IDNo))
        Dim result As String = ""
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
          End Using
        End Using
        Return System.Web.Helpers.Json.Decode(result)

      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
          GlobalAPI.LogJsonResponse("Error", "", err)
        End Using
      End Try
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

    Public Shared Sub GetPeopleOptions()

      Try
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetGetRequest("/rest/party/people/options")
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

    Public Overrides Function GetMethod() As String
      Return "/rest/party/people"
    End Function

  End Class

  Public Class c_person_get

  End Class

#End Region

End Namespace
