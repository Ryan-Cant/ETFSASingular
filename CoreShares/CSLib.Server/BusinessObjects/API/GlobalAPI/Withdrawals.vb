Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Withdrawals

    Public Shared Sub PostWithdrawal(IDNo As String, TaxFreeInd As Boolean, WithdrawalDate As Date, WithdrawalAmount As Decimal,
                                     bank_account_oid As String, payee_breakdown_percentage_allocation As Integer, InstrumentAmounts As Dictionary(Of String, Decimal))

      'need to follow up with Faan regarding the default bank account

      Dim result As String = ""

      Dim contract_number As String = Contract.GetContract(IDNo, TaxFreeInd).number
      Dim party_oid As String = Person.GetPersonOID(IDNo)
      'Dim i = CSLib.API.GlobalAPI.Instrument.GetInstruments(0).instrument

      Dim d As Date = Now

      'Dim Withdrawal As New Post_RecurringWithdrawal(WithdrawalDate, WithdrawalAmount, party_oid, bank_account_oid, payee_breakdown_percentage_allocation, InstrumentAmounts)
      'Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(Withdrawal, , False)
      'result = GlobalAPI.GetResponseStreamResult(Withdrawal.GetMethod(contract_number), HttpWebRequestType.POST, InputJson)
      'result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Sub

    Public Shared Sub PostRecurringWithdrawal(IDNo As String, TaxFreeInd As Boolean, StartDate As Date, EscalationPercentage As Decimal, InitialWithdrawal As Decimal,
                                              Frequency As String, EscalationMonth As String, bank_account_oid As String,
                                              payee_breakdown_percentage_allocation As Integer, InstrumentAmounts As Dictionary(Of String, Decimal))

      'need to follow up with Faan regarding the default bank account

      Dim result As String = ""

      Dim contract_number As String = Contract.GetContract(IDNo, TaxFreeInd).number
      Dim party_oid As String = Person.GetPersonOID(IDNo)
      'Dim i = CSLib.API.GlobalAPI.Instrument.GetInstruments(0).instrument

      Dim d As Date = Now

      Dim RecurringWithdrawal As New Post_RecurringWithdrawal(StartDate, EscalationPercentage, InitialWithdrawal, Frequency, EscalationMonth, party_oid, bank_account_oid, payee_breakdown_percentage_allocation, InstrumentAmounts)
      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(RecurringWithdrawal, , False)
      result = GlobalAPI.GetResponseStreamResult(RecurringWithdrawal.GetMethod(contract_number), HttpWebRequestType.POST, InputJson)
      result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Sub

    Public Class Post_RecurringWithdrawal
      Inherits Base.GlobalAPIModelBase

      Public Sub New(StartDate As Date, EscalationPercentage As Decimal, InitialWithdrawal As Decimal, Frequency As String, EscalationMonth As String,
                     party_oid As String, bank_account_oid As String, payee_breakdown_percentage_allocation As Integer,
                     InstrumentAmounts As Dictionary(Of String, Decimal))
        Me.start_date = StartDate.ToString("yyyy-MM-dd")
        Me.escalation_percentage = New CommonModels.c_escalation_percentage(EscalationPercentage, "Percent")
        Me.initial_withdrawal = New c_initial_withdrawal(InitialWithdrawal)
        Me.frequency = New CommonModels.c_frequency(Frequency)
        Me.escalation_month = New c_escalation_month(EscalationMonth)
        Me.payee_breakdown = New c_payee_breakdown(party_oid, bank_account_oid, payee_breakdown_percentage_allocation)
        Me.investable_choice = New CommonModels.c_investable_choice(InstrumentAmounts, "ZAR")

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.recurring.RecurringWithdrawal+json"
      Public Property start_date As String
      Public Property escalation_percentage As CommonModels.c_escalation_percentage
      Public Property initial_withdrawal As c_initial_withdrawal
      Public Property frequency As CommonModels.c_frequency
      Public Property escalation_month As c_escalation_month
      Public Property payee_breakdown As c_payee_breakdown
      Public Property investable_choice As CommonModels.c_investable_choice

      Public Shadows Function GetMethod(contract_number As String) As String
        Return String.Format("/rest/contracts/urn:tau:natural:contract:{0}/recurring_withdrawals", contract_number)
      End Function

    End Class

    Public Class c_initial_withdrawal
      Inherits Base.GlobalAPIModelBase

      Public Sub New(InitialWithdrawal As Decimal)
        Me.number = InitialWithdrawal.ToString("0")
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As CommonModels.c_unit = New CommonModels.c_unit("ZAR")

    End Class

    Public Class c_escalation_month
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(EscalationMonth As String)
        MyBase.New("month", EscalationMonth)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_payee_breakdown
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(party_oid As String, bank_account_oid As String, percentage_allocation As Integer)
        MyBase.New(party_oid)
        Me.payee_allocations = New c_payee_allocations(bank_account_oid, percentage_allocation)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.recurring.PayeeBreakdown+json"
      Public Property payee_allocations As c_payee_allocations

    End Class

    Public Class c_payee_allocations
      Inherits Base.GlobalAPIModelBase

      Public Sub New(bank_account_oid As String, percentage_allocation As Integer)
        Me.elements.Add(New c_element(bank_account_oid, percentage_allocation))
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
      Public Property elements As New List(Of c_element)

    End Class

    Public Class c_element
      Inherits Base.GlobalAPIModelBase

      Public Sub New(bank_account_oid As String, percentage_allocation As Integer)
        Me.bank_account = New c_bank_account(bank_account_oid)
        Me.percentage_allocation = New CommonModels.c_percentage_allocation(percentage_allocation, "Percent")
        'Me.percentage_allocation = New c_percentage_allocation2(percentage_allocation)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.recurring.PayeeAllocation+json"
      Public Property bank_account As c_bank_account
      Public Property percentage_allocation As CommonModels.c_percentage_allocation
      'Public Property percentage_allocation As c_percentage_allocation2

    End Class

    Public Class c_bank_account
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(bank_account_oid As String)
        MyBase.New(bank_account_oid)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    'Public Class c_percentage_allocation2
    '  Inherits Base.GlobalAPIModelBase

    '  Public Sub New(percentage_allocation As Integer)
    '    Me.number = percentage_allocation.ToString("0")
    '    Me.unit = New CommonModels.c_unit("Percent")
    '  End Sub

    '  Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
    '  Public Property number As String
    '  Public Property unit As CommonModels.c_unit

    'End Class

  End Class

End Namespace