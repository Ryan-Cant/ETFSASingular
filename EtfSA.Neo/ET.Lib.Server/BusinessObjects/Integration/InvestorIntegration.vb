Imports System.Math
Imports System.Web
Imports ET.Api.Models
Imports ET.Api.Models.Instruments
Imports ET.Api.Models.Investors
Imports ET.Api.Models.TradeRequests
Imports ET.Lib.API
Imports ET.Lib.API.GlobalAPI.Contract
Imports ET.[Lib].API.GlobalAPI.Models
Imports ET.Lib.API.GlobalAPI.Models.AggregatePortfolio
Imports ET.Lib.CommonData.Enums
Imports ET.Lib.Investors
Imports ET.Lib.Maintenance
Imports ET.Lib.RequestModels
Imports ET.[Lib].Security
Imports ET.Lib.Trades
Imports Singular.Documents

Namespace Integration

  Public Class InvestorIntegration

#Region " Methods "

#Region " This Is Me "

    Public Shared Function VerifyFicaDocument(Investor As ET.Lib.Investors.Investor, Document As Singular.Documents.Document, DocumentTypeID As Integer) As Object

      Dim TimResponse As Object = Nothing

      ETWebSecurity.CurrentIdentity().AssertLoggedInUserIsAuthorisedPerson(Investor.InvestorID)

      If Not IsNothing(Investor) Then

        ' Check if we already have a Tim_ID.
        If Singular.Misc.IsNullNothingOrEmpty(Investor.tim_id) Then

          ' If Not then check if the Investor already exists at TIM and store the Tim_ID.
          Dim check = ThisIsMeAPI.IDCheck(Investor.IDNo)
          If Not IsNothing(check) AndAlso Not String.IsNullOrEmpty(check.response.tim_id) Then
            ' Save TimID to investor
            Investor.tim_id = check.response.tim_id
            Investor = Investor.SaveDirectly
          Else
            ' If they dont exist then cerate them and save the Tim_ID to the investor.
            Dim ir As ThisIsMeAPI.InviteResponse = ThisIsMeAPI.Invite(Investor.FirstName, Investor.Surname, Investor.EmailAddress, Investor.Gender, Investor.Title,
                                                                              ThisIsMeAPI.CallbackURL, "", "", "")
            Investor.tim_id = ir.response.tim_id
            Investor = Investor.SaveDirectly
          End If


        End If

        If Not Singular.Misc.IsNullNothingOrEmpty(Investor.tim_id) Then
          ' Prepare the Document in the Required TIM format.
          Dim tim_file As ThisIsMeAPI.ThisIsMeFile = Nothing


          ' Once we have a tim_id then submit the document to TIM for verification based on its type.
          If DocumentTypeID = 1 Then
            If Document IsNot Nothing Then
              tim_file = New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.identity, Document.Document, Document.DocumentName)
            End If
            ' ID
            TimResponse = ThisIsMeAPI.AppendIdentityModule(Investor.tim_id, Investor.EmailAddress, Investor.IDNo, tim_file)
          ElseIf DocumentTypeID = 2 Then
            If Document IsNot Nothing Then
              tim_file = New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.address, Document.Document, Document.DocumentName)
            End If
            ' POR
            Dim Province = Maintenance.ROProvinceList.GetROProvinceList().GetItem(Investor.ProvinceID).ProvinceName
            TimResponse = ThisIsMeAPI.AppendAddressModule(Investor.tim_id, Investor.EmailAddress, Investor.PostalCode, Investor.AddressLine1, Investor.AddressLine2, Investor.Suburb, Investor.City, Province, "South Africa", tim_file)
          ElseIf DocumentTypeID = 5 Then
            If Document IsNot Nothing Then
              tim_file = New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.tax, Document.Document, Document.DocumentName)
            End If

            TimResponse = ThisIsMeAPI.AppendTaxModule(Investor.tim_id, Investor.EmailAddress, Investor.TaxNumber, tim_file)
          End If
        End If
      End If

      Return TimResponse

    End Function



#End Region

#Region " FICA "
    'TODO: Delete this, should be replaced with This is me API Function
    Private Shared Function ThisIsMe_VerifyFICA(IDNo As String, FirstName As String, Surname As String, EmailAddress As String, gender As String, title As String,
                                                CellNo As String,
                                                PostalCode As String, AddressLine1 As String, AddressLine2 As String, Suburb As String, City As String, Province As String, Country As String,
                                                account_type As String, bank_name As String, branch_code As String, account_number As String,
                                                FICADocs As Investors.InvestorDocumentList,
                                                ByRef ErrorLog As String) As ThisIsMeAPI.InviteResponse
      'InvestorIntegration details as well

      Dim ir As New ThisIsMeAPI.InviteResponse

      'Verify the ID number
      Dim IDCheck = ThisIsMeAPI.IDCheck(IDNo)
      If IDCheck.status = ThisIsMeAPI.RESPONSE_STATUS.ERROR Then
        ir.error = String.Format("Error validating the ID number: {0}", IDCheck.error)
        Return ir
      ElseIf IDCheck.response.vital_status <> ThisIsMeAPI.VITAL_STATUS.ALIVE Then
        'Verify this is not a deceased person's ID number
        ir.error = String.Format("ID number does not belong to a person of status 'ALIVE'")
        Return ir
      End If

      Dim TIMFiles As New List(Of ThisIsMeAPI.ThisIsMeFile)
      With TIMFiles
        For Each Doc In FICADocs
          Dim Document = Singular.Documents.Document.GetDocument(Doc.DocumentID)
          Select Case Doc.DocumentTypeID
            Case Enums.DocumentType.Identity
              .Add(New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.identity, Document.Document, Document.DocumentName))
            Case Enums.DocumentType.ProofOfAddress
              .Add(New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.address, Document.Document, Document.DocumentName))
            Case Enums.DocumentType.BankStatement
              .Add(New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.bank_account, Document.Document, Document.DocumentName))
          End Select

        Next
      End With

      ir = ThisIsMeAPI.Invite(IDNo, FirstName, Surname, EmailAddress, gender, title,
                                          CellNo,
                                          PostalCode, AddressLine1, AddressLine2, Suburb, City, Province, Country,
                                          account_type, bank_name, branch_code, account_number,
                                          TIMFiles, API.ThisIsMeAPI.CallbackURL, "", "", ErrorLog)

      Return ir

    End Function

    Public Shared Function SubmitFICAVerification(Investor As Investors.Investor, DocumentTypeID As Integer, Optional ByRef ErrorLog As String = "") As Boolean

      If IsNothing(Investor) Then
        Return False
      End If

      If Investor.InvestorStatusID >= CommonData.Enums.InvestorStatus.AllMandatesSigned Then
        'OrElse Investor.InvestorStatusID = CommonData.Enums.InvestorStatus.FICAFailed Then
        ErrorLog &= vbCrLf & "Correct status to submit"
        Try

          Dim InvDocs = Investors.InvestorDocumentList.GetInvestorDocumentList(Investor.InvestorID).Where(Function(c) c.DocumentTypeID = DocumentTypeID).FirstOrDefault

          'Get bank details and drop down items if available
          ' Dim InvestorBankDetail As New Investors.InvestorBankDetail
          Dim Province = ""

          ', BankAccountType = "", BankName = "", BranchCode = "", AccountNo = ""

          Dim TIMResponseError As Boolean = False

          If DocumentTypeID = Enums.DocumentType.Identity Then
            'ThisIsMeAPI.AppendIdentityModule()
          ElseIf DocumentTypeID = Enums.DocumentType.ProofOfAddress Then
            'ThisIsMeAPI.AppendAddressModule()
          Else
            Return False
          End If

          ErrorLog &= vbCrLf & "After ThisIsMe_VerifyFICA Call"

          Singular.Web.WebError.LogError("SubmitFICAVerification", "", "", "No Error Thrown", ErrorLog)
          Return Not TIMResponseError

        Catch ex As Exception
          Singular.Web.WebError.LogError(ex, "SubmitFICAVerification", ErrorLog)
          Throw ex
        End Try
      Else
        ErrorLog &= vbCrLf & "Incorrect status to submit"
      End If
      If ErrorLog <> "" Then
        Singular.Web.WebError.LogError("SubmitFICAVerification", "", "", "Error while submitting FICA", ErrorLog)
      End If

      Return False

    End Function

    Shared Sub CheckVerificationStatus(investor As Investors.Investor)

      API.ThisIsMeAPI.VerificationStatus(investor.tim_id)

    End Sub

#End Region

