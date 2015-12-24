Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace GlobalAPI

  Public Class Contributions

    Public Shared Sub PostLumpSumContribution(IDNo As String, TaxFreeInd As Boolean, Amount As Integer)

      Dim result As String = ""

      Try
        Dim contract_number As String = Contract.GetContract(IDNo, TaxFreeInd).number
        Dim i = Instrument.GetInstruments(0).instrument

        Dim d As Date = Now

        If TaxFreeInd Then
          Dim invetor_oid As String = Person.GetInvestorOID(IDNo)
          Dim l = String.Format("/rest/role/investors/urn:tau:persistent:{0}:0/tax_free_contributions", invetor_oid)
          l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
          Dim elements As System.Web.Helpers.DynamicJsonArray = System.Web.Helpers.Json.Decode(l).elements
          Dim AnnualTotal As Decimal = elements(0).year_total.number
          Dim LifetimeTotal As Decimal = elements(0).lifetime_total.number

          Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).TaxFreeSavingsPlanName
          l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_annual", product_name)
          l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
          elements = System.Web.Helpers.Json.Decode(l).elements
          Dim AnnualLimit As Decimal = elements(0).amount.number
          l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_lifetime", product_name)
          l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
          elements = System.Web.Helpers.Json.Decode(l).elements
          Dim LifetimeLimit As Decimal = elements(0).amount.number

          If AnnualLimit + Amount > AnnualTotal Then
            Throw New Exception(String.Format("Cannot load lump sum payment as this will exceed the annual limit of {0}. The maximum contribution allowed is {1}", AnnualLimit.ToString("R #,##0.00"), (AnnualLimit - AnnualTotal).ToString("R #,##0.00")))
          ElseIf LifetimeTotal + Amount > LifetimeLimit Then
            Throw New Exception(String.Format("Cannot load lump sum payment as this will exceed the lifetime limit of {0}. The maximum contribution allowed is {1}", LifetimeLimit.ToString("R #,##0.00"), (LifetimeLimit - LifetimeTotal).ToString("R #,##0.00")))
          End If

        End If


        Dim LumpSumContribution As New Post_LumpSumContribution(Now.Date, "Premium Instruction", Now.Date, contract_number, i, 100, Amount)
        Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(LumpSumContribution, , False)
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetPostRequest(LumpSumContribution.GetMethod, InputJson)
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
        result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")


      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try

    End Sub

    Public Shared Sub PostRecurringContribution(IDNo As String, TaxFreeInd As Boolean, Amount As Integer)

      Dim result As String = ""

      Try
        Dim contract_number As String = Contract.GetContract(IDNo, TaxFreeInd).number
        Dim i = Instrument.GetInstruments(0).instrument

        Dim d As Date = Now

        If TaxFreeInd Then
          Dim invetor_oid As String = Person.GetInvestorOID(IDNo)
          Dim l = String.Format("/rest/role/investors/urn:tau:persistent:{0}:0/tax_free_contributions", invetor_oid)
          l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
          Dim elements As System.Web.Helpers.DynamicJsonArray = System.Web.Helpers.Json.Decode(l).elements
          Dim AnnualTotal As Decimal = elements(0).year_total.number
          Dim LifetimeTotal As Decimal = elements(0).lifetime_total.number

          Dim product_name As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GlobalAPISettings).TaxFreeSavingsPlanName
          l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_annual", product_name)
          l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
          elements = System.Web.Helpers.Json.Decode(l).elements
          Dim AnnualLimit As Decimal = elements(0).amount.number
          l = String.Format("/rest/products/urn:tau:natural:product:{0}/tax_free_limit_lifetime", product_name)
          l = GlobalAPI.GetResponseStreamResult(l, HttpWebRequestType.GET)
          elements = System.Web.Helpers.Json.Decode(l).elements
          Dim LifetimeLimit As Decimal = elements(0).amount.number

          If AnnualLimit + Amount > AnnualTotal Then
            Throw New Exception(String.Format("Cannot load lump sum payment as this will exceed the annual limit of {0}. The maximum contribution allowed is {1}", AnnualLimit.ToString("R #,##0.00"), (AnnualLimit - AnnualTotal).ToString("R #,##0.00")))
          ElseIf LifetimeTotal + Amount > LifetimeLimit Then
            Throw New Exception(String.Format("Cannot load lump sum payment as this will exceed the lifetime limit of {0}. The maximum contribution allowed is {1}", LifetimeLimit.ToString("R #,##0.00"), (LifetimeLimit - LifetimeTotal).ToString("R #,##0.00")))
          End If

        End If


        Dim RecurringContribution As New Post_RecurringContribution(Now.Date, Now.Date.AddMonths(12), 20000, "Monthly", True, 6, i, 100)
        Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(RecurringContribution, , False)
        Dim req As System.Net.HttpWebRequest = GlobalAPI.GetPostRequest(RecurringContribution.GetMethod(contract_number), InputJson)
        Using resp As IO.Stream = req.GetResponse.GetResponseStream()
          Using sr As New IO.StreamReader(resp)
            result = sr.ReadToEnd()
            GlobalAPI.LogJsonResponse(req.Address.AbsoluteUri, InputJson, result)
          End Using
        End Using
        result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")


      Catch ex As Net.WebException
        Dim err As String = ""
        Using sr As New IO.StreamReader(ex.Response.GetResponseStream)
          err = sr.ReadToEnd()
          System.Diagnostics.Debug.Print(err)
        End Using
      End Try

    End Sub

    Public Shared Function GetRecurringContribution(IDNo As String, TaxFreeInd As Boolean) As Get_RecurringContribution

      Dim RecurringContribution As Get_RecurringContribution = Nothing
      Dim c = Contract.GetContract(IDNo, TaxFreeInd)
      Dim link As String = ""
      If c.links.TryGetValue("recurring_contributions", link) Then
        Dim [error] As String = ""
        Dim result As String = GlobalAPI.GetResponseStreamResult(link, HttpWebRequestType.GET, [error])
        If String.IsNullOrEmpty([error]) Then
          RecurringContribution = (From e In CType(System.Web.Helpers.Json.Decode(result).elements, System.Web.Helpers.DynamicJsonArray)
                                   Select New Get_RecurringContribution(e.id, e.start_date, e.end_date, e.next_anniversary_date, e.contribution_day,
                                                                        e.escalation_day, e.escalation_month, e.links)).FirstOrDefault

        End If
      End If
      Return RecurringContribution

    End Function

    Public Shared Function CancelRecurringContribution(IDNo As String, TaxFreeInd As Boolean) As String

      Dim product_name As String = GlobalAPI.GetProductName(TaxFreeInd)
      Dim RecurringContribution As Get_RecurringContribution = GetRecurringContribution(IDNo, TaxFreeInd)
      If RecurringContribution IsNot Nothing Then
        Dim link As String = ""
        If RecurringContribution.links.TryGetValue("cancel", link) Then
          link = String.Format("{0}&termination_date={1}", link, Now.Date.ToString("yyyy-MM-dd"))
          Dim [error] As String = ""
          Dim result As String = GlobalAPI.GetResponseStreamResult(link, HttpWebRequestType.DELETE, [error])
          result = GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")
          Return ""
        Else
          Return String.Format("Error while cancelling the recurring contribution {0} for the product {1}. No cancel link found.", IDNo, product_name)
        End If
      Else
        Return String.Format("No recurring contribution for {0} for the product {1}", IDNo, product_name)
      End If

    End Function

    Public Class Post_RecurringContribution
      Inherits Base.GlobalAPIModelBase

      Public Sub New(StartDate As Date, EndDate As Date, InitialContribution As Decimal, Frequency As String,
                     ForceTerminationofOpen As Boolean, EscalationPercentage As Decimal, instrument As String, percentage_allocation As Integer)
        Me.start_date = StartDate.ToString("yyyy-MM-dd")
        'Me.end_date = EndDate.ToString("yyyy-MM-dd")
        Me.force_termination_of_open = ForceTerminationofOpen.ToString.ToLower
        Me.escalation_percentage = New c_escalation_percentage(EscalationPercentage)
        Me.initial_contribution = New c_initial_contribution(InitialContribution)
        Me.frequency = New c_frequency(Frequency)
        Me.investable_choice = New c_investable_choice(instrument, percentage_allocation)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instruction.recurring.RecurringContribution+json"
      Public Property start_date As String
      'Public Property end_date As String
      Public Property force_termination_of_open As String
      Public Property escalation_percentage As c_escalation_percentage
      Public Property initial_contribution As c_initial_contribution
      Public Property frequency As c_frequency
      Public Property investable_choice As c_investable_choice

      Public Class c_initial_contribution
        Inherits Base.GlobalAPIModelBase
        Public Sub New(InitialContribution As Decimal)
          Me.number = InitialContribution.ToString("0")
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

      Public Class c_escalation_percentage
        Inherits Base.GlobalAPIModelBase
        Public Sub New(EscalationPercentage As Decimal)
          Me.number = EscalationPercentage.ToString("0")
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

      Public Class c_frequency
        Inherits Base.GlobalAPIModelBase_WithID
        Public Sub New(Frequency As String)
          MyBase.New("frequency", Frequency)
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

      Public Shadows Function GetMethod(contract_number As String) As String
        Return String.Format("/rest/contracts/urn:tau:natural:contract:{0}/recurring_contributions", contract_number)
      End Function

    End Class

    Public Class Post_LumpSumContribution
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

    Public Class Get_RecurringContribution

      Public Property links As New Dictionary(Of String, String)
      Public Property id As String
      Public Property start_date As String
      Public Property end_date As String
      Public Property next_anniversary_date As String
      Public Property contribution_day As String
      Public Property escalation_day As String
      Public Property escalation_month As String

      Public Sub New(id As String, start_date As String, end_date As String, next_anniversary_date As String, contribution_day As String,
                     escalation_day As String, escalation_month As String, links As System.Web.Helpers.DynamicJsonArray)
        Me.id = id
        Me.start_date = start_date
        'Me.end_date = end_date
        Me.next_anniversary_date = next_anniversary_date
        Me.contribution_day = contribution_day
        Me.escalation_day = escalation_day
        Me.escalation_month = escalation_month
        For Each o As Object In links
          Me.links.Add(o.rel, o.href)
        Next
      End Sub

    End Class

  End Class

End Namespace