Imports System.Globalization
Imports ET.Lib.API.GlobalAPI.Models.Contract

Namespace API.GlobalAPI

  Public Class Contributions

    Public Enum instruction_state
      Done
      Failed
      Pending
      LinkNotFound
      Cancelled
    End Enum

    Public Shared Function PendingDirectDebitTradeDone(self_link As String, ByRef PendingAmount As Decimal, TradeTypeID As CommonData.Enums.TradeType) As instruction_state

      If String.IsNullOrEmpty(self_link) Then Return False

      Dim result As String = GlobalAPI.GetResponseStreamResult(self_link, API.HttpWebRequestType.GET)
      Dim base As API.GlobalAPI.JSON.LumpSumContribution.Trade = Newtonsoft.Json.JsonConvert.DeserializeObject(Of API.GlobalAPI.JSON.LumpSumContribution.Trade)(result)

      If Not IsNothing(base) Then
        If TradeTypeID = CommonData.Enums.TradeType.Withdrawal AndAlso base.instruction_state <> "Done" Then
          ' Withdrawals can be cancelled on the Request as opposed to the Instruction, in this case the Request status takes preference
          Dim RequestStatus = Request.GetRequestResponse(base.id).elements.Where(Function(c) c.subject.id = base.id).FirstOrDefault().status

          If Not String.IsNullOrEmpty(RequestStatus) AndAlso RequestStatus = "Cancelled" Then
            Return instruction_state.Cancelled
          End If
        End If

        Select Case base.instruction_state
          Case "Done"
            Return instruction_state.Done
          Case "Failed"
            Return instruction_state.Failed
          Case "Raising funds"
            Return instruction_state.Pending
          Case "Cancelled"
            Return instruction_state.Cancelled
          Case Else
            PendingAmount = -1
            Return instruction_state.LinkNotFound
        End Select
      Else
        Return instruction_state.LinkNotFound
      End If

    End Function

    Public Shared Function PostLumpSumContribution(IDNo As String, TaxFreeInd As Boolean, TotalAmount As Decimal, PaymentMethod As String,
                                              InstrumentAmounts As Dictionary(Of Integer, Decimal), PortfolioTypeID As Integer,
                                                    Optional bank_oid As String = "",
                                                    Optional ByRef FailedReason As String = "",
                                                    Optional ByRef LimitExceeded As Boolean = False,
                                                    Optional ByRef self_link As String = "") As Boolean

      Dim result As String = ""

      Dim contract_number As String = Contract.GetContractSummary(IDNo, PortfolioTypeID).number

      Dim d As Date = Now

      If TaxFreeInd Then
        Dim invetor_oid As String = Person.GetInvestorOID(IDNo)
        Dim url = String.Format("/rest/role/investors/urn:tau:persistent:{0}:0/tax_free_contributions", invetor_oid)

        Dim tax_free_contributions = API.GlobalAPI.Models.tax_free_contributions.ReadJSON(GlobalAPI.GetResponseStreamResult(url, HttpWebRequestType.GET))
        Dim AnnualTotal As Decimal = 0
        Dim LifetimeTotal As Decimal = 0
        If tax_free_contributions IsNot Nothing Then
          tax_free_contributions.GetTotals(AnnualTotal, LifetimeTotal, DateTime.Now.Date)
        End If

        Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).TaxFreeSavingsPlanName
        Dim l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_annual", product_name)
        l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
        Dim elements1 = DirectCast(System.Web.Helpers.Json.Decode(l).elements, System.Web.Helpers.DynamicJsonArray).Where(Function(f) f.effective_date < Now.Date).OrderByDescending(Function(f) f.effective_date)
        Dim AnnualLimit As Decimal = elements1(0).amount.number
        l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_lifetime", product_name)
        l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
        Dim elements2 = DirectCast(System.Web.Helpers.Json.Decode(l).elements, System.Web.Helpers.DynamicJsonArray).Where(Function(f) f.effective_date < Now.Date).OrderByDescending(Function(f) f.effective_date)
        Dim LifetimeLimit As Decimal = elements2(0).amount.number

        If AnnualTotal + TotalAmount > AnnualLimit Then
          FailedReason = String.Format("Cannot load lump sum payment as this will exceed the annual limit of {0}. The maximum contribution allowed is {1}", AnnualLimit.ToString("R #,##0.00"), (AnnualLimit - AnnualTotal).ToString("R #,##0.00"))
          LimitExceeded = True
          Return False
        ElseIf LifetimeTotal + TotalAmount > LifetimeLimit Then
          FailedReason = String.Format("Cannot load lump sum payment as this will exceed the lifetime limit of {0}. The maximum contribution allowed is {1}", LifetimeLimit.ToString("R #,##0.00"), (LifetimeLimit - LifetimeTotal).ToString("R #,##0.00"))
          LimitExceeded = True
          Return False
        End If

      End If

      Dim LumpSumContribution As New Post_LumpSumContribution(Now.Date, "Premium Instruction", Now.Date, contract_number, InstrumentAmounts, TotalAmount, , PaymentMethod, bank_oid)
      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(LumpSumContribution, , False)
      result = GlobalAPI.GetResponseStreamResult(LumpSumContribution.GetMethod, HttpWebRequestType.POST, InputJson)
      If String.IsNullOrEmpty(result) Then
        Return False
      Else
        self_link = GlobalAPI.GetLink(System.Web.Helpers.Json.Decode(result).links, "self")
        result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")
        If String.IsNullOrEmpty(result) Then
          Return False
        Else
          Return True
        End If
      End If

    End Function

    Public Shared Sub PostRecurringContribution(IDNo As String, TaxFreeInd As Boolean, Amount As Integer, StartDate As Date,
                                                InstrumentAmounts As Dictionary(Of Integer, Decimal), bank_oid As String, PortfolioTypeID As Integer)

      'need to follow up with Faan regarding the default bank account

      Dim result As String = ""

      Dim contract_number As String = Contract.GetContractSummary(IDNo, PortfolioTypeID).number

      Dim d As Date = Now

      If TaxFreeInd Then
        Dim invetor_oid As String = Person.GetInvestorOID(IDNo)
        Dim l = String.Format("/rest/role/investors/urn:tau:persistent:{0}:0/tax_free_contributions", invetor_oid)
        l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
        Dim elements As System.Web.Helpers.DynamicJsonArray = System.Web.Helpers.Json.Decode(l).elements
        Dim AnnualTotal As Decimal = 0
        Dim LifetimeTotal As Decimal = 0
        If elements.Count > 0 Then
          Dim LastTaxYearIndex = elements.Count - 1
          If Now.Date > elements(LastTaxYearIndex).tax_year.end_date Then
            AnnualTotal = 0
          Else
            AnnualTotal = elements(LastTaxYearIndex).year_total.number
          End If
          LifetimeTotal = elements(LastTaxYearIndex).lifetime_total.number
        End If

        Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).TaxFreeSavingsPlanName
        l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_annual", product_name)
        l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
        Dim elements1 = DirectCast(System.Web.Helpers.Json.Decode(l).elements, System.Web.Helpers.DynamicJsonArray).Where(Function(f) f.effective_date < Now.Date).OrderByDescending(Function(f) f.effective_date)
        Dim AnnualLimit As Decimal = elements1(0).amount.number
        'elements = System.Web.Helpers.Json.Decode(l).elements
        'Dim AnnualLimit As Decimal = elements(0).amount.number
        l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_lifetime", product_name)
        l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)

        Dim elements2 = DirectCast(System.Web.Helpers.Json.Decode(l).elements, System.Web.Helpers.DynamicJsonArray).Where(Function(f) f.effective_date < Now.Date).OrderByDescending(Function(f) f.effective_date)
        Dim LifetimeLimit As Decimal = elements2(0).amount.number

        ' elements = System.Web.Helpers.Json.Decode(l).elements
        'Dim LifetimeLimit As Decimal = elements(0).amount.number

        If AnnualTotal + Amount > AnnualLimit Then
          Throw New Exception(String.Format("Cannot load lump sum payment ({0}) as this will exceed the annual limit of {1}. The maximum contribution allowed is {1}", IDNo, AnnualLimit.ToString("R #,##0.00"), (AnnualLimit - AnnualTotal).ToString("R #,##0.00")))
        ElseIf LifetimeTotal + Amount > LifetimeLimit Then
          Throw New Exception(String.Format("Cannot load lump sum payment ({0}) as this will exceed the lifetime limit of {1}. The maximum contribution allowed is {1}", IDNo, LifetimeLimit.ToString("R #,##0.00"), (LifetimeLimit - LifetimeTotal).ToString("R #,##0.00")))
        End If

      End If


      Dim RecurringContribution As New Post_RecurringContribution(StartDate, StartDate.AddMonths(1200), Amount, "Monthly", True, 0, InstrumentAmounts, bank_oid)
      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(RecurringContribution, , False)
      result = GlobalAPI.GetResponseStreamResult(RecurringContribution.GetMethod(contract_number), HttpWebRequestType.POST, InputJson)
      result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Sub

    Public Shared Function GetRecurringContribution(IDNo As String, PortfolioTypeID As Integer) As Get_RecurringContribution

      Dim RecurringContribution As Get_RecurringContribution = Nothing
      Dim c = Contract.GetContractSummary(IDNo, PortfolioTypeID)

      If c IsNot Nothing Then
        Dim ContractModelObject As ContractModel = ContractModel.GetContractModel(c.id)

        If Not IsNothing(ContractModelObject) Then
          Dim link As ContractModel.Link = ContractModelObject.links.FirstOrDefault(Function(i) i.rel = "all_recurring_contributions")

          If Not Singular.Misc.IsNullNothing(link) AndAlso Not String.IsNullOrEmpty(link.href) Then
            Dim [error] As String = ""

            Dim result = GlobalAPI.GetResponseStreamResult(link.href, HttpWebRequestType.GET, [error])
            If String.IsNullOrEmpty([error]) Then
              RecurringContribution = (From e In CType(System.Web.Helpers.Json.Decode(result).elements, System.Web.Helpers.DynamicJsonArray)
                                       Where IsNothing(e.end_date)
                                       Select New Get_RecurringContribution(e.id, e.start_date, e.end_date, e.next_anniversary_date, e.contribution_day,
                                                                         e.escalation_day, e.escalation_month, e.last_processed_date, e.next_collection_date, e.links)).FirstOrDefault
            End If
          End If
        End If
      End If

      Return RecurringContribution

    End Function

    Public Shared Function CancelRecurringContribution(IDNo As String, PortfolioTypeID As Integer) As Boolean

      Dim product_name As String = GlobalAPI.GetProductName(PortfolioTypeID)
      Dim RecurringContribution As Get_RecurringContribution = GetRecurringContribution(IDNo, PortfolioTypeID)

      If RecurringContribution IsNot Nothing Then
        Dim link As String = ""

        If RecurringContribution.links.TryGetValue("terminate_v2", link) Then
          Dim result As String = ""

          Dim PostCancellationBody = New Post_RecurringContributionTerminationDate(RecurringContribution.next_collection_date, RecurringContribution.last_processed_date)

          Dim [error] As String = ""
          result = GlobalAPI.GetResponseStreamResult(link, HttpWebRequestType.POST, Web.Helpers.Json.Encode(PostCancellationBody), [error])
          If Not String.IsNullOrEmpty(result) Then
            result = GlobalAPI.GetAndExecuteLink(Web.Helpers.Json.Decode(result).links, "submit_request")
            Return True
          End If
        Else
          Web.WebError.LogError(New Exception($"Error while cancelling the recurring contribution {IDNo} for the product {product_name}. No cancel link found."))
        End If
      Else
        Web.WebError.LogError(New Exception($"No recurring contribution for {IDNo} for the product {product_name}"))
        Return True
      End If

      Return False

    End Function

