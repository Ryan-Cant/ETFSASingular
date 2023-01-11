Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Enum WithdrawalUnitType
    Amount
    Unit
  End Enum

  Public Class Withdrawals

    Public Shared Sub GetWithdrawalOptions(IDNo As String)

      Dim b As Boolean = False
      Dim contract_number As String = Contract.GetContractSummary(IDNo, CommonData.Enums.PortfolioTypeID.Normal).number
      Dim party_oid As String = Person.GetPersonOID(IDNo)
      Dim a = String.Format("/rest/instructions/withdrawals/options?contract_id=urn:tau:natural:contract:{0}", contract_number)
      Dim result = GlobalAPI.GetResponseStreamResult(a, HttpWebRequestType.GET)

		End Sub

    Public Shared Sub PostWithdrawal(IDNo As String, PortfolioTypeID As Integer, RequestedPaymentDate As Date, WithdrawalAmount As Decimal,
                                     bank_account_oid As String,
                                     InstrumentAmounts As List(Of Tuple(Of Maintenance.Instrument, Decimal, Decimal)),
                                     InstrumentQuantities As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                                     ModelPortfolioInstrument As Maintenance.Instrument,
                                     ByRef self_link As String)

      'need to follow up with Faan regarding the default bank account

      Dim result As String = ""
      Dim c = Contract.GetContractSummary(IDNo, PortfolioTypeID)
      Dim contract_number As String = c.number

      Dim d As Date = Now

      Dim Withdrawal As New Post_Withdrawal(contract_number, RequestedPaymentDate, bank_account_oid, WithdrawalAmount, InstrumentAmounts, InstrumentQuantities, ModelPortfolioInstrument)
      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(Withdrawal, , False)
      result = GlobalAPI.GetResponseStreamResult(Withdrawal.GetMethod(contract_number), HttpWebRequestType.POST, InputJson)
      self_link = GlobalAPI.GetLink(System.Web.Helpers.Json.Decode(result).links, "self")
      result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Sub

    Public Shared Sub PostRecurringWithdrawal(IDNo As String, PortfolioTypeID As Integer, StartDate As Date, EscalationPercentage As Decimal, InitialWithdrawal As Decimal,
                                              Frequency As String, EscalationMonth As String, bank_account_oid As String,
                                              payee_breakdown_percentage_allocation As Integer, InstrumentAmounts As Dictionary(Of Integer, Decimal))

      'need to follow up with Faan regarding the default bank account

      Dim result As String = ""

      Dim contract_number As String = Contract.GetContractSummary(IDNo, PortfolioTypeID).number
      Dim party_oid As String = Person.GetPersonOID(IDNo)

      Dim d As Date = Now

      Dim RecurringWithdrawal As New Post_RecurringWithdrawal(StartDate, EscalationPercentage, InitialWithdrawal, Frequency, EscalationMonth, party_oid, bank_account_oid, payee_breakdown_percentage_allocation, InstrumentAmounts)
      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(RecurringWithdrawal, , False)
      result = GlobalAPI.GetResponseStreamResult(RecurringWithdrawal.GetMethod(contract_number), HttpWebRequestType.POST, InputJson)
      result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Sub

    Public Class Post_Withdrawal
      Inherits Base.GlobalAPIModelBase

      Public Sub New(contract As String, requested_payment_date As Date, bank_account_oid As String,
                     WithdrawalAmount As Decimal,
                     InstrumentAmounts As List(Of Tuple(Of Maintenance.Instrument, Decimal, Decimal)),
                     InstrumentQuantities As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                     ModelPortfolioInstrument As Maintenance.Instrument)
        Me.instruction_owner = New CommonModels.c_instruction_owner(contract)
        Me.type = New c_withdrawal_type(Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).WithdrawalTypeOID) '"42502721483310623"
        Me.raise_funds = New c_raise_funds(Math.Abs(WithdrawalAmount), InstrumentAmounts, InstrumentQuantities, ModelPortfolioInstrument)
        Me.payments = New c_payments(requested_payment_date, bank_account_oid)

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.withdrawal.WithdrawalInstruction+json"
      Public Property instruction_owner As CommonModels.c_instruction_owner
      Public Property instruction_type As String = "Withdrawal Instruction"
      Public Property type As c_withdrawal_type
      Public Property description As String = "Withdrawal"
      Public Property raise_funds As c_raise_funds
      Public Property payments As c_payments


      Public Shadows Function GetMethod(contract_number As String) As String
        Return "/rest/instructions/withdrawals"
      End Function

    End Class