#Region " Trades "

    Public Shared Function CreateRecurringTradeRequest(PortfolioTypeID As Integer, DebitOrderDay As Integer, SelectedInstruments As List(Of InstrumentDetail), SourceOfFundsID As Integer?, SourceOfFundsAdditionalInfo As String, InvestorID As Integer) As Trades.RecurringTradeRequest
      Try

        CheckInstrumentsTradeable(SelectedInstruments)

        If (SelectedInstruments.Any(Function(c) c.Amount > Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).MaximumTradeValue)) Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, $"The entered amount is above the R{Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).MaximumTradeValue} limit.")
        End If

        If DebitOrderDay = 0 Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, "The debit order day is required.")
        End If

        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID, InvestorID)

        If Portfolio IsNot Nothing Then

          ' First Find Unsent Recurring Trade Requests
          Dim rtrl = Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(Portfolio.PortfolioID)
          Dim rtr As Trades.RecurringTradeRequest

          If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then

            'Since we dont have any unsent, check for active.. 
            rtrl = Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Portfolio.PortfolioID, True)

            ' Check that there is only one record returned. Otherwise we have a problem.
            If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
              ' No active RTR on the hub's database.
              ' Now we must check if there is an active RTR at Tau and if there is, create a cancelled record on the hub's database.
              ' The GlobalScheduleProgram will submit the cancellation to Tau which will then allow the new RTR to be submitted to Tau successfully.

              Dim ContractSummary As ContractSummary = Nothing

              ContractSummary = ET.Lib.API.GlobalAPI.Contract.GetInvestorContractSummary(InvestorID, Portfolio.PortfolioTypeID)
              rtr = Trades.RecurringTradeRequest.NewRecurringTradeRequest

              If ContractSummary IsNot Nothing Then
                Dim activeContribution = Contribution.GetActiveContribution(ContractSummary.number)

                If activeContribution IsNot Nothing Then
                  With rtrl.AddNew()
                    .InvestorID = Portfolio.InvestorID
                    .DebitOrderDay = Integer.Parse(activeContribution.contribution_day)
                    .PortfolioID = Portfolio.PortfolioID
                    .SourceOfFundsAdditionalInfo = String.Empty
                    .EndDate = Now
                    .SubmittedDateTime = Now
                  End With

                  For Each element In activeContribution.investable_choice.investable_selections.elements
                    Dim Instrument = Contribution.GetInstrument(element.investable.text)

                    With rtrl(0).RecurringTradeRequestDetailList.AddNew()
                      .Amount = Decimal.Parse(activeContribution.next_collection_amount.number) * (element.percentage_allocation.number / 100)
                      .InstrumentID = Instrument.InstrumentID
                      .InstrumentName = Instrument.InstrumentName
                    End With
                  Next

                  rtrl.Save()
                End If
              End If
            Else
              ' Active Submitted Request found: Terminate existing and create new.
              rtrl(0).EndDate = Now
              rtrl.TrySave()

              rtr = rtrl(0)
              rtr.MarkAsNew()
              rtr.RecurringTradeRequestDetailList.MarkAllNew()
              rtr.SubmittedDateTime = Nothing
            End If
          Else
            ' Unsubmitted Recurring Trade Request Found.
            rtr = rtrl(0)
          End If

          With rtr

            .EndDate = Nothing
            .StartDate = Nothing
            .InvestorID = Portfolio.InvestorID
            .PortfolioID = Portfolio.PortfolioID
            .DebitOrderDay = DebitOrderDay
            .DebitOrderFrequencyID = CommonData.Enums.DebitOrderFrequency.Monthly
            .SourceOfFundsID = Misc.ZeroNothing(SourceOfFundsID)
            .SourceOfFundsAdditionalInfo = SourceOfFundsAdditionalInfo

            ' Create / Update Purchase Trade Request
            For Each i In SelectedInstruments
              If i.InstrumentID <> 0 Then
                Dim ExistingDetail = rtr.RecurringTradeRequestDetailList.FirstOrDefault(Function(c) c.InstrumentID = i.InstrumentID)

                If ExistingDetail IsNot Nothing Then
                  ' Update
                  ExistingDetail.Amount = Abs(i.Amount)
                Else
                  ' Add new
                  Dim NewDetail = rtr.RecurringTradeRequestDetailList.AddNew()
                  NewDetail.InstrumentID = i.InstrumentID
                  NewDetail.Amount = Abs(i.Amount)
                End If
              End If
            Next
          End With

          Return rtr
        Else
          Return Nothing
        End If
      Catch ex As Exception
        Throw ex
      End Try


    End Function

    Public Shared Function GetDebitOrdertList(ContractNumber As String) As IEnumerable
      Dim ErrorMessage = String.Empty
      Dim Result As String = String.Empty
      Dim DebitOrderList = New List(Of Object)

      Result = GlobalAPI.GlobalAPI.GetResponseStreamResult($"/rest/contracts/urn:tau:natural:contract:{ContractNumber}/recurring_contributions", HttpWebRequestType.GET, ErrorMessage)

      If String.IsNullOrEmpty(ErrorMessage) AndAlso Not String.IsNullOrEmpty(Result) Then
        Dim data = (From e In CType(Web.Helpers.Json.Decode(Result).elements, Web.Helpers.DynamicJsonArray)
                    Select SelfLink = e.links(0).href,
                                      StartDate = e.start_date,
                                      Amount = CType(Misc.IsNull(e.next_collection_amount?.number, e.initial_contribution.number), Decimal),
                                      ContractNo = ContractNumber
                                  ).ToList()
        DebitOrderList.AddRange(data)
      End If

      Result = GlobalAPI.GlobalAPI.GetResponseStreamResult($"/rest/contracts/urn:tau:natural:contract:{ContractNumber}/lump_sum_contributions", HttpWebRequestType.GET, ErrorMessage)
      If String.IsNullOrEmpty(ErrorMessage) AndAlso Not String.IsNullOrEmpty(Result) Then
        Dim data = (From e In CType(Web.Helpers.Json.Decode(Result).elements, Web.Helpers.DynamicJsonArray)
                    Where e.method_of_payment.text = "Direct Debit" AndAlso e.started = True
                    Select SelfLink = e.links(0).href,
                                      StartDate = e.contribution_date,
                                      Amount = CType(e.lump_sum_amount.number, Decimal),
                                      ContractNo = ContractNumber
                                  ).ToList()
        DebitOrderList.AddRange(data)
      End If
      Return DebitOrderList

      Return Nothing

    End Function

    Public Shared Function DownloadDebitOrderTradeMandate(SelfLink As String, IDNo As String) As DataSet
      Dim Dataset = New DataSet()
      Dim ErrorMessage As String = ""

      Dim Result As String = GlobalAPI.GlobalAPI.GetResponseStreamResult(SelfLink, HttpWebRequestType.GET, ErrorMessage)

      If String.IsNullOrEmpty(ErrorMessage) AndAlso Not String.IsNullOrEmpty(Result) Then
        With Dataset
          .Tables.Add(New DataTable("InvestorDetails"))
          .Tables.Add(New DataTable("DebitOrders"))

          With .Tables("InvestorDetails")
            .NewRow()
            .Columns.Add("InvestorFullName", GetType(String))
            .Columns.Add("Address", GetType(String))
            .Columns.Add("Bank Details", GetType(String))
          End With

          With .Tables("DebitOrders")
            .Columns.Add("DebitOrderDate", GetType(Date))
            .Columns.Add("CollectionFrequency", GetType(String))
            .Columns.Add("Amount", GetType(Decimal))
            .Columns.Add("Instrument", GetType(String))
            .Columns.Add("OTPTimestamp", GetType(Date))
          End With
        End With

        Dim LocalIDNo = IDNo

        If LocalIDNo = "" Then
          Throw New ArgumentNullException("ID number not provided")
        End If

        Dim InvestorData = GlobalAPI.Person.GetInvestorNameAndAddress(LocalIDNo)
        Dim Row = Dataset.Tables("InvestorDetails").NewRow

        Row("InvestorFullName") = InvestorData.InvestorName
        Row("Address") = InvestorData.Address

        If SelfLink.Contains("lump_sum_contributions") Then
          ' Once-Off debits
          Dim OnceOffDebitOrder = System.Web.Helpers.Json.Decode(Result)
          Row("Bank Details") = OnceOffDebitOrder.bank_account.text

          For Each detail In OnceOffDebitOrder.investable_choice.investable_selections.elements
            Dim OnceOffDebitOrderRow = Dataset.Tables("DebitOrders").NewRow

            OnceOffDebitOrderRow("DebitOrderDate") = OnceOffDebitOrder.contribution_date
            OnceOffDebitOrderRow("CollectionFrequency") = "Once-off"
            OnceOffDebitOrderRow("Amount") = OnceOffDebitOrder.lump_sum_amount.number * (detail.percentage_allocation.number / 100.0)
            OnceOffDebitOrderRow("Instrument") = detail.investable.text
            OnceOffDebitOrderRow("OTPTimestamp") = OnceOffDebitOrder.creation_timestamp
            Dataset.Tables("DebitOrders").Rows.Add(OnceOffDebitOrderRow)
          Next
        Else
          ' Recurring debits
          Dim RecurringDebitOrder = System.Web.Helpers.Json.Decode(Result).elements(0)
          Dim RecurringDebitOrderRow = Dataset.Tables("DebitOrders").NewRow

          Row("Bank Details") = RecurringDebitOrder.bank_account.text
          RecurringDebitOrderRow("DebitOrderDate") = RecurringDebitOrder.start_date
          RecurringDebitOrderRow("CollectionFrequency") = RecurringDebitOrder.frequency.text
          RecurringDebitOrderRow("Amount") = RecurringDebitOrder.initial_contribution.number
          RecurringDebitOrderRow("Instrument") = RecurringDebitOrder.investable_choice.investable_selections.elements(0).investable.text

          Dataset.Tables("DebitOrders").Rows.Add(RecurringDebitOrderRow)
        End If

        Dataset.Tables("InvestorDetails").Rows.Add(Row)

      End If

      Return Dataset

    End Function

    Public Shared Function GetTAUBankAccount(BankAccountJSON As Object) As Object
      Dim BankAccountResult As String = GlobalAPI.GlobalAPI.GetResponseStreamResult(BankAccountJSON.links(0).href, HttpWebRequestType.GET)

      If Not Misc.IsNullNothingOrEmpty(BankAccountResult) Then
        Dim BankAccountDetails = Web.Helpers.Json.Decode(BankAccountResult)

        Return New With {
          .AccountNumber = BankAccountDetails.account_number,
          .BankName = BankAccountDetails.bank.text,
          .BranchCode = BankAccountDetails.branch.text
        }
      End If

      Return Nothing
    End Function

    Public Shared Function CancelRecurringTradeRequest(PortfolioTypeID As Integer, InstrumentID As Integer, InvestorID As Integer) As Trades.RecurringTradeRequest
      Try

        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID, InvestorID)

        If Portfolio IsNot Nothing Then
          ' First Create/find Existing Recurring Trade Requests
          Dim rtrl = Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(Portfolio.PortfolioID)
          Dim rtr As Trades.RecurringTradeRequest

          If Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
            rtrl = Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Portfolio.PortfolioID, True)
            ' Check that there is only one record returned. Otherwise we have a problem.
            If Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
              ' fetch the recurring trade request from TAU.
              ' Create a cancelled recurring trade request in the hub, then create a new recurring trade request 

              Dim Identity = ETWebSecurity.CurrentIdentity()
              Dim ContractSummary As ContractSummary = Nothing

              'Identity.ContractIdMapping.TryGetValue(Portfolio.PortfolioTypeID, ContractSummary)
              ContractSummary = ET.Lib.API.GlobalAPI.Contract.GetInvestorContractSummary(InvestorID, Portfolio.PortfolioTypeID)
              Dim activeContribution = Contribution.GetActiveContribution(ContractSummary.number)

              If activeContribution IsNot Nothing Then
                With rtrl.AddNew()
                  .DebitOrderDay = Integer.Parse(activeContribution.contribution_day)
                  .PortfolioID = Portfolio.PortfolioID
                  .SourceOfFundsAdditionalInfo = String.Empty
                  .EndDate = Now
                  .SubmittedDateTime = Now
                End With

                For Each element In activeContribution.investable_choice.investable_selections.elements
                  Dim Instrument = Contribution.GetInstrument(element.investable.text)

                  With rtrl(0).RecurringTradeRequestDetailList.AddNew()
                    .Amount = Decimal.Parse(activeContribution.next_collection_amount.number) * (element.percentage_allocation.number / 100)
                    .InstrumentID = Instrument.InstrumentID
                    .InstrumentName = Instrument.InstrumentName
                  End With
                Next

                rtrl.Save()
                rtr = Trades.RecurringTradeRequest.NewRecurringTradeRequest(rtrl(0))
              End If
            Else
              ' Submitted Active Recurring Trade Request
              ' Dont overwrite, create a new Recurring Trade Request

              rtrl(0).EndDate = Now
              rtrl.TrySave()

              rtr = rtrl(0)
              rtr.MarkAsNew()
              rtr.RecurringTradeRequestDetailList.MarkAllNew()
              rtr.SubmittedDateTime = Nothing
              rtr.EndDate = Nothing

            End If
          Else
            ' Unsubmitted Recurring Trade Request

            rtr = rtrl(0)
            ' rtr.EndDate = Now


          End If
          If Not Singular.Misc.IsNullNothingOrEmpty(rtr) Then
            With rtr

              ' Create Purchase Trade Request
              With rtr.RecurringTradeRequestDetailList
                If .Count > 0 AndAlso Not .Where(Function(f) f.InstrumentID = InstrumentID).FirstOrDefault Is Nothing Then
                  ' Update
                  Dim Detail = .Where(Function(f) f.InstrumentID = InstrumentID).First
                  rtr.RecurringTradeRequestDetailList.Remove(Detail)
                Else
                  Return Nothing
                End If
              End With
            End With
          End If
          Return rtr
        Else
          Return Nothing
        End If
      Catch ex As Exception
        Throw ex
      End Try

    End Function

    Public Shared Function CreatePurchaseTradeRequest(Purchase As Purchase) As Trades.TradeBatch

      Singular.Web.WebError.LogError("CreatePurchaseTradeRequest", "", "Start of method", "", $"{DateTime.Now} - InvestorID: {Purchase.InvestorID}, PortfolioTypeID: {Purchase.PortfolioTypeID}, PaymentMethodID: {Purchase.PaymentMethodID}, InstrumentCount: {Purchase.SelectedInstruments?.Count}")

      Try

        CheckInstrumentsTradeable(Purchase.SelectedInstruments)
        If Not CheckReadyToInvest(Purchase.InvestorID) Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, "Investor FICA status incomplete, this is required in order to process a trade.")
        End If

        Singular.Web.WebError.LogError("CreatePurchaseTradeRequest", "", "Instruments tradeable check completed", "", DateTime.Now)

        If (Purchase.PaymentMethodID = Enums.PaymentMethod.DirectDebit AndAlso Purchase.SelectedInstruments.Any(Function(c) c.Amount > Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).MaximumTradeValue)) Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, $"The entered amount is above the R{Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).MaximumTradeValue} limit.")
        End If

        Singular.Web.WebError.LogError("CreatePurchaseTradeRequest", "", "Maximum trade value check completed", "", DateTime.Now)

        Dim Portfolio = GetPortfolioObject(Purchase.PortfolioTypeID, Purchase.InvestorID)
        Singular.Web.WebError.LogError("CreatePurchaseTradeRequest", "", "Portfolio retrieved", "", $"{DateTime.Now} - PortfolioFound: {Portfolio IsNot Nothing}")

        If Portfolio IsNot Nothing Then

          ' First Create/find batch
          Dim tb = Trades.TradeBatch.NewTradeBatch

          With tb
            .InvestorID = Portfolio.InvestorID
            .PortfolioID = Portfolio.PortfolioID
            .PaymentMethodID = Purchase.PaymentMethodID
            .TradeTypeID = CommonData.Enums.TradeType.Purchase

            'Create a once-off Trade Request
            For Each i In Purchase.SelectedInstruments
              Singular.Web.WebError.LogError("CreatePurchaseTradeRequest", "", "Processing instrument", "", $"{DateTime.Now} - InstrumentID: {i.InstrumentID}, Amount: {i.Amount}")

              With tb.TradeRequestList
                Dim tr As Trades.TradeRequest = .AddNew()

                With tr
                  .ProcessBalanceCheck = False
                  .InstrumentID = i.InstrumentID
                  .Amount = Abs(i.Amount)
                  .SourceOfFundsID = Misc.ZeroNothing(Purchase.SourceOfFundsID)
                  .SourceOfFundsAdditionalInfo = Purchase.SourceOfFundsAdditionalInfo
                End With
                .Add(tr)
              End With
            Next
          End With

          Singular.Web.WebError.LogError("CreatePurchaseTradeRequest", "", "Method completed successfully", "", $"{DateTime.Now} -  TradeRequestCount: {tb.TradeRequestList.Count}")
          Return tb
        Else
          Return Nothing
        End If
      Catch ex As Exception
        Throw ex
      End Try

    End Function

    Public Shared Function CreateSaleTradeRequest(PortfolioTypeID As Integer, InstrumentID As Integer, Amount As Decimal, InvestorID As Integer) As Trades.TradeBatch

      Singular.Web.WebError.LogError("CreateSaleTradeRequest", "", "Entering function", "", "")
      Try

        If Not CheckReadyToInvest(InvestorID) Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, "Investor FICA status incomplete, this is required in order to process a trade.")
        End If

        Dim Portfolio = GetPortfolioObject(PortfolioTypeID, InvestorID)

        If Portfolio IsNot Nothing Then
          ' First Create/find batch
          Dim tb = Trades.TradeBatch.NewTradeBatch
          With tb
            .InvestorID = Portfolio.InvestorID
            .PortfolioID = Portfolio.PortfolioID
            .PaymentMethodID = Nothing
            .TradeTypeID = CommonData.Enums.TradeType.Withdrawal

            ' Create Sale Trade Request
            With tb.TradeRequestList
              Dim tr As Trades.TradeRequest = .AddNew()
              With tr
                Singular.SystemSettings.ResetSettings(Of SystemSettings.CodeFuncAPISettings)()
                .ProcessBalanceCheck = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.CodeFuncAPISettings).ProcessBalanceCheck
                Try
                  .InvestorID = InvestorID
                  .InstrumentID = InstrumentID
                Catch ex As Exception
                  Singular.Web.WebError.LogError("CreateSaleTradeRequest", "", "Exception setting InstrumentID", "", "")
                End Try
                .Amount = -Abs(Amount)
              End With
            End With

          End With

          Return tb
        Else
          Return Nothing
        End If
      Catch ex As Exception
        Singular.Web.WebError.LogError(ex, "CreateSaleTradeRequest", Singular.Debug.RecurseExceptionMessage(ex))
        Throw ex
      End Try

    End Function

    Public Shared Function CreateSwitchTradeRequest(PortfolioTypeID As Integer, InstrumentID_From As Integer, SwitchToInstrumentDetails As List(Of InstrumentDetail), Amount As Decimal, InvestorID As Integer) As Trades.TradeBatch

      Try
        CheckInstrumentsTradeable(SwitchToInstrumentDetails)
        If Not CheckReadyToInvest(InvestorID) Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, "Investor FICA status incomplete, this is required in order to process a trade.")
        End If

        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID, InvestorID)

        If Portfolio IsNot Nothing Then

          ' First Create/find batch
          Dim tb = Trades.TradeBatch.NewTradeBatch
          With tb
            .InvestorID = Portfolio.InvestorID
            .PortfolioID = Portfolio.PortfolioID
            .PaymentMethodID = Nothing
            .TradeTypeID = CommonData.Enums.TradeType.Switch

            ' Create Switch Trade Request
            With tb.TradeRequestList
              Dim tr_from As Trades.TradeRequest = .AddNew()
              With tr_from
                Singular.SystemSettings.ResetSettings(Of SystemSettings.CodeFuncAPISettings)()
                .ProcessBalanceCheck = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.CodeFuncAPISettings).ProcessBalanceCheck
                .InvestorID = InvestorID
                .InstrumentID = InstrumentID_From
                .Amount = -Abs(Amount)
              End With
              .Add(tr_from)

              For Each instrument In SwitchToInstrumentDetails
                Dim tr_to As Trades.TradeRequest = .AddNew()
                With tr_to
                  .ProcessBalanceCheck = False
                  .InstrumentID = instrument.InstrumentID
                  .Amount = Abs(Math.Round(instrument.Amount, 2))
                End With
                .Add(tr_to)
              Next
            End With

          End With

          Return tb
        Else
          Return Nothing
        End If
      Catch ex As Exception
        Throw ex
      End Try

    End Function

    Public Shared Function CheckAvailableBalance(PortfolioID As Integer, InstrumentID As Integer, GlobalInstrumentBalance As GlobalAPI.Contract.PortfolioBalance.InstrumentBalance, Amount As Decimal, NoOfUnits As Decimal) As String

      Dim PendingInstrumentTrades = Trades.ROTradeRequestList.GetROTradeRequestList(PortfolioID, True).Where(Function(f) f.InstrumentID = InstrumentID)
      Dim PendingAmount As Decimal = 0.0
      'Dim PendingUnits As Decimal = 0

      For Each tr In PendingInstrumentTrades
        If tr.Amount < 0 OrElse tr.NoOfUnits < 0 Then
          Return "You already have a pending Sale on this product. " & vbCrLf &
                 "Only one sale/switch per product can be placed at a time.  " & vbCrLf &
                 "Please wait for this sale to be processed before submitting another."
        End If
      Next

      If GlobalInstrumentBalance Is Nothing Then
        Return "Error fetching portfolio balance, please contact etfSA for assistance."
      ElseIf Abs(Amount) > (GlobalInstrumentBalance.ValueAvailable) Then
        Return "Your sell instruction including the related " & vbCrLf &
               "costs exceed the amount in this " & vbCrLf &
               "account. Please enter a lower amount."
      End If

      Return ""

    End Function

    Public Shared Sub SendRecurringTradeRequestCancellationNotifications(CancelledRecurringTradeRequests As RecurringTradeRequestList)

      Dim RecurringTradeRequestsGrp = CancelledRecurringTradeRequests.
                            GroupBy(Function(rtr) rtr.InvestorID).
                            Select(Function(group) group.OrderByDescending(Function(rtr) rtr.CancelSubmittedDateTime).First()).
                            ToList()

      For Each rtr In RecurringTradeRequestsGrp
        ' Check whether the investor has any other active recurring trade requests remaining. If not, send the cancellation notification email.
        Dim ExistingRecurringTradeRequests = RecurringTradeRequestList.GetRecurringTradeRequestList(PortfolioID:=Nothing, IsActive:=True, InvestorID:=rtr.InvestorID)

        If ExistingRecurringTradeRequests.Count = 0 Then
          Dim portfolio = Investors.Portfolio.GetPortfolio(rtr.InvestorID, rtr.PortfolioID)
          SendRecurringTradeRequestNotificationEmail(rtr, portfolio, RecurringTradeRequestNotificationType.Cancellation)
        End If
      Next

    End Sub

    Public Shared Function GetGlobalInstrumentBalance(PortfolioID As Integer, InstrumentID As Integer, InvestorID As Integer) As GlobalAPI.Contract.PortfolioBalance.InstrumentBalance

      Dim Investor = Investors.Investor.GetInvestor(InvestorID, False)

      Dim PortfolioList As Investors.PortfolioList = PortfolioList.GetPortfolioList(Investor.InvestorID)
      Dim Portfolio As Investors.Portfolio = PortfolioList.FirstOrDefault(Function(f) f.PortfolioID = PortfolioID)
      Dim PortfolioLookup = New InvestorPortfolioLookup() With {.InvestorID = Investor.InvestorID, .IDNo = Investor.IDNo, .PortfolioID = Portfolio.PortfolioID, .PortfolioTypeID = Portfolio.PortfolioTypeID}

      Dim Contract = GetContractSummary(Investor.IDNo, Portfolio.PortfolioTypeID)

      If Contract IsNot Nothing Then
        Dim Instrument = Maintenance.InstrumentList.GetInstrumentList(InstrumentID).FirstOrDefault
        Dim GlobalBalance = GetInvestorPortfolioBalance(PortfolioLookup, Contract)
        Dim GlobalInstrumentBalance As GlobalAPI.Contract.PortfolioBalance.InstrumentBalance = Nothing

        If GlobalBalance IsNot Nothing AndAlso GlobalBalance.Instruments.Count > 0 Then
          GlobalInstrumentBalance = GlobalBalance.Instruments.Where(Function(f) If(Instrument.InvestableTypeID = CommonData.Enums.InvestableType.Instrument, f.InstrumentCode = Instrument.InstrumentCode, f.Instrument = Instrument.InstrumentName)).FirstOrDefault
          If GlobalInstrumentBalance Is Nothing Then Singular.Web.WebError.LogError(New Exception("Unable to find GlobalInstrumentBalance for InstrumentID: " & InstrumentID & " for PortfolioID: " & PortfolioID))
        End If

        Return GlobalInstrumentBalance
      End If

      Return Nothing

    End Function

    Public Shared Function CheckReadyToInvest(InvestorID As Integer) As Boolean

      'this will only happen when running from the scheduler
      If System.Web.HttpContext.Current Is Nothing AndAlso Singular.Settings.CurrentUserID = 0 Then Return True

      Dim Investor = Investors.Investor.GetInvestor(InvestorID, False)
      Return Investor.InvestorStatusID >= CommonData.Enums.InvestorStatus.FICAVerified

    End Function

    Public Shared Sub CheckInstrumentsTradeable(InstrumentsToCheck As List(Of InstrumentDetail))

      Dim SelectedInstrumentQuery = (From selectedInstrument In InstrumentsToCheck
                                     Join instrument In CommonData.Lists.ROInstrumentList On selectedInstrument.InstrumentID Equals instrument.InstrumentID
                                     Where instrument.CashInd Or Not instrument.IsTradeable
                                     Select instrument)

      If SelectedInstrumentQuery.Any() Then
        Dim selectedInstrument = SelectedInstrumentQuery.First()

        If Not selectedInstrument.IsTradeable Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, selectedInstrument.Instrument & " is currently not tradeable. Please select another instrument.")
        ElseIf selectedInstrument.CashInd Then
          Throw New HttpException(Net.HttpStatusCode.BadRequest, selectedInstrument.Instrument & " is a cash instrument, cash instruments are not tradeable. Please select another instrument.")
        End If
      End If
    End Sub

    Public Shared Function GetTAUActiveRecurringTradeRequest(ContractNo As String) As Object
      Dim ErrorMessage = String.Empty
      Dim Result As String = GlobalAPI.GlobalAPI.GetResponseStreamResult($"/rest/contracts/urn:tau:natural:contract:{ContractNo}/recurring_contributions", HttpWebRequestType.GET, ErrorMessage)

      If String.IsNullOrEmpty(ErrorMessage) AndAlso Not String.IsNullOrEmpty(Result) Then
        Dim ActiveRecurringTradeRequest = (From e In CType(Web.Helpers.Json.Decode(Result).elements, Web.Helpers.DynamicJsonArray)
                                           Where IsNothing(e.end_date)
                                           Select e.id, e.start_date, e.next_collection_amount.number, e.investable_choice.investable_selections.elements,
                                             e.bank_account, e.next_collection_date
                                          ).FirstOrDefault

        Return ActiveRecurringTradeRequest
      End If

      Return Nothing
    End Function

