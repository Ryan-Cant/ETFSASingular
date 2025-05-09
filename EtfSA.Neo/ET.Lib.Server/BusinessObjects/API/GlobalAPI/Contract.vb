Imports ET.Api.Models
Imports ET.Lib.API.GlobalAPI.Models
Imports ET.Lib.API.GlobalAPI.Models.AggregatePortfolio
Imports ET.Lib.API.GlobalAPI.Models.Fees
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Serialization

Namespace API.GlobalAPI

  Public Class Contract

    Public Shared Function GetIRRCalculation(Contract As ContractSummary) As Decimal

      Dim obj = GetContractXIRR(Contract, Now.Date)
      If obj Is Nothing OrElse obj.result_is_error Then
        Return 0
      Else
        Return obj.annualised_xirr.number
      End If

    End Function

    ''' <summary>
    ''' This will create a contractSummary for the investor. If 'investor_oid' is left blank the IDNo will be used to fetch it
    ''' </summary>
    ''' <param name="IDNo">SA ID number of the person</param>
    ''' <param name="investor_oid">Leave blank if unknown</param>
    ''' <param name="PortfolioTypeID"></param>
    ''' <remarks></remarks>
    Public Shared Sub PostContract(IDNo As String, PortfolioTypeID As Integer, Optional investor_oid As String = "")

      Dim product_name As String = GlobalAPI.GetProductName(PortfolioTypeID)

      If String.IsNullOrEmpty(investor_oid) Then investor_oid = Person.GetInvestorOID(IDNo)

      Dim agency_name As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).AgencyName
      Dim ifa_name As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).IFAName
      Dim fee_split_name As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).FeeSplitName
      Dim fee_split As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).FeeSplitOID
      Dim fee_structure_name As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).FeeStructureName
      Dim brand_name As String = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).BrandName
      Dim contract As New Post_Contract(Now.Date, agency_name, ifa_name, investor_oid, fee_split, fee_structure_name, product_name, brand_name)

      Dim InputJson As String = Singular.Web.Data.JSonWriter.SerialiseObject(contract, , False)
      Dim result = GlobalAPI.GetResponseStreamResult(contract.GetMethod, HttpWebRequestType.POST, InputJson)

      If Singular.SystemSettings.GetSystemSetting(Of SystemSettings.APISettings).AutoApproveContract Then GlobalAPI.GetAndExecuteLink(System.Web.Helpers.Json.Decode(result).links, "submit_request")

    End Sub

    Public Shared Sub PostFees(contractNumber As String, description As String, requiresInvestmentAdvice As Boolean)

      Dim currentFee = Fee.GetFeeModel(contractNumber)
      Dim finacial_advice_fee As Decimal = If(requiresInvestmentAdvice, Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).FinancialAdviseFeePercentage, 0)
      Dim feeBasisId As String = currentFee.ifa_fixed_fee_rules.elements.First.fee_basis.id
      Dim feeEventId As String = currentFee.ifa_fixed_fee_rules.elements.First.fee_event.id
      Dim feeNameId As String = currentFee.ifa_fixed_fee_rules.elements.First.fee_name.id

      If currentFee.ifa_fixed_fee_rules.elements.First.fixed_rate.number <> finacial_advice_fee Then

        Dim ifa_fixed_fee_rules As New IFAFixedFeeRule(finacial_advice_fee, feeBasisId, feeEventId, feeNameId)
        Dim newFee As New Fee(contractNumber, description, Now, ifa_fixed_fee_rules)

        Dim InputJson = Web.Data.JSonWriter.SerialiseObject(newFee, , False)
        Dim result = GlobalAPI.GetResponseStreamResult(newFee.GetMethod, HttpWebRequestType.POST, InputJson)

        If Not String.IsNullOrEmpty(result) Then
          GlobalAPI.GetAndExecuteLink(Web.Helpers.Json.Decode(result).links, "submit_request")
        End If

      End If
    End Sub

    Public Shared Sub PostFundRaisingStrategy(contractNumber As String)

      Dim fundRaisingStrategy = New SellFeeFundingRaisingStrategy(contractNumber)
      Dim InputJson = Web.Data.JSonWriter.SerialiseObject(fundRaisingStrategy, , False)
      Dim result = GlobalAPI.GetResponseStreamResult(fundRaisingStrategy.GetMethod, HttpWebRequestType.POST, InputJson)

      If Not String.IsNullOrEmpty(result) Then
        GlobalAPI.GetAndExecuteLink(Web.Helpers.Json.Decode(result).links, "submit_request")
      End If

    End Sub

    Public Shared Function GetContractSummary(IDNo As String, PortfolioTypeID As Integer) As ContractSummary

      Try
        Dim product_name As String = GlobalAPI.GetProductName(PortfolioTypeID)
        Dim ContractSummaries As List(Of ContractSummary) = (From s As ContractSummary In Get_ContractSummaryList.GetContractSummaries(IDNo)
                                                             Where s.product = product_name
                                                             Order By s.commencement_date Descending
                                                             Select s).ToList
        Dim cs As ContractSummary = ContractSummaries.FirstOrDefault
        Return cs
      Catch bcex As BrokerConnectionException
        Web.WebError.LogError(bcex, "API.GlobalAPI.Contract.GetContract", String.Format("IDNo: '{0}', AccountID: {1}", IDNo, PortfolioTypeID.ToString()))
        Throw bcex
      Catch ex As Exception
        Web.WebError.LogError(ex, "API.GlobalAPI.Contract.GetContract", String.Format("IDNo: '{0}', AccountID: {1}", IDNo, PortfolioTypeID.ToString()))
        Return Nothing
      End Try

    End Function

    ''' <summary>
    ''' Gets the contract id for the current investor of the logged in user.
    ''' </summary>
    ''' <param name="PortfolioTypeID"></param>
    Public Shared Function GetContractSummary(PortfolioTypeID As Integer) As ContractSummary

      Dim Identity = Security.ETWebSecurity.CurrentIdentity

      If Identity.ContractIdMapping Is Nothing Then
        SyncLock Identity
          If Identity.ContractIdMapping Is Nothing Then
            CreateContractMapping(Identity)
          End If
        End SyncLock
      End If

      Dim Contract As ContractSummary = Nothing
      Identity.ContractIdMapping.TryGetValue(PortfolioTypeID, Contract)

      Return Contract

    End Function

    ''' <summary>
    ''' Gets the contract summary for a specific investor.
    ''' </summary>
    ''' <param name="InvestorID"></param>
    ''' <param name="PortfolioTypeID"></param>
    Public Shared Function GetInvestorContractSummary(InvestorID As Integer, PortfolioTypeID As Integer) As ContractSummary

      Dim Investor = ET.Lib.Investors.Investor.GetInvestor(InvestorID, False)
      Dim Contract As ContractSummary = Nothing

      Dim Mapping = New Dictionary(Of Integer, ContractSummary)

      Dim Contracts = Get_ContractSummaryList.GetContractSummaries(Investor.IDNo).OrderByDescending(Function(c) c.commencement_date)
      For Each Contract In Contracts
        Dim PortfolioType = GlobalAPI.GetPortfolioTypeIdFromProductName(Contract.product)
        If PortfolioType <> -1 AndAlso Not Mapping.ContainsKey(PortfolioType) Then
          Mapping.Add(PortfolioType, Contract)
        End If
      Next

      Mapping.TryGetValue(PortfolioTypeID, Contract)

      Return Contract

    End Function

    ''' <summary>
    ''' Resets the contract id to portfolio mapping for the current investor of the logged in user.
    ''' Call this when portfolios are added.
    ''' </summary>
    Public Shared Sub ResetContractMapping()
      Dim Identity = Security.ETWebSecurity.CurrentIdentity
      Identity.ContractIdMapping = Nothing
    End Sub

    Public Shared Sub CreateContractMapping(Identity As Security.ETIdentity)

      Dim Mapping = New Dictionary(Of Integer, ContractSummary)

      Dim Contracts = Get_ContractSummaryList.GetContractSummaries(Identity.InvestorIDNo).OrderByDescending(Function(c) c.commencement_date)
      For Each Contract In Contracts
        Dim PortfolioType = GlobalAPI.GetPortfolioTypeIdFromProductName(Contract.product)
        If PortfolioType <> -1 AndAlso Not Mapping.ContainsKey(PortfolioType) Then
          Mapping.Add(PortfolioType, Contract)
        End If
      Next

      Identity.ContractIdMapping = Mapping

    End Sub

    Public Shared Function GetContract(contractSummary As ContractSummary) As Get_Contract

      Return Get_Contract.GetContract(contractSummary)

    End Function

    Public Shared Function CheckContract(Investor As ITauInvestor, Portfolio As ITauPortfolio, AutoAdd As Boolean, Optional ByRef WasAdded As Boolean = False,
                                               Optional ByRef contractSummary As ContractSummary = Nothing) As Boolean

      'In the case where we have previously determined that a contract exists, we need to set AutoAdd to false to minimise the chances of creating duplicate contract should a network error occur.
      If Portfolio.ContractCreatedDate IsNot Nothing Then
        AutoAdd = False
      End If

      Try
        If contractSummary Is Nothing Then contractSummary = GetContractSummary(Investor.IDNo, Portfolio.PortfolioTypeID)

        If contractSummary Is Nothing Then
          If AutoAdd Then
            'create it
            Dim PersonOID = Person.GetPersonOID(Investor.IDNo)
            If String.IsNullOrEmpty(PersonOID) Then
              'create person if they don't exist on Global API
              Person.PostPerson(Investor, Portfolio)
            Else
              'create the contract
              PostContract(Investor.IDNo, Portfolio.PortfolioTypeID)
            End If
            'check again if the contractSummary has been created
            System.Threading.Thread.Sleep(1000)
            contractSummary = GetContractSummary(Investor.IDNo, Portfolio.PortfolioTypeID)

            If contractSummary IsNot Nothing Then
              PostFundRaisingStrategy(contractSummary.number)
              ' Set this to true if the contractSummary did not exist and we added it.
              WasAdded = True
              Investors.Portfolio.MarkPortfolioContractCreated(Portfolio.PortfolioID)

              Return True
            End If
          End If
        Else
          Return True
        End If

        Return False
      Catch ex As BrokerConnectionException
        Web.WebError.LogError(Nothing, Nothing, ex.StackTrace, $"Error checking contract for InvestorID: {Investor.InvestorID}, for portfolioID: {Portfolio.PortfolioID}.", ex.Message)
        Throw ex
      End Try
    End Function

    Shared Function GetContractBalances(ROInstrumentList As Maintenance.ROInstrumentList, contract_oid As String) As PortfolioBalance

      Dim obj1 As AggregatePortfolioValueAvailableModel = AggregatePortfolioValueAvailableModel.GetAggregatePortfolioValueAvailableModel(contract_oid)

      Dim pb As New PortfolioBalance With {.CashAvailable = obj1.cash_value.total.number,
                                           .AvailableBalance = obj1.total.number, .ValuationDate = Convert.ToDateTime(obj1.valuation_date)}
      For Each portfolio_values In obj1.portfolio_values.elements
        If portfolio_values.portfolio_name = "Instruments" Then
          For Each unit_values In portfolio_values.unit_values.elements
            Dim ib = New PortfolioBalance.InstrumentBalance
            With ib
              .Instrument = unit_values.instrument.name
              .InstrumentCode = unit_values.instrument.code
              .UnitsAvailable = unit_values.units.number
              .Price = unit_values.price.number
              .ValueAvailable = unit_values.value.number
              .PriceDate = Convert.ToDateTime(unit_values.price_date)
            End With
            pb.Instruments.Add(ib)
          Next
        Else
          Dim ib = New PortfolioBalance.InstrumentBalance
          Dim modelPortfolioROInstrument = ROInstrumentList.GetItemByInstrumentName(portfolio_values.portfolio_name)

          ib.Instrument = portfolio_values.portfolio_name
          ib.IsModelPortfolio = True

          If modelPortfolioROInstrument IsNot Nothing Then
            ib.InstrumentCode = modelPortfolioROInstrument.InstrumentCode
          Else
            Singular.Web.WebError.LogError(New Exception($"Portfolio balance instrument with name {portfolio_values.portfolio_name} not found"))
          End If

          ib.ValueAvailable = portfolio_values.value.number

          If portfolio_values.unit_values.elements.Count > 0 Then
            ib.PriceDate = portfolio_values.unit_values.elements(0).price_date
          End If

          pb.Instruments.Add(ib)
        End If
      Next

      Dim result = GlobalAPI.GetResponseStreamResult(String.Format("/rest/contracts/urn:tau:persistent:{0}:0/portfolio/total/?cash=Yes&date={1}", contract_oid, Now.ToString("yyyy-MM-dd")), HttpWebRequestType.GET)
      Dim obj = System.Web.Helpers.Json.Decode(result)
      pb.TotalBalance = obj.total.number
      If obj.cash_value.cash_values.elements.length > 0 Then
        Dim cash = CType(obj.cash_value.cash_values.elements, System.Web.Helpers.DynamicJsonArray).Where(Function(f) f.type = "Not Available").FirstOrDefault
        If cash IsNot Nothing Then pb.CashReserved += cash.amount.number
      End If

      For Each portfolio_values In obj.portfolio_values.elements
        If portfolio_values.portfolio_name = "Instruments" Then
          For Each unit_values In portfolio_values.unit_values.elements
            If unit_values.instrument.type = "Share Cash" Then
              Dim ShareCashBalance = New PortfolioBalance.InstrumentBalance()

              For Each unit_values_ShareCash In unit_values.unit_values.elements
                Select Case unit_values_ShareCash.type
                  Case "Available"
                    pb.CashAvailable += unit_values_ShareCash.value.number
                  Case "In Transit"
                    pb.CashReserved += unit_values_ShareCash.value.number
                End Select
              Next

              With ShareCashBalance
                .InstrumentCode = unit_values.instrument.code
                .Instrument = unit_values.instrument.name
                .IsCashInstrument = True
                .ValueAvailable = pb.CashAvailable
              End With

              pb.Instruments.Add(ShareCashBalance)

            Else
              Dim ib = pb.Instruments.Where(Function(f) f.InstrumentCode = unit_values.instrument.code).FirstOrDefault
              If ib Is Nothing Then Continue For
              With ib
                .UnitsTotal = unit_values.units_total.number
                .ValueTotal = unit_values.value_total.number
                If unit_values.accrued IsNot Nothing Then .ValueAccrued = unit_values.accrued.number
                .ValueReserved = unit_values.units_in_transit.number
                .UnitsReserved = unit_values.value_in_transit.number
              End With
            End If
          Next
        Else
          Dim ib = pb.Instruments.Where(Function(f) f.Instrument = portfolio_values.portfolio_name).FirstOrDefault
          For Each unit_values In portfolio_values.unit_values.elements
            If unit_values.instrument.type <> "Share Cash" Then
              If ib Is Nothing Then Continue For
              With ib
                .UnitsTotal += unit_values.units_total.number
                .ValueTotal += unit_values.value_total.number
                If unit_values.accrued IsNot Nothing Then .ValueAccrued += unit_values.accrued.number
                .ValueReserved += unit_values.units_in_transit.number
                .UnitsReserved += unit_values.value_in_transit.number
              End With
            End If
          Next
        End If

      Next

      Return pb

    End Function

    Public Shared Function GetContributions(ContractNumber As String)

      Dim errorMessage = String.Empty
      Dim result As String = GlobalAPI.GetResponseStreamResult($"/rest/contracts/urn:tau:natural:contract:{ContractNumber}/contributions", HttpWebRequestType.GET, errorMessage)
      Dim totalNetContributions As Decimal = 0.00
      Dim currentTaxYearContributions As Decimal = 0.00
      Dim currentTaxYear = DateHelper.GetTaxYear(Date.Now)

      If String.IsNullOrEmpty(errorMessage) AndAlso Not String.IsNullOrEmpty(result) Then
        Dim contributions = (From e In CType(Web.Helpers.Json.Decode(result).elements, Web.Helpers.DynamicJsonArray)
                             Where {
                               CommonData.Structures.TaxYearContributionState.Done,
                               CommonData.Structures.TaxYearContributionState.Busy,
                               CommonData.Structures.TaxYearContributionState.AwaitingCashConfirmation
                              }.Contains(e.state)
                             Select amount = e.amount.number, taxYear = Integer.Parse(e.tax_year.text))

        totalNetContributions = contributions.Sum(Function(c) c.amount)
        currentTaxYearContributions = contributions.Where(Function(c) c.taxYear = currentTaxYear).Sum(Function(c) c.amount)
      End If

      Return New Tuple(Of Decimal, Decimal)(totalNetContributions, currentTaxYearContributions)

    End Function

    Public Shared Function GetValueHistory(criteria As GraphDataCriteria, contract_oid As String) As PortfolioHistory.PortfolioHistory

      Dim FromDate = Today.AddMonths(-6)

      Dim result = GlobalAPI.GetResponseStreamResult(
        $"/rest/contracts/urn:tau:persistent:{contract_oid}:0/portfolio/total/?cash=No&frequency={criteria.Frequency}&date={criteria.FromDate:yyyy-MM-dd}&stop_date={criteria.ToDate:yyyy-MM-dd}", HttpWebRequestType.GET)

      Return JsonConvert.DeserializeObject(Of PortfolioHistory.PortfolioHistory)(result, New JsonSerializerSettings() With {.ContractResolver = New CamelCasePropertyNamesContractResolver()})

    End Function

    Shared Function GetContractOptions(contract_oid As String) As String

      Dim link = String.Format("/rest/instructions/lump_sum_contributions/options?contract_id=urn:tau:persistent:{0}:0", contract_oid)
      Dim result As String = GlobalAPI.GetResponseStreamResult(link, HttpWebRequestType.GET)
      Return result

    End Function

    <Serializable>
    Public Class PortfolioBalance

      Public Property CashAvailable As Decimal = 0 'Share cash balance from dividends and left over bits from trades
      Public Property CashReserved As Decimal = 0 'Share cash balance from dividends and left over bits from trades
      'Public Property TotalBalance As Decimal = 0
      Public Property AvailableBalance As Decimal = 0 'Value of ETFs to switch or sell (take cash)
      Public Property TotalBalance As Decimal = 0 'Value of ETFs to switch or sell (take cash)
      Public Property Instruments As New List(Of InstrumentBalance)
      Public Property ValuationDate As Date
      Public Property PendingBalance As Decimal = 0
      Public Property IRR As Decimal = 0
      Public Property NetContributions As Decimal = 0
      Public Property Dividends As Decimal = 0
      Public Property CurrentTaxYearContributions As Decimal = 0

      <Serializable>
      Public Class InstrumentBalance

        Public Property Instrument As String = ""
        Public Property InstrumentCode As String = ""
        Public Property Price As Decimal = 0
        Public Property UnitsAvailable As Decimal = 0
        Public Property UnitsTotal As Decimal = 0
        Public Property UnitsReserved As Decimal = 0
        Public Property ValueTotal As Decimal = 0
        Public Property ValueReserved As Decimal = 0
        Public Property ValueAvailable As Decimal = 0
        Public Property ValueAccrued As Decimal = 0
        Public Property PriceDate As Date
        Public Property UnitsPending As Decimal = 0
        Public Property ValuePending As Decimal = 0
        Public Property IsCashInstrument As Boolean = False
        Public Property IsTradeable As Boolean = True
        Public Property IsModelPortfolio As Boolean = False
        Public Property HasGraphDataAvailable As Boolean = True
      End Class

    End Class

    Public Shared Function GetContractXIRR(Contract As ContractSummary, EndDate As DateTime) As Get_Contract_XIRR

      Dim link1 = "/rest/contracts/urn:tau:natural:contract:{0}/xirr/?start_date={1}&end_date={2}"
      Dim link = String.Format(link1, Contract.number, Contract.commencement_date.ToString("yyyy-MM-dd"), EndDate.ToString("yyyy-MM-dd"))
      Dim result As String = GlobalAPI.GetResponseStreamResult(link, HttpWebRequestType.GET)
      If String.IsNullOrEmpty(result) Then Return Nothing
      Try
        Dim obj = System.Web.Helpers.Json.Decode(Of Get_Contract_XIRR)(result)
        Return obj
      Catch ex As Exception
        'try decode the result, if unable to decode then just return nothing
        Return Nothing
      End Try

    End Function