#Region " Post Data Model "

    Public Class Post_RecurringContribution
      Inherits Base.GlobalAPIModelBase

      Public Sub New(StartDate As Date, EndDate As Date, InitialContribution As Decimal, Frequency As String,
                     ForceTerminationofOpen As Boolean, EscalationPercentage As Decimal, InstrumentAmounts As Dictionary(Of Integer, Decimal),
                      bank_oid As String)

        Me.start_date = StartDate.ToString("yyyy-MM-dd")
        'Me.end_date = EndDate.ToString("yyyy-MM-dd")
        Me.force_termination_of_open = ForceTerminationofOpen.ToString.ToLower
        Me.escalation_percentage = New CommonModels.c_escalation_percentage(EscalationPercentage, "Percent")
        Me.initial_contribution = New c_initial_contribution(InitialContribution)
        Me.frequency = New CommonModels.c_frequency(Frequency)
        Me.investable_choice = New CommonModels.c_investable_choice(InstrumentAmounts, "Percent")
        Me.bank_account = New CommonModels.c_bank_account(bank_oid)

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.recurring.RecurringContribution+json"
      Public Property start_date As String
      'Public Property end_date As String
      Public Property force_termination_of_open As String
      Public Property escalation_percentage As CommonModels.c_escalation_percentage
      Public Property initial_contribution As c_initial_contribution
      Public Property frequency As CommonModels.c_frequency
      Public Property investable_choice As CommonModels.c_investable_choice
      Public Property bank_account As CommonModels.c_bank_account

      Public Shadows Function GetMethod(contract_number As String) As String
        Return String.Format("/rest/contracts/urn:tau:natural:contract:{0}/recurring_contributions", contract_number)
      End Function

    End Class

    Public Class Post_LumpSumContribution
      Inherits Base.GlobalAPIModelBase

      Public Sub New(contribution_date As Date, instruction_type As String, deposit_date As Date,
                     contract As String, InstrumentAmounts As Dictionary(Of Integer, Decimal), lump_sum_amount As Decimal,
                     Optional premium_type As String = "Single Investment", Optional payment_method As String = "EFT",
                     Optional bank_account As String = "")
        Me.contribution_date = contribution_date.ToString("yyyy-MM-dd")
        Me.instruction_type = instruction_type
        Me.deposit_date = deposit_date.ToString("yyyy-MM-dd")

        Me.instruction_owner = New CommonModels.c_instruction_owner(contract)
        Me.investable_choice = New CommonModels.c_investable_choice(InstrumentAmounts, "Percent")
        Me.contribution_type = New c_contribution_type(premium_type)
        Me.lump_sum_amount = New c_lump_sum_amount(lump_sum_amount)
        Me.method_of_payment = New c_method_of_payment(payment_method)
        If Not String.IsNullOrEmpty(bank_account) Then Me.bank_account = New CommonModels.c_bank_account(bank_account)

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.lumpsum.LumpSumContribution+json"
      Public Property instruction_owner As CommonModels.c_instruction_owner
      Public Property investable_choice As CommonModels.c_investable_choice
      Public Property contribution_date As String
      Public Property contribution_type As c_contribution_type
      Public Property instruction_type As String
      Public Property lump_sum_amount As c_lump_sum_amount
      Public Property method_of_payment As c_method_of_payment
      Public Property bank_account As CommonModels.c_bank_account
      Public Property deposit_date As String


      Public Overrides Function GetMethod() As String
        Return "/rest/instructions/lump_sum_contributions"
      End Function

    End Class

    Public Class c_initial_contribution
      Inherits Base.GlobalAPIModelBase

      Public Sub New(InitialContribution As Decimal)
        Me.number = InitialContribution.ToString("0")
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As CommonModels.c_unit = New CommonModels.c_unit("ZAR")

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

      Public Sub New(lump_sum_amount As Decimal)
        Me.number = lump_sum_amount.ToString("0.00")
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As CommonModels.c_unit = New CommonModels.c_unit("ZAR")

    End Class

    Public Class c_method_of_payment
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(payment_method As String)
        MyBase.New("payment_method", payment_method)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

