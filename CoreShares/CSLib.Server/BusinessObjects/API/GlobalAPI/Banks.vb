Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Banks

    Public Shared Function GetBankAccountOptions()

      Dim result As String = GlobalAPI.GetResponseStreamResult("/rest/bank_accounts/options", HttpWebRequestType.GET)
      Return result

    End Function

    Public Shared Function GetBankAccountOID(c As Contract.Get_ContractSummary, InvestorBankDetail As Investors.InvestorBankDetail, Investor As Investors.Investor, AutoAdd As Boolean) As String

      Dim result = CSLib.API.GlobalAPI.Contract.GetContractOptions(c.id)
      Dim obj = System.Web.Helpers.Json.Decode(result)
      'Dim BankAccNo As String = "62638068595"
      Dim query = (From a In DirectCast(obj.payment_method_bank_accounts.elements, System.Web.Helpers.DynamicJsonArray)
                   From b In DirectCast(a.bank_accounts.elements, System.Web.Helpers.DynamicJsonArray)
                   Where DirectCast(b.text, String).Contains(InvestorBankDetail.AccountNo)
                   Select id = b.all_ids(0).ToString.Split(":")(3)).FirstOrDefault

      If String.IsNullOrEmpty(query) Then
        If AutoAdd Then
          Dim bat = CommonData.Lists.BankAccountTypeList.GetItem(InvestorBankDetail.BankAccountTypeID)
          Dim b = CommonData.Lists.BankList.GetItem(InvestorBankDetail.BankID)
          result = Banks.PostBankAccount(InvestorBankDetail.AccountName, InvestorBankDetail.AccountNo, bat.BankAccountType, b.BankName, InvestorBankDetail.BranchCode, InvestorBankDetail.AccountName, Investor.IDNo)
          Dim obj1 = System.Web.Helpers.Json.Decode(result)

          Return obj1.subject.id.ToString.Split(":")(3)

          'Dim ba As New Get_BankAccounts(obj1.account_holder_name, obj1.account_number, obj1.description, obj1.id.split(":")(3))
          'query = ba.id
        Else
          Return ""
        End If
      End If

      Return query

    End Function

    'Public Shared Function GetBankAccount(bank As CSLib.Investors.InvestorBankDetail, investor As CSLib.Investors.Investor, AutoAdd As Boolean) As Get_BankAccounts

    '  Dim result As String = GlobalAPI.GetResponseStreamResult(String.Format("/rest/bank_accounts/bank_account_urn/{0}", bank.AccountNo), HttpWebRequestType.GET)
    '  If String.IsNullOrEmpty(result) Then
    '    If AutoAdd Then
    '      Dim bat = CommonData.Lists.BankAccountTypeList.GetItem(bank.BankAccountTypeID)
    '      Dim b = CommonData.Lists.BankList.GetItem(bank.BankID)
    '      result = Banks.PostBankAccount(bank.AccountName, bank.AccountNo, bat.BankAccountType, b.BankName, bank.BranchCode, bank.AccountName, investor.IDNo)
    '      Dim obj = System.Web.Helpers.Json.Decode(result)
    '      Dim ba As New Get_BankAccounts(obj.account_holder_name, obj.account_number, obj.description, obj.id.split(":")(3))
    '      result = GlobalAPI.GetResponseStreamResult(String.Format("/rest/bank_accounts/account_number/{0}", bank.AccountNo), HttpWebRequestType.GET)
    '      Return ba
    '    Else
    '      Return Nothing
    '    End If
    '  End If
    '  If String.IsNullOrEmpty(result) Then
    '    Dim obj = System.Web.Helpers.Json.Decode(result)
    '    Dim ba As New Get_BankAccounts(obj.account_holder_name, obj.account_number, obj.description, obj.id.split(":")(3))
    '    Return ba
    '  End If
    '  Return Nothing

    'End Function

    Public Shared Function PostBankAccount(account_holder_name As String, account_number As String, account_type As String,
                   bank As String, branch As String, description As String, IDNo As String)

      account_type = CommonData.Lists.BankAccountTypeList.Where(Function(f) f.BankAccountType = account_type).FirstOrDefault.GlobalBankAccountType.ToLower
      Dim ba As New BankAccounts(account_holder_name, account_number, account_type, bank, branch, description, IDNo)
      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(ba, , False)
      Dim result As String = GlobalAPI.GetResponseStreamResult(ba.GetMethod, HttpWebRequestType.POST, InputJson)
      'confirm the create bank account by caling submit
      result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")
      Return result

    End Function

    Public Shared Function DeleteBankAccount(IDNo As String)



    End Function

  End Class

  Public Class BankAccounts
    Inherits Base.GlobalAPIModelBase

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

    Public Overrides Function GetMethod() As String
      Return "/rest/bank_accounts"
    End Function

  End Class

  Public Class Get_BankAccounts

    Public Sub New(account_holder_name As String, account_number As String, description As String, id As String)

      Me.account_holder_name = account_holder_name
      Me.account_number = account_number
      Me.description = description
      Me.id = id

    End Sub

    Public Property account_holder_name As String
    Public Property account_number As String
    Public Property description As String
    Public Property id As String

  End Class

  Public Class c_account_type
    Inherits Base.GlobalAPIModelBase_WithID

    Public Sub New(account_type As String)
      MyBase.New("bank_account_type", account_type)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

  End Class

  Public Class c_bank
    Inherits Base.GlobalAPIModelBase_WithID

    Public Sub New(bank As String)
      MyBase.New("bank", bank)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
  End Class

  Public Class c_branch
    Inherits Base.GlobalAPIModelBase_WithID

    Public Sub New(branch As String)
      MyBase.New("branch", branch)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
  End Class

  Public Class c_owner
    Inherits Base.GlobalAPIModelBase_WithID

    Public Sub New(IDNo As String)
      MyBase.New("person", IDNo)
    End Sub

    Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
  End Class

End Namespace