#Region " Post Data Model "

    Public Class Post_Contract
      Inherits Base.GlobalAPIModelBase

      Public Sub New(commencement_date As Date, agency_name As String, ifa_name As String, investor_oid As String, fee_split_name As String, fee_structure_name As String, product_name As String, brand_name As String)

        Me.agency = New c_agency(agency_name)
        Me.commencement_date = commencement_date.ToString("yyyy-MM-dd")
        Me.ifa = New c_ifa(ifa_name)
        Me.investor = New c_investor(investor_oid)
        Me.fee_split = New c_fee_split(fee_split_name)
        Me.fee_structure_name = New c_fee_structure_name(fee_structure_name)
        Me.product = New c_product(product_name)
        Me.brand = New c_brand(brand_name)

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.contract.Contract+json"
      Public Property agency As c_agency
      Public Property commencement_date As String
      Public Property ifa As c_ifa
      Public Property investor As c_investor
      Public Property fee_split As c_fee_split
      Public Property fee_structure_name As c_fee_structure_name
      Public Property product As c_product
      Public Property brand As c_brand

      Public Overrides Function GetMethod() As String
        Return "/rest/contracts"
      End Function

    End Class

    Public Class c_agency
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(agency_name As String)
        MyBase.New("agency", agency_name)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_ifa
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(ifa_name As String)
        MyBase.New("ifa", ifa_name)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_investor
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(investor_oid As String)
        MyBase.New(investor_oid)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_fee_split
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(fee_split_name As String)
        MyBase.New("fee_split", fee_split_name)
        'MyBase.New(fee_split_name)
        'Me.id = "urn:tau:natural:fee_split:" + fee_split_name
        'MyBase.New(fee_split_name)
        'Me.id = String.Format("urn:tau:persistent:{0}:0", fee_split_name)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_fee_structure_name
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(fee_structure_name As String)
        MyBase.New("fee_structure_name", fee_structure_name)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_product
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(product_name As String)
        MyBase.New("product", product_name)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_brand
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(brand As String)
        MyBase.New("brand", brand)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

