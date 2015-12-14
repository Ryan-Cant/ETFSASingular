Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API

  Public Class Banks

    Public Shared Sub GetBankAccountOptions()

      Try
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetGetRequest("/rest/bank_accounts/options")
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
        System.Diagnostics.Debug.Print(ex.Message)
      End Try

    End Sub

    Public Shared Function PostBankAccount(IDNo As String)

      Dim result As String = ""

      Dim person As New BankAccounts("Andrew D Cronwright", "62155477123", "Current", "First National Bank (Test)", "010294", "Default bank account", IDNo)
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
      Dim links As System.Web.Helpers.DynamicJsonArray = o.links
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

    End Function

    Public Shared Function DeleteBankAccount(IDNo As String)



    End Function

  End Class

  Public Class BankAccounts
    Inherits API.Base.GlobalAPIModelBase

    Public Sub New(account_holder_name As String, account_number As String, account_type As String,
                   bank As String, branch As String, description As String, IDNo As String)

      Me.account_holder_name = account_holder_name
      Me.account_number = account_number
      Me.account_type = New c_account_type(account_type)
      Me.bank = New c_bank(bank)
      Me.branch = New c_branch(branch)
      Me.description = description
      Me.owner = New c_owner(IDNo)

    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.party.bankaccount.BankAccount+json"
    Public Property account_holder_name As String
    Public Property account_number As String
    Public Property account_type As c_account_type
    Public Property bank As c_bank
    Public Property branch As c_branch
    Public Property description As String
    Public Property owner As c_owner

    Public Class c_account_type
      Inherits API.Base.GlobalAPIModelBase_WithID

      Public Sub New(account_type As String)
        MyBase.New("bank_account_type", account_type)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

    Public Class c_bank
      Inherits API.Base.GlobalAPIModelBase_WithID

      Public Sub New(bank As String)
        MyBase.New("bank", bank)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

    Public Class c_branch
      Inherits API.Base.GlobalAPIModelBase_WithID

      Public Sub New(branch As String)
        MyBase.New("branch", branch)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

    Public Class c_owner
      Inherits API.Base.GlobalAPIModelBase_WithID

      Public Sub New(IDNo As String)
        MyBase.New("person", IDNo)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

    Public Overrides Function GetMethod() As String
      Return "/rest/bank_accounts"
    End Function

  End Class

End Namespace