#End Region

#Region " Portfolio "

    Public Shared Function GetInvestorPortfolioBalance(PortfolioData As InvestorPortfolioLookup, Contract As ContractSummary) As GlobalAPI.Contract.PortfolioBalance

      Dim ContractBalances As GlobalAPI.Contract.PortfolioBalance

      Dim PendingTrades = Trades.ROTradeRequestList.GetROTradeRequestList(PortfolioData.PortfolioID, True)

      Dim Instruments = Maintenance.ROInstrumentList.GetROInstrumentList()

      Dim IRR As Decimal = 0

      If Contract IsNot Nothing Then
        IRR = GlobalAPI.Contract.GetIRRCalculation(Contract)
      End If

      Dim Contributions As Tuple(Of Decimal, Decimal)

      ' TODO: load dividends in a separate call

      If Contract Is Nothing Then
        ContractBalances = New GlobalAPI.Contract.PortfolioBalance
      Else
        ' Get available Balance from Global Take Global's pending trades into account as well.
        ContractBalances = GetContractBalances(Instruments, Contract.id)
        Contributions = GetContributions(Contract.number)
        ContractBalances.NetContributions = Contributions.Item1
        ContractBalances.CurrentTaxYearContributions = Contributions.Item2
      End If

      ContractBalances.IRR = IRR

      If PendingTrades IsNot Nothing Then
        For Each tr In PendingTrades.Where(Function(f) Not String.IsNullOrEmpty(f.self_link) OrElse Singular.Misc.IsNullNothingOrEmpty(f.SubmittedDateTime)) ' ContractBalances.Instruments
          Dim roIns = Instruments.GetItem(tr.InstrumentID)
          Dim ins = ContractBalances.Instruments.Where(Function(f) f.InstrumentCode = roIns.InstrumentCode).FirstOrDefault
          If ins Is Nothing Then
            ins = ContractBalances.Instruments.Where(Function(f) f.Instrument = roIns.Instrument).FirstOrDefault
          End If
          If ins IsNot Nothing Then
            ins.ValuePending += tr.Amount
            ins.UnitsPending += tr.NoOfUnits
            ContractBalances.PendingBalance += tr.Amount
          Else
            Dim iNew As New GlobalAPI.Contract.PortfolioBalance.InstrumentBalance
            With iNew
              .Instrument = roIns.Instrument
              .InstrumentCode = roIns.InstrumentCode
              .ValuePending += tr.Amount
              .UnitsPending += tr.NoOfUnits
              .IsCashInstrument = roIns.CashInd
              .IsTradeable = roIns.IsTradeable
              .HasGraphDataAvailable = False
            End With
            ContractBalances.Instruments.Add(iNew)
            ContractBalances.PendingBalance += tr.Amount
          End If

          If roIns.CashInd AndAlso tr.Amount < 0 Then
            ContractBalances.CashAvailable += tr.Amount
          End If
        Next
      End If

      With ContractBalances
        Dim MoneyMarketInstrument = Instruments.FirstOrDefault(Function(c) c.MoneyMarketInd)

        For Each i In ContractBalances.Instruments
          If i.InstrumentCode = MoneyMarketInstrument.InstrumentCode Then
            .AvailableBalance += -i.ValueAvailable
          End If
        Next
      End With

      Return ContractBalances

    End Function

    Public Shared Function GetGraphData(criteria As GraphDataCriteria, contractId As String) As GraphData

      Dim RawData = GlobalAPI.Contract.GetValueHistory(criteria, contractId)

      Dim GraphData As New GraphData
      Dim Instruments As New Dictionary(Of String, InstrumentSeries)
      Dim InstrumentIndex = CommonData.Lists.InstrumentList.IndexByInstrumentCode

      For Each ValueDate In RawData.Elements
        GraphData.Totals.Add(New TimeValue With {.ValueDate = ValueDate.ValuationDate, .Value = ValueDate.Total.Number})

        For Each Portfolio In ValueDate.PortfolioValues.Elements

          Dim InstrumentData = Portfolio.Instruments.Elements

          For Each Instrument In InstrumentData

            If Instrument.Price IsNot Nothing Then

              Dim InstrumentCode As String
              Dim InstrumentName As String
              If Portfolio.PortfolioName = "Instruments" Then
                InstrumentCode = Instrument.Instrument.Code
                InstrumentName = Instrument.Instrument.Name
              Else
                InstrumentCode = Portfolio.PortfolioName
                InstrumentName = Portfolio.PortfolioName
              End If

              Dim Series As InstrumentSeries = Nothing
              If Not Instruments.TryGetValue(InstrumentCode, Series) Then
                Series = New InstrumentSeries With {.InstrumentCode = InstrumentCode, .InstrumentName = InstrumentName}

                Dim InstrumentInfo As Maintenance.Instrument = Nothing
                If InstrumentIndex.TryGetValue(Series.InstrumentCode, InstrumentInfo) Then
                  Series.InstrumentName = InstrumentInfo.InstrumentName
                  Series.AssetClassId = InstrumentInfo.AssetClassID
                  Series.RegionId = InstrumentInfo.RegionID
                End If

                Instruments.Add(InstrumentCode, Series)
              End If

              Series.AddValue(ValueDate.ValuationDate, Instrument.Price.Number, Instrument.Value.Number)

            End If
          Next
        Next

      Next

      GraphData.Instruments = Instruments.Values.Where(Function(i) i.Values.Any(Function(v) v.Value > 0))

      Return GraphData

    End Function

    Public Shared Sub CreateInvestorPortfolios(Investor As Investors.Investor)

      Dim InvestorPortfolioList As Investors.PortfolioList = Investors.PortfolioList.GetPortfolioList(Investor.InvestorID)

      For Each portfolio As Investors.Portfolio In InvestorPortfolioList
        Try
          ET.Lib.API.GlobalAPI.Contract.CheckContract(Investor, portfolio, True)
        Catch ex As Exception
          Throw New Exception(String.Format("Error creating portfolios for Investor: '{0}', PortfolioID: {1}", Investor.ToString(), portfolio.PortfolioID), ex)
        End Try
      Next

    End Sub

    Public Shared Function CheckInvestorPortfolios(Investor As Investors.Investor) As Singular.Web.Result

      Dim InvestorPortfolioList As Investors.PortfolioList = Investors.PortfolioList.GetPortfolioList(Investor.InvestorID)
      Dim Message = ""
      Dim Success = True

      For Each portfolio As Investors.Portfolio In InvestorPortfolioList
        Dim portfolioType = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID).PortfolioTypeName
        Try
          Dim WasAdded = False
          If GlobalAPI.Contract.CheckContract(Investor, portfolio, True, WasAdded) Then
            If WasAdded Then
              Message += String.Format("{0} portfolio was successfully added. <br/>", portfolioType)
            Else
              Message += String.Format("{0} portfolio already exists. <br/>", portfolioType)
            End If
          Else
            Success = False
            Message += String.Format("Failed to create a portfolio for {0}<br/>", portfolioType)
          End If
        Catch ex As Exception
          Success = False
          Dim ErrorID = Singular.Web.WebError.LogError(ex)
          Message += String.Format("Error inserting portfolio for {0}. ErrorID: {1}<br/>", portfolioType, ErrorID)
        End Try
      Next

      Return New Singular.Web.Result(Success, Message)

    End Function

    Public Shared Function CreateAndSignPortfolio(InvestorID As Integer, PortfolioTypeID As Integer) As Guid

      Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdCreateAndSignPortfolio]")
      cProc.Parameters.AddWithValue("@InvestorID", InvestorID)
      cProc.Parameters.AddWithValue("@PortfolioTypeID", PortfolioTypeID)
      cProc.CommandType = CommandType.StoredProcedure
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
      cProc = cProc.Execute()

      If IsNothing(cProc) OrElse cProc.DataRow(0) = "" Then

        Return Guid.Empty
      Else
        Return Guid.Parse(cProc.DataRow(0))
      End If

    End Function

    Public Shared Function GetInvestorContributions(InvestorID As Integer, PortfolioTypeID As Integer)

      Dim Investor = Investors.Investor.GetInvestor(InvestorID)
      Dim Contract = GetContractSummary(Investor.IDNo, PortfolioTypeID)

      If Contract IsNot Nothing Then
        Return GetContributions(Contract.number)
      Else
        Return New Tuple(Of Decimal, Decimal)(0, 0)
      End If

    End Function