#Region " Withdrawal "

    Public Class c_raise_funds
      Inherits Base.GlobalAPIModelBase

      Public Sub New(Withdrawal As Decimal,
                     InstrumentAmounts As List(Of Tuple(Of Maintenance.Instrument, Decimal, Decimal)),
                     InstrumentQuantities As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                     ModelPortfolioInstrument As Maintenance.Instrument)
        Me.cash = New c_cash(0)

        '' This approach did not handle the scenario where there was a single sale that included both a unit and amount sale. 
        'If InstrumentAmounts.Count > 0 Then Me.fund_raising_items = New c_fund_raising_items(InstrumentAmounts, WithdrawalUnitType.Amount)
        'If InstrumentQuantities.Count > 0 Then Me.fund_raising_items = New c_fund_raising_items(InstrumentQuantities, WithdrawalUnitType.Unit)

        Me.fund_raising_items = New c_fund_raising_items(InstrumentAmounts, InstrumentQuantities, ModelPortfolioInstrument)

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.withdrawal.RaiseFunds+json"
      Public Property cash As c_cash
      Public Property fund_raising_items As c_fund_raising_items

    End Class

    Public Class c_payments
      Inherits Base.GlobalAPIModelBase

      Public Sub New(requested_payment_date As Date, bank_account_oid As String)
        Me.percentage_items = New c_percentage_items(requested_payment_date, bank_account_oid)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.withdrawal.Payments+json"
      Public Property percentage_items As c_percentage_items

    End Class

    Public Class c_percentage_items
      Inherits Base.GlobalAPIModelBase

      Public Sub New(requested_payment_date As Date, bank_account_oid As String)
        Me.elements.Add(New c_elements_percentage_items(requested_payment_date, bank_account_oid))
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
      Public Property elements As New List(Of c_elements_percentage_items)

    End Class

    Public Class c_elements_percentage_items
      Inherits Base.GlobalAPIModelBase

      Public Sub New(requested_payment_date As Date, bank_account_oid As String)
        Me.requested_payment_date = requested_payment_date.ToString("yyyy-MM-dd")
        Me.bank_account = New c_bank_account(bank_account_oid)
        Me.percentage = New CommonModels.c_percentage_allocation(100, "Percent")
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.withdrawal.PercentagePaymentItem+json"
      Public Property bank_account As c_bank_account
      Public Property percentage As CommonModels.c_percentage_allocation

      Public Property requested_payment_date As String
      Public Property description As String = "Withdrawal"

    End Class

    Public Class c_cash
      Inherits Base.GlobalAPIModelBase

      Public Sub New(Withdrawal As Decimal)
        Me.number = Withdrawal.ToString("0.00")
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As CommonModels.c_unit = New CommonModels.c_unit("ZAR")

    End Class

    Public Class c_fund_raising_items
      Inherits Base.GlobalAPIModelBase

      '' This approach did not handle the scenario where there was a single sale that included both a unit and amount sale. 
      'Public Sub New(InstrumentAmounts As Dictionary(Of String, Decimal), WithdrawalUnitType As WithdrawalUnitType)
      '  For Each e In InstrumentAmounts
      '    Select Case WithdrawalUnitType
      '      Case API.GlobalAPI.WithdrawalUnitType.Amount
      '        Me.elements.Add(New c_element_fund_raising_item_amount(e.Value, e.Key))
      '      Case API.GlobalAPI.WithdrawalUnitType.Unit
      '        Me.elements.Add(New c_element_fund_raising_item_unit(e.Value, e.Key))
      '    End Select
      '  Next

      'End Sub

      Public Sub New(InstrumentAmounts As List(Of Tuple(Of Maintenance.Instrument, Decimal, Decimal)),
                     InstrumentQuantities As List(Of Tuple(Of Maintenance.Instrument, Decimal)),
                     ModelPortfolioInstrument As Maintenance.Instrument)
        ' Add Amount Sale lines.
        If InstrumentAmounts.Count > 0 Then
          For Each e In InstrumentAmounts
            Me.elements.Add(New c_element_fund_raising_item_amount(e.Item2, e.Item1, ModelPortfolioInstrument, e.Item3))
          Next
        End If
        ' Add Quantity Sale lines
        If InstrumentQuantities.Count > 0 Then
          For Each e In InstrumentQuantities
            Me.elements.Add(New c_element_fund_raising_item_unit(e.Item2, e.Item1))
          Next
        End If
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
      Public Property elements As New element_list


    End Class

    <Singular.DataAnnotations.VariableContents>
    Public Class element_list
      Inherits List(Of c_element_fund_raising_item_base)

    End Class

    Public MustInherit Class c_element_fund_raising_item_base
      Inherits Base.GlobalAPIModelBase

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.FundRaisingAmount+json"
      Public Property instrument As CommonModels.c_investable
      Public Property portfolio As c_portfolio

    End Class

    Public Class c_element_fund_raising_item_amount
      Inherits c_element_fund_raising_item_base

      Public Sub New(WithdrawalAmount As Decimal, Instrument As Maintenance.Instrument, ModelPortfolioInstrument As Maintenance.Instrument, Percent As Decimal)
        Me.amount = New c_amount(If(Percent <> 0, Percent, WithdrawalAmount), If(Percent <> 0, "Percent", "ZAR"))
        Me.instrument = New CommonModels.c_investable(Instrument.GetAPINodeValue(), Instrument.GetAPINode())
        If ModelPortfolioInstrument Is Nothing Then
          Me.portfolio = New c_portfolio()
        Else
          Me.portfolio = New c_portfolio(ModelPortfolioInstrument)
        End If
      End Sub

      Public Property amount As c_amount

    End Class

    Public Class c_element_fund_raising_item_unit
      Inherits c_element_fund_raising_item_base

      Public Sub New(WithdrawalAmount As Decimal, Instrument As Maintenance.Instrument)
        Me.amount = New c_amount(WithdrawalAmount, Instrument.GetAPINodeValue())
        Me.instrument = New CommonModels.c_investable(Instrument.GetAPINodeValue(), Instrument.GetAPINode())
        Me.portfolio = New c_portfolio()
      End Sub

      Public Property amount As c_amount

    End Class

    Public Class c_amount
      Inherits Base.GlobalAPIModelBase

      Public Sub New(Withdrawal As Decimal, unit As String)
        Me.number = Withdrawal.ToString("0.00")
        Me.unit = New CommonModels.c_unit(unit)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As CommonModels.c_unit

    End Class

    Public Class c_portfolio
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New()
        MyBase.New(Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).InstrumentsPortfolioOID())
      End Sub

      Public Sub New(ModelPortfolioInstrument As Maintenance.Instrument)
        MyBase.New("model_portfolio", ModelPortfolioInstrument.InstrumentName, True)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

#End Region

#Region " Recurring Withdrawal "

		Public Class Post_RecurringWithdrawal
      Inherits Base.GlobalAPIModelBase

      Public Sub New(StartDate As Date, EscalationPercentage As Decimal, InitialWithdrawal As Decimal, Frequency As String, EscalationMonth As String,
                     party_oid As String, bank_account_oid As String, payee_breakdown_percentage_allocation As Integer,
                     InstrumentAmounts As Dictionary(Of Integer, Decimal))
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

#End Region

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

    Public Class c_withdrawal_type
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(WithdrawalType_OID As String)
        MyBase.New(WithdrawalType_OID)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

	End Class

End Namespace