#End Region

#Region " Get Data Model "

    Public Class ContractStatus
      Public Const Done = "Done"
    End Class

    Public Class Get_Contract

      Public Property number As String
      Public Property id As String
      Public Property product_name As String
      Public Property status As String
      Public Property commencement_date As DateTime
      Public Property links As New Dictionary(Of String, String)

      Private Sub New(number As String, id As String, product_name As String, commencement_date As DateTime, status As String, links As System.Web.Helpers.DynamicJsonArray)
        Me.number = number
        Me.id = id
        Me.product_name = product_name
        Me.status = status
        Me.commencement_date = commencement_date
        For Each o As Object In links
          Me.links.Add(o.rel, o.href)
        Next
      End Sub

      Public Shared Function GetContract(contractSummary As ContractSummary) As Get_Contract

        Try
          Dim link = contractSummary.links.Where(Function(f) f.Key = "self").FirstOrDefault.Value
          Dim [error] As String = ""

          If Not String.IsNullOrEmpty(link) Then
            Dim result As String = GlobalAPI.GetResponseStreamResult(link, HttpWebRequestType.GET, [error])
            If String.IsNullOrEmpty([error]) AndAlso Not String.IsNullOrEmpty(result) Then
              Dim e = System.Web.Helpers.Json.Decode(result)
              Return New Get_Contract(e.number, e.id.split(":")(3), e.product_name, Singular.Dates.Parse(e.commencement_date, "yyyy-MM-dd"), e.status, e.links)
            End If
          End If

          Return Nothing
        Catch ex As Exception
          Web.WebError.LogError(ex)
          Return Nothing
        End Try

      End Function

    End Class

    Public Class ContractSummary

      Public Property number As String
      Public Property id As String
      Public Property product As String
      Public Property commencement_date As DateTime
      Public Property links As New Dictionary(Of String, String)

      Private _status As String = ""
      Public Function status() As String

        If String.IsNullOrEmpty(_status) Then
          Dim contract = Get_Contract.GetContract(Me)
          If contract Is Nothing Then
            _status = "Done"
          Else
            _status = contract.status
          End If
        End If
        Return _status

      End Function

      Public Sub New(number As String, id As String, product As String, commencement_date As DateTime, links As System.Web.Helpers.DynamicJsonArray)
        Me.number = number
        Me.id = id
        Me.product = product
        Me.commencement_date = commencement_date
        For Each o As Object In links
          Me.links.Add(o.rel, o.href)
        Next
      End Sub

    End Class

    Public Class Get_ContractSummaryList
      Inherits List(Of ContractSummary)

      Public Shared Function GetContractSummaries(IDNo As String) As Get_ContractSummaryList

        Dim list = New Get_ContractSummaryList
        Dim contractsLink As String = Person.GetRoles_Link(IDNo, "contracts")
        Dim [error] As String = ""
        If Not String.IsNullOrEmpty(contractsLink) Then
          Dim result As String = GlobalAPI.GetResponseStreamResult(contractsLink, HttpWebRequestType.GET, [error])
          If String.IsNullOrEmpty([error]) AndAlso Not String.IsNullOrEmpty(result) Then
            list.AddRange((From e In CType(System.Web.Helpers.Json.Decode(result).elements, System.Web.Helpers.DynamicJsonArray)
                           Select New ContractSummary(e.number, e.id.split(":")(3), e.product, Singular.Dates.Parse(e.commencement_date, "yyyy-MM-dd"), e.links)
                           ).Where(Function(c) c.status() <> ContractStatus.Done))
          End If
        End If
        Return list

      End Function

    End Class

    Public Class Get_Contract_XIRR
      Public Property media_type As String
      Public Property result_is_error As Boolean
      Public Property error_message As String
      Public Property annualised_xirr As AnnualisedXirr
      Public Property deannualised_xirr As AnnualisedXirr
    End Class

    Public Class AnnualisedXirr
      Public Property media_type As String
      Public Property number As String
      Public Property unit As Unit
    End Class

    Public Class Unit
      Public Property media_type As String
      Public Property code As String
      Public Property display_format As String
      Public Property decimal_places As Integer
    End Class

#End Region

  End Class

End Namespace