#End Region

#Region " Get Data Model "

    Public Class Get_RecurringContribution

      Public Property links As New Dictionary(Of String, String)
      Public Property id As String
      Public Property start_date As String
      Public Property end_date As String
      Public Property next_anniversary_date As String
      Public Property contribution_day As String
      Public Property escalation_day As String
      Public Property escalation_month As String
      Public Property last_processed_date As String
      Public Property next_collection_date As String = String.Empty

      Public Sub New(id As String, start_date As String, end_date As String, next_anniversary_date As String, contribution_day As String,
                     escalation_day As String, escalation_month As String, last_processed_date As String, next_collection_date As String, links As System.Web.Helpers.DynamicJsonArray)
        Me.id = id
        Me.start_date = start_date
        'Me.end_date = end_date
        Me.next_anniversary_date = next_anniversary_date
        Me.contribution_day = contribution_day
        Me.escalation_day = escalation_day
        Me.escalation_month = escalation_month
        Me.last_processed_date = last_processed_date
        Me.next_collection_date = next_collection_date
        For Each o As Object In links
          Me.links.Add(o.rel, o.href)
        Next
      End Sub

    End Class

    Public Class Post_RecurringContributionTerminationDate

      Public Sub New(nextCollectionDate As String, lastProcessedDate As String)

        If String.IsNullOrEmpty(lastProcessedDate) Then
          ' If lastProcessedDate is empty, it means the investor set up a recurring contribution but cancelled before any debit order was processed.
          ' In this case termination_date must remain null/empty so that Tau deletes the entire recurring contribution instead of closing it.
          Return
        End If

        Dim parsedCollectionDate As Date
        If Date.TryParse(nextCollectionDate, parsedCollectionDate) Then
          Me.termination_date = parsedCollectionDate.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        Else
          Throw New Exception(String.Format("Failed to parse next collection date '{0}' for recurring contribution termination.", nextCollectionDate))
        End If

      End Sub

      Public Property termination_date As String = String.Empty

    End Class

#End Region

  End Class

End Namespace