#End Region


#Region " User "


    Public Shared Function ValidateUserPassword(Password As String) As Boolean

      Dim cProc2 As Singular.CommandProc = Nothing
      Dim cProc As New Singular.CommandProc("CmdProcs.cmdVerifyPassword",
                                         New String() {"@UserID", "@OldPassword"},
                                         New Object() {Security.ETWebSecurity.CurrentIdentity().UserID,
                                                       Password})
      cProc.CommandType = CommandType.StoredProcedure
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
      cProc2 = cProc.Execute()

      If IsNothing(cProc2) OrElse cProc2.DataRow(0) = 0 Then
        Return False
      Else
        Return True
      End If

    End Function

    Public Shared Sub DeactivateUser(UserID As Integer)
      Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdDeactivateUser]")
      cProc.Parameters.AddWithValue("@UserID", UserID)
      cProc.CommandType = CommandType.StoredProcedure
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
      cProc.Execute()
    End Sub

#End Region
#Region " Correspondence "

    Public Shared Function GenerateVerificationEmailSalt(EmailAddress As String, EmailVerificationTypeID As Integer, PrimaryKeyID As Integer) As String

      'Create Email Verification and return Salt

      Try

        Dim NewSalt = Uri.EscapeDataString(Convert.ToBase64String(Security.Crypto.CreateSalt()))
        NewSalt = NewSalt.Replace("%", "")
        Dim EmailVerification = Security.EmailVerification.NewEmailVerification
        With EmailVerification
          .EmailAddress = EmailAddress
          .EmailVerificationTypeID = EmailVerificationTypeID
          .PrimaryKeyID = PrimaryKeyID '
          .Salt = NewSalt
        End With

        Dim Save As Singular.SaveHelper = EmailVerification.TrySave(GetType(Security.EmailVerificationList))
        With Save
          If Not .Success Then
            Throw .Error
          Else
            ' Verification Email Created
            Return EmailVerification.Salt
          End If
        End With

        Return ""

      Catch ex As Exception
        Throw ex
      End Try

    End Function

    Public Shared Function CreateOTP(TotalCharacters As Integer) As String

      Dim Random As Random = New Random()

      Return Right($"{New String("0"c, TotalCharacters - 1)}{Random.[Next](0, CInt(Math.Pow(10, TotalCharacters)) - 1)}", TotalCharacters)

    End Function

    Public Shared Function GenerateRegistrationVerification(Registration As Security.Registration) As Boolean
      ' Creates a registration confirmation Email that will be sent by the scheduler.
      Dim Success As Boolean = False
      Try
        If Registration.OTPTypeId = CommonData.Enums.CommunicationPreferenceType.Email Then
          Dim Salt As String = GenerateVerificationEmailSalt(Registration.EmailAddress, CommonData.Enums.EmailVerificationType.Registration, Registration.RegistrationID)
          Dim RegLink As String
          RegLink = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.CodeFuncAPISettings).RegistrationVerificationURL
          RegLink += Salt

          Dim Email = Singular.Emails.Email.NewEmail
          With Email
            .ToEmailAddress = Registration.EmailAddress
            .Subject = "ETFSA Registration Confirmation"
            .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.NewUserActivation, CommonData.Enums.CommunicationPreferenceType.Email, {"ActivationLink", "FirstName"}, {RegLink, Registration.FirstName})

            .SendAndSave()
          End With

          Success = True

        End If

      Catch ex As Exception
        Throw ex
      End Try

      Return Success

    End Function

    Public Shared Function GenerateForgotPasswordEmail(EmailAddress As String, UserID As Integer) As Boolean

      Dim Success As Boolean = True
      Try
        Dim Salt As String = GenerateVerificationEmailSalt(EmailAddress, CommonData.Enums.EmailVerificationType.ForgotPassword, UserID)
        Dim ForgotPasswordLink As String
        ForgotPasswordLink = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.CodeFuncAPISettings).ForgotPasswordURL
        ForgotPasswordLink += Salt

        Dim Email = Singular.Emails.Email.NewEmail
        With Email
          .ToEmailAddress = EmailAddress
          .Subject = "ETFSA - Forgot Password"
          .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.ForgotPassword,
                                                                                 CommonData.Enums.CommunicationPreferenceType.Email, {"ResetPasswordLink"}, {ForgotPasswordLink})
          .SendAndSave()
        End With

      Catch ex As Exception
        Throw ex
      End Try

      Return Success

    End Function

    Public Shared Function GenerateForgotUsernameEmail(username As String, emailAddress As String) As Boolean

      Dim Success As Boolean = True
      Try
        Dim Email = Singular.Emails.Email.NewEmail
        With Email
          .ToEmailAddress = emailAddress
          .Subject = "ETFSA - Forgot Username"
          .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.ForgotUsername,
                                                                                 CommonData.Enums.CommunicationPreferenceType.Email, {"Username"}, {username})
          .SendAndSave()
        End With

      Catch ex As Exception
        Throw ex
      End Try

      Return Success

    End Function

    ''' <summary>
    ''' Function used to Generate an OTP via the investor's OTP Communication Preference Type.
    ''' If a Cell phone number is supplied, then the CellNo will be updated on confirmation of the OTP.
    ''' An OTP will be sent to the new number, and Notifications will be sent to The old number and Email.
    ''' </summary>
    ''' <param name="Investor"></param>
    ''' <param name="CellNo">If Update is Required</param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Shared Function SendOTP(Investor As Investors.Investor, Optional CommunicationPreferenceTypeID As Integer? = Nothing, Optional CellNo As String = "") As Boolean

      Dim OTP = Security.Crypto.GenerateOTP()

      If Not IsNothing(Investor) Then
        Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdCreateOTP]")
        cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
        cProc.Parameters.AddWithValue("@OTP", OTP)
        cProc.Parameters.AddWithValue("@MinutesToExpire", 5) ' Hour to Expire
        cProc.Parameters.AddWithValue("@CommunicationPreferenceTypeID", Misc.NothingDBNull(CommunicationPreferenceTypeID))
        cProc.Parameters.AddWithValue("@CellNo", CellNo)
        cProc.CommandType = CommandType.StoredProcedure
        cProc = cProc.Execute()

        If CommunicationPreferenceTypeID Is Nothing Then
          Dim OTPPreference As InvestorCommunicationPreference = Investor.InvestorCommunicationPreferenceList.GetItemByType(CommonData.Enums.CommunicationTypes.OTP)
          If OTPPreference IsNot Nothing Then
            CommunicationPreferenceTypeID = OTPPreference.CommunicationPreferenceTypeID
          ElseIf Not String.IsNullOrEmpty(Investor.EmailAddress) Then
            CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.Email
          Else
            CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.SMS
          End If
        End If

        ' Send OTP
        Select Case CommunicationPreferenceTypeID
          Case CommunicationPreferenceType.Both
            SendEmail(Investor, OTP)
            SendSMS(Investor, OTP)
            Return True
          Case CommonData.Enums.CommunicationPreferenceType.Email
            SendEmail(Investor, OTP)
            Return True
          Case CommonData.Enums.CommunicationPreferenceType.SMS
            SendSMS(Investor, OTP)
            Return True
          Case Else
            Throw New Exception($"Invalid OTP Communication Preference: {CommunicationPreferenceTypeID}")
        End Select
      End If

      Return False
    End Function

    Private Shared Sub SendSMS(Investor As Investors.Investor, OTP As String)
      'Generate SMS OTP
      Dim Sms = Singular.SmsSending.Sms.NewSms()
      Sms.Message = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.OTP,
                                                                                       CommonData.Enums.CommunicationPreferenceType.SMS, {"OTP", "DateTime"}, {OTP, Now.ToString("dd-MM-yyy hh:mm:ss tt")})
      Sms.AddRecipient(Investor.CellNo, Investor.FirstName & " " & Investor.Surname)
      Sms.SendAndSave()
    End Sub

    Private Shared Sub SendEmail(Investor As Investors.Investor, OTP As String)
      'Generate Email OTP
      Dim Email = Singular.Emails.Email.NewEmail
      With Email
        .ToEmailAddress = Investor.EmailAddress
        .Subject = "OTP"
        .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.OTP,
                                                                                           CommonData.Enums.CommunicationPreferenceType.Email, {"OTP"}, {OTP})
        .SendAndSave()
      End With
    End Sub

    Public Shared Function SendOTPChangeCellNo(Investor As Investors.Investor, CellNo As String) As String

      Dim OTPEmail As String = ""
      Dim OTPSMS As String = ""
      Dim OTPCombined As String = ""
      Dim SMSMessage As String = ""
      'Dim OTPPreference As Investors.InvestorCommunicationPreference = Investor.InvestorCommunicationPreferenceList.GetItemByType(CommonData.Enums.CommunicationTypes.OTP)

      If Not IsNothing(Investor) Then


        If Singular.Misc.IsNullNothingOrEmpty(CellNo) OrElse Investor.CellNo = CellNo Then Return "Cell number has not changed or was not supplied."

        'Always verify Cell No with an SMS.
        OTPSMS = Security.Crypto.GenerateOTP()
        ' If the user is Capturing their Cell for the first time, we only verify VIA SMS.
        If Investor.InvestorStatusID >= CommonData.Enums.InvestorStatus.OTPMethodDefined Then ' Not Singular.Misc.IsNullNothingOrEmpty(Investor.CellNo)
          OTPEmail = Security.Crypto.GenerateOTP()
        End If
        OTPCombined = OTPSMS & OTPEmail

        Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdCreateOTP]")
        cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
        cProc.Parameters.AddWithValue("@OTP", OTPCombined)
        cProc.Parameters.AddWithValue("@MinutesToExpire", 5) ' Hour to Expire
        cProc.Parameters.AddWithValue("@CellNo", CellNo)
        cProc.CommandType = CommandType.StoredProcedure
        cProc = cProc.Execute()

        If OTPEmail <> "" Then
          'Generate Email OTP Part 2
          'Dim OTPTemplate = Maintenance.CommunicationTypeList.GetCommunicationTypeList().Where(Function(c) c.CommunicationTypeID = CommonData.Enums.CommunicationTypes.OTP).FirstOrDefault.EmailTemplate

          'OTPTemplate = OTPTemplate.Replace("<OTP>", OTPEmail)
          Dim Email = Singular.Emails.Email.NewEmail
          With Email
            .ToEmailAddress = Investor.EmailAddress
            .Subject = "OTP"
            .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.ChangePhoneNumber,
                                                                                             CommonData.Enums.CommunicationPreferenceType.Email, {"OTP", "FirstName"}, {OTPEmail, Investor.FirstName})
            .SendAndSave()
          End With

          ' Generate SMS OTP Part 1
          Dim Sms = Singular.SmsSending.Sms.NewSms()
          Sms.Message = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.ChangePhoneNumber,
                                                                                             CommonData.Enums.CommunicationPreferenceType.SMS, {"OTP"}, {OTPSMS})
          Sms.AddRecipient(CellNo, Investor.FirstName & " " & Investor.Surname)
          Sms.SendAndSave()
        Else
          ' Generate SMS OTP
          Dim Sms = Singular.SmsSending.Sms.NewSms()
          Sms.Message = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.FirstPhoneNumber,
                                                                                             CommonData.Enums.CommunicationPreferenceType.SMS, {"OTP"}, {OTPSMS})
          Sms.AddRecipient(CellNo, Investor.FirstName & " " & Investor.Surname)
          Sms.SendAndSave()
        End If

        Return "Success"

      End If

      Return "Investor Not Found"

    End Function


    Public Shared Function SendOTPChangeOTPMethod(Investor As Investors.Investor, CommunicationPreferenceTypeID As Integer) As String

      Dim OTP = Security.Crypto.GenerateOTP()

      ' We need to ensure that this method checks to see if its the first time we are setting the method, in which case we only need to verify if its SMS.

      If Not IsNothing(Investor) Then
        Dim OTPPreference As Investors.InvestorCommunicationPreference = Investor.InvestorCommunicationPreferenceList.GetItemByType(CommonData.Enums.CommunicationTypes.OTP)

        If Singular.Misc.IsNullNothing(CommunicationPreferenceTypeID, True) Then
          Return "OTP Method was not supplied."
        ElseIf Not IsNothing(OTPPreference) AndAlso OTPPreference.CommunicationPreferenceTypeID = CommunicationPreferenceTypeID Then
          Return "OTP Method was not changed."
        End If

        If Singular.Misc.IsNullNothingOrEmpty(Investor.CellNo) _
          AndAlso (CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.SMS _
            OrElse CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.Both) Then
          Return "A Cell Number must be Supplied and Verified before SMS OTP Method can be selected."
        End If

        If Not IsNothing(OTPPreference) Then

          ' We have an OTP method, therefore we must verify any changes.
          Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdCreateOTP]")
          cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
          cProc.Parameters.AddWithValue("@OTP", OTP)
          cProc.Parameters.AddWithValue("@MinutesToExpire", 5) ' Hour to Expire
          cProc.Parameters.AddWithValue("@CommunicationPreferenceTypeID", Singular.Misc.ZeroNothingDBNull(CommunicationPreferenceTypeID))
          cProc.CommandType = CommandType.StoredProcedure
          cProc = cProc.Execute()

          ' We are sending OTPs for OTP Preference Changes only via SMS as email is not secure
          Dim Sms = Singular.SmsSending.Sms.NewSms()
          Sms.Message = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.OTPPreferenceConfirmation,
                                                                                               CommonData.Enums.CommunicationPreferenceType.SMS, {"OTP", "DateTime"}, {OTP, Now.ToString("dd-MM-yyy hh:mm:ss tt")})
          Sms.AddRecipient(Investor.CellNo, Investor.FirstName & " " & Investor.Surname)
          Sms.SendAndSave()

        Else
          'We do not have a default OTP method yet, therefore we must create the defaults without sending verification.
          UpdateInvestorCommunicationPreferences(Investor, CommunicationPreferenceTypeID)
          Investor.TrySave(GetType(Investors.InvestorList))
        End If

        Return "Success"
      End If

      Return "Investor Not Found"

    End Function


    Public Shared Function VerifyOTP(Investor As Investors.Investor, OTP As String) As String

      If Not IsNothing(Investor) Then

        Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdVerifyOTP]")
        'Dim OTPMessage = New Singular.CommandProc.Parameter
        With cProc
          .CommandType = CommandType.StoredProcedure
          .Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
          .Parameters.AddWithValue("@OTP", OTP)
          With .Parameters.AddWithValue("@Message", "")
            .Direction = ParameterDirection.InputOutput
            .Size = 200
          End With
          '  .Execute()
        End With

        cProc = cProc.Execute()

        Return cProc.Parameters(2).Value ' cProc.DataRow(0).ToString
      Else
        Return "Investor Not Found"
      End If

    End Function

    Public Shared Function VerifyOTPCellNo(Investor As Investors.Investor, OTP As String) As String

      If Not IsNothing(Investor) Then

        Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdVerifyOTPCellNo]")
        cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
        cProc.Parameters.AddWithValue("@OTP", OTP)
        cProc.CommandType = CommandType.StoredProcedure
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
        cProc = cProc.Execute()

        Return cProc.DataRow(0).ToString
      Else
        Return "Investor Not Found"
      End If

    End Function

    Public Shared Function VerifyOTPMethod(Investor As Investors.Investor, OTP As String) As String

      If Not IsNothing(Investor) Then

        Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdVerifyOTPMethod]")
        cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
        cProc.Parameters.AddWithValue("@OTP", OTP)
        cProc.CommandType = CommandType.StoredProcedure
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
        cProc = cProc.Execute()

        If cProc.DataRow(0).ToString = "Success" Then
          Dim UpdatedInvestor = Investors.Investor.GetInvestor(Investor.InvestorID)
          Dim OTPPreference As Investors.InvestorCommunicationPreference = UpdatedInvestor.InvestorCommunicationPreferenceList.GetItemByType(CommonData.Enums.CommunicationTypes.OTP)
          UpdateInvestorCommunicationPreferences(UpdatedInvestor, OTPPreference.CommunicationPreferenceTypeID)
          UpdatedInvestor.TrySave(GetType(Investors.InvestorList))
        End If

        Return cProc.DataRow(0).ToString

      Else
        Return "Investor Not Found"
      End If

    End Function

    Public Shared Function GetDetailedStatementForInvestorFromGlobal(IDNo As String, PortfolioTypeID As Integer, StartDate As Date, EndDate As Date) As Singular.Documents.Document

      Dim Contract = GetContractSummary(IDNo, PortfolioTypeID)

      Return GetDetailedStatementFromGlobal(Contract.id, PortfolioTypeID, StartDate, EndDate)

    End Function

    Public Shared Function GetDetailedStatementFromGlobal(ContractId As String, PortfolioTypeID As Integer, StartDate As Date, EndDate As Date) As Singular.Documents.Document

      Dim DetailedStatement = Singular.Documents.Document.NewDocument

      Dim GlobalDoc As Object = GlobalAPI.Statement.GetDetailedStatement(ContractId, StartDate, EndDate)
      Select Case PortfolioTypeID
        Case CommonData.Enums.PortfolioType.Discretionary
          DetailedStatement.DocumentName = "Normal_Statement_" + StartDate.ToString("MMM-yyyy") + ".pdf"
        Case CommonData.Enums.PortfolioType.TaxFree
          DetailedStatement.DocumentName = "TaxFree_Statement_" + StartDate.ToString("MMM-yyyy") + ".pdf"
        Case CommonData.Enums.PortfolioType.RetirementAnnuity
          DetailedStatement.DocumentName = "RetirementAnnuity_Statement_" + StartDate.ToString("MMM-yyyy") + ".pdf"
      End Select
      If IsNothing(GlobalDoc) Then Return Nothing
      DetailedStatement.Document = GlobalDoc

      Return DetailedStatement

    End Function


    Public Shared Function GenerateStatementEmails() As Boolean

      Dim Success As Boolean = False
      Try

        Dim StartDate As Date = Singular.Misc.Dates.DateMonthStart(DateAdd(DateInterval.Month, -1, Now))
        Dim EndDate As Date = Singular.Misc.Dates.DateMonthEnd(StartDate)

        Dim InvestorList = Investors.InvestorList.GetInvestorListAll(True).Where(Function(f) f.InvestorStatusID >= CommonData.Enums.InvestorStatus.ReadyToInvest)
        For Each Inv In InvestorList
          For Each Portfolio In Inv.ROPortfolioList
            Try

              Dim DetailedStatement As Singular.Documents.Document
              Dim ContractSummary = GetContractSummary(Inv.IDNo, Portfolio.PortfolioTypeID)

              If ContractSummary IsNot Nothing Then
                DetailedStatement = Integration.InvestorIntegration.GetDetailedStatementFromGlobal(ContractSummary.id, Portfolio.PortfolioTypeID, StartDate, EndDate)
                If Not IsNothing(DetailedStatement) Then
                  Dim Email = Singular.Emails.Email.NewEmail
                  Dim EmailAttactment = Singular.Emails.EmailAttachment.NewEmailAttachment(DetailedStatement.DocumentName, DetailedStatement.Document)
                  With Email
                    .Subject = "ETFSA Monthly Statement"
                    .ToEmailAddress = Inv.EmailAddress
                    .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.MonthlyStatement, CommonData.Enums.CommunicationPreferenceType.Email, {"FirstName", "Surname"}, {Inv.FirstName, Inv.Surname})
                    If Singular.SystemSettings.GetSystemSetting(Of ET.Lib.SystemSettings.APISettings).AttachStatementsToStatementProgram Then
                      .EmailAttachmentList.Add(EmailAttactment)
                    End If

                    .TrySave(GetType(Singular.Emails.EmailList))
                  End With
                End If
              End If
            Catch ex As Exception
              Web.WebError.LogError(ex, $"Could not send statement to investor — IDNo: {Inv.IDNo} for PortfolioID: {Portfolio.PortfolioID}.")
            End Try
          Next
        Next

        Success = True

      Catch ex As Exception
        Throw ex
      End Try

      Return Success

    End Function


    Public Shared Sub UpdateInvestorCommunicationPreferences(ByRef Investor As Investors.Investor, OTPMethod As Integer)
      ' Communication Preferences
      ' BBishop: At the time of implementing, OTP was the only communication preference exposed to the front end
      ' and all other communication preferences were defaulted to the same as the OTP preference. 
      ' This fuctionality has been future proofed using the CommunicationPreferenceType and AllowedCommunicationPreferenceType objects 
      ' which should be used when more communication preferences are exposed
      If Investor.InvestorCommunicationPreferenceList IsNot Nothing AndAlso Investor.InvestorCommunicationPreferenceList.Count > 0 Then
        For Each icp As Investors.InvestorCommunicationPreference In Investor.InvestorCommunicationPreferenceList
          Select Case icp.CommunicationTypeID
            Case CommonData.Enums.CommunicationTypes.OTP ' OTP
              icp.CommunicationPreferenceTypeID = OTPMethod
            Case CommonData.Enums.CommunicationTypes.Statement ' Statement
              icp.CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.Email ' Statements can only be sent by Email
            Case CommonData.Enums.CommunicationTypes.TradeInstructionNotification ' Trade Instruction Notification
              icp.CommunicationPreferenceTypeID = OTPMethod
            Case CommonData.Enums.CommunicationTypes.CashDepositsOrWithdrawalsNotification ' Cash Deposits/Withdrawals Notification
              icp.CommunicationPreferenceTypeID = OTPMethod
            Case CommonData.Enums.CommunicationTypes.LoginNotification ' Login Notification
              icp.CommunicationPreferenceTypeID = OTPMethod
          End Select
        Next
      Else
        If OTPMethod <> 0 Then
          ' OTP
          With Investor.InvestorCommunicationPreferenceList.AddNew()
            .CommunicationTypeID = CommonData.Enums.CommunicationTypes.OTP
            .CommunicationPreferenceTypeID = OTPMethod
          End With
          ' Statement
          With Investor.InvestorCommunicationPreferenceList.AddNew()
            .CommunicationTypeID = CommonData.Enums.CommunicationTypes.Statement
            .CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.Email
          End With
          ' Trade Instruction Notification
          With Investor.InvestorCommunicationPreferenceList.AddNew()
            .CommunicationTypeID = CommonData.Enums.CommunicationTypes.TradeInstructionNotification
            .CommunicationPreferenceTypeID = OTPMethod
          End With
          ' Cash Deposits/Withdrawals Notification
          With Investor.InvestorCommunicationPreferenceList.AddNew()
            .CommunicationTypeID = CommonData.Enums.CommunicationTypes.CashDepositsOrWithdrawalsNotification
            .CommunicationPreferenceTypeID = OTPMethod
          End With
          ' Login Notification
          With Investor.InvestorCommunicationPreferenceList.AddNew()
            .CommunicationTypeID = CommonData.Enums.CommunicationTypes.LoginNotification
            .CommunicationPreferenceTypeID = OTPMethod
          End With
        End If
      End If

    End Sub

    Public Shared Sub SendUserAlreadyRegisteredEmail(EmailAddress As String)

      Dim reg As Security.Registration = Security.RegistrationList.GetRegistrationList().Where(Function(r) r.EmailAddress = EmailAddress).FirstOrDefault()

      If reg IsNot Nothing Then

        Dim Email = Singular.Emails.Email.NewEmail
        With Email
          .ToEmailAddress = EmailAddress
          .Subject = "Account Already Exists"
          .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.UserAlreadyExists,
                                                                                 CommonData.Enums.CommunicationPreferenceType.Email, {"FirstName"}, {reg.FirstName})
          .SendAndSave()
        End With

      End If

    End Sub

    Public Shared Sub SendRecurringTradeRequestNotificationEmail(RecurringTradeRequest As Trades.RecurringTradeRequest, Portfolio As Investors.Portfolio, NotificationType As RecurringTradeRequestNotificationType)

      Dim investor = Investors.Investor.GetInvestor(RecurringTradeRequest.InvestorID)
      Dim Email = Emails.Email.NewEmail
      Dim subject = String.Empty
      Dim body = String.Empty
      Dim portfolioType = CType(Portfolio.PortfolioTypeID, CommonData.Enums.PortfolioType).ToString()

      If Not String.IsNullOrEmpty(investor.EmailAddress) Then
        Select Case NotificationType
          Case RecurringTradeRequestNotificationType.Submission
            Dim instrumentList As String = ""
            Dim total As String = ""

            For Each detail In RecurringTradeRequest.RecurringTradeRequestDetailList
              instrumentList += "<li> R" & detail.Amount.ToString("F2") & " in " & detail.InstrumentName & "</li>"
            Next

            total = RecurringTradeRequest.RecurringTradeRequestDetailList.Sum(Function(c) c.Amount).ToString("F2")
            subject = "Recurring Trade Order Successful"
            body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommunicationTypes.RecurringTradeOrderSuccessful,
                                                                                     CommunicationPreferenceType.Email, {"FirstName", "UpdatedOrPlaced", "PortfolioType", "Value", "WillIncludeOrIncludes", "InstrumentList"},
                                                                                     {investor.FirstName, If(RecurringTradeRequest.IsNew, "placed", "updated"), portfolioType, total, If(RecurringTradeRequest.IsNew, "will include", "includes"), instrumentList})

          Case RecurringTradeRequestNotificationType.Cancellation
            subject = "Recurring Trade Order Cancelled"
            body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommunicationTypes.RecurringTradeOrderCancelled,
                                                                                     CommunicationPreferenceType.Email, {"FirstName", "PortfolioType"}, {investor.FirstName, portfolioType})
        End Select

        With Email
          .ToEmailAddress = investor.EmailAddress
          .Subject = subject
          .Body = body
          .TrySave(GetType(Singular.Emails.EmailList))
        End With
      End If

    End Sub

#End Region

#Region " Instruments "

    Public Shared Sub UpdateInstrumentListPrices(ByRef InstrumentList As Maintenance.InstrumentList)

      ' Fetch Instrument list from Global and match instruments on Code.
      ' Then update the Prices on Instrument List

      Dim GlobalInstrumentList As GlobalAPI.Instrument.Get_InstrumentList
      GlobalInstrumentList = GlobalAPI.Instrument.GetInstruments

      If Not GlobalInstrumentList Is Nothing AndAlso Not InstrumentList Is Nothing Then
        For Each Instrument In InstrumentList
          With Instrument
            For Each GI In GlobalInstrumentList
              If .InstrumentCode = GI.instrument Then
                .BuyPrice = GI.buy_price
                .SellPrice = GI.sell_price
                Exit For
              End If
            Next
          End With
        Next
        InstrumentList.TrySave()
      End If


    End Sub

#End Region

#Region " KYC DD "

    Public Shared Sub GenerateAndSaveInvestorKYCDDLink(InvestorID As Integer)

      Dim Investor = Investors.Investor.GetInvestor(InvestorID, False)
      Dim WorkflowID = ET.Lib.CommonData.Lists.InvestorTypeList _
        .Where(Function(f) f.InvestorTypeID = Investor.InvestorTypeID).FirstOrDefault().WorkflowID.ToString()

      Dim InsertClientRequest As New InsertClientRequest With {
        .custom_id = InvestorID,
        .given_name = Investor.FirstName,
        .family_name = Investor.Surname,
        .email = Investor.EmailAddress,
        .cell_number = Investor.CellNo
      }

      Dim Client As New KYCDDClient()

      Dim InsertedClient = Client.InsertClient(InsertClientRequest, WorkflowID)

      Investor.ExternalRegistrationID = Guid.Parse(InsertedClient.client_id)

      Investor.TrySave(GetType(Investors.InvestorList))

    End Sub

    Public Shared Sub FetchAndSaveVerifiedDocumentsFromKYCDD(Investor As ET.Lib.Investors.Investor, clientID As Guid)

      Dim Client As New KYCDDClient()
      Dim ClientDocumentsRequest As New ClientDocumentRequest With {
        .client_id = clientID.ToString()
      }

      Dim InvestorDocuments = Client.GetClientDocuments(ClientDocumentsRequest)

      If InvestorDocuments Is Nothing Then
        Web.WebError.LogError("InvestorIntegration", "", "", "InvestorDocuments is nothing", $"InvestorID: {Investor.InvestorID}")
        Exit Sub
      End If

      Dim PotentialDocuments = New List(Of (KYCDDDocument As ResponseModels.Document, Type As CommonData.Enums.DocumentType)) From {
        (InvestorDocuments.identity_document, CommonData.Enums.DocumentType.ID),
        (InvestorDocuments.banking_documents, CommonData.Enums.DocumentType.BankStatement),
        (InvestorDocuments.proof_of_address, CommonData.Enums.DocumentType.ProofOfAddress),
        (InvestorDocuments.proof_of_tax, CommonData.Enums.DocumentType.TaxDocument),
        (InvestorDocuments.cipc_documents, CommonData.Enums.DocumentType.RegistrationDocument),
        (InvestorDocuments.trust_deed, CommonData.Enums.DocumentType.TrustDeed)
      }.Where(Function(t) t.KYCDDDocument IsNot Nothing)

      For Each Doc In PotentialDocuments
        If Not String.IsNullOrEmpty(Doc.KYCDDDocument.client_doc_id) Then
          Dim IsBankDocument = CommonData.Lists.RODocumentTypeBankingList.Any(Function(c) c.DocumentTypeID = Doc.Type)
          DownloadAndSaveKYCDDDocument(
            Doc.KYCDDDocument.link,
            Doc.KYCDDDocument.name,
            Investor,
            Doc.Type,
            IsBankDocument)
        End If
      Next
    End Sub

    Public Shared Sub DownloadAndSaveKYCDDDocument(
      URLPath As String,
      DocName As String,
      Investor As ET.Lib.Investors.Investor,
      DocumentType As CommonData.Enums.DocumentType,
      IsBankDocument As Boolean)

      Try
        Dim FileBytes As Byte()

        Using webClient As New System.Net.WebClient()
          FileBytes = webClient.DownloadData(URLPath)
        End Using

        If FileBytes Is Nothing OrElse FileBytes.Length = 0 Then
          Web.WebError.LogError("InvestorIntegration", "", "", "fileBytes is nothing", URLPath)
          Exit Sub
        End If

        Dim TempDoc As New TemporaryDocument(DocName, FileBytes)

        TempDoc.Document.OverridesModifiedBy = 1
        TempDoc.SaveToDatabase()

        If IsBankDocument Then

          Dim ActiveBankDetail = Investor.InvestorBankDetailList.FirstOrDefault(Function(c) c.OldInd = False)

          If ActiveBankDetail IsNot Nothing Then

            Dim ExistingDoc = InvestorBankDetailDocumentList.GetInvestorBankDetailDocumentList(Investor.IDNo, DocumentType) _
            .FirstOrDefault(Function(c) c.RejectedReason Is Nothing)

            If ExistingDoc Is Nothing OrElse ExistingDoc.DocumentID <> TempDoc.DocumentID Then
              Dim InvestorBankDocument As New Investors.InvestorBankDetailDocument With {
                .DocumentID = TempDoc.DocumentID,
                .DocumentTypeID = DocumentType,
                .CreatedBy = Integer.Parse(System.Configuration.ConfigurationManager.AppSettings("KYCDDUserID"))
              }

              ActiveBankDetail.InvestorBankDetailDocumentList.Add(InvestorBankDocument)
            End If

          End If

        Else
          Dim ExistingDoc = ET.Lib.Investors.InvestorDocumentList.GetInvestorDocumentList(Investor.InvestorID, DocumentType).FirstOrDefault

          If ExistingDoc Is Nothing OrElse ExistingDoc.DocumentID <> TempDoc.DocumentID Then
            Dim InvestorDocument As New Investors.InvestorDocument With {
              .InvestorID = Investor.InvestorID,
              .DocumentID = TempDoc.DocumentID,
              .DocumentName = TempDoc.DocumentName,
              .DocumentTypeID = DocumentType,
              .IsFromKYCDD = True
            }

            Investor.InvestorDocumentList.Add(InvestorDocument)
          End If

        End If
      Catch ex As Exception
        Web.WebError.LogError("InvestorIntegration", "", "", "Error saving document", URLPath)
      End Try
    End Sub

    Public Shared Sub AuthoriseDocumentFromKYCDD(InvestorDocumentID As Integer, AuthType As Integer, RejectReason As String, BranchCode As String, AccNo As String, BankID As Integer)
      Dim cProc As New Singular.CommandProc(
        "UpdProcs.UpdROCallCentreInvestorDocumentList",
        {"@InvestorDocumentID", "@AuthType", "@RejectReason", "@UserID", "@BranchCode", "@AccountNo", "@BankID", "@IsKYCDD"},
        {InvestorDocumentID, AuthType, RejectReason, System.Configuration.ConfigurationManager.AppSettings("KYCDDUserID"), BranchCode, AccNo, BankID, 1})
      cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
      ' TODO: the above proc must be renamed to a proper name in the next PR
      cProc = cProc.Execute
    End Sub

#End Region

#Region " Generic "

    Public Shared Function GetPortfolioObject(guidString As String) As Investors.Portfolio
      Return Investors.PortfolioList.GetPortfolioList(Guid.Parse(guidString)).GetItem(Guid.Parse(guidString))
    End Function

    Public Shared Function GetPortfolioObject(PortfolioTypeID As Integer, InvestorID As Integer) As Investors.Portfolio
      Return Investors.PortfolioList.GetPortfolioList(InvestorID, Nothing).Where(Function(f) f.PortfolioTypeID = PortfolioTypeID).FirstOrDefault
    End Function

    Public Shared Function MarkReadyToInvest(Investor As Investors.Investor) As Boolean

      Try
        If Investor.InvestorStatusID = 8 Then
          Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdInsInvestorStatusHistory]")
          cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
          'cProc.FetchType = CommandProc.FetchTypes.DataRow
          cProc = cProc.Execute()
        Else
          Return False
        End If
      Catch ex As Exception
        Return False
      End Try
      Return True
    End Function

#End Region

#Region " Linked Investors "

    Public Shared Function GetAuthorisedPersonForInvestor(InvestorID As Integer) As ET.Lib.Investors.Investor
      Dim InvestorLink = Investors.InvestorLinkList.GetInvestorLinkList(InvestorID:=InvestorID, IsAuthorisedPerson:=True).FirstOrDefault()

      If InvestorLink Is Nothing Then
        Return Nothing
      Else
        Dim AuthorisedRepresentative = Investors.InvestorList.GetInvestorList(InvestorLink.LinkedInvestorID).FirstOrDefault()
        Return AuthorisedRepresentative
      End If

    End Function

#End Region

#End Region


  End Class

End Namespace