Imports System.Math
Imports ET.Lib.API

Namespace Integration

  Public Class InvestorIntegration

#Region " Methods "

#Region " This Is Me "

    Public Shared Function VerifyFicaDocument(Document As Singular.Documents.Document, DocumentTypeID As Integer) As Object

      Dim TimResponse As Object = Nothing
      Dim Investor = Investors.Investor.GetInvestor()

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
          Dim Document = Documents.Document.GetDocument(Doc.DocumentID)
          Select Case Doc.DocumentTypeID
            Case CommonData.Enums.DocumentType.Identity
              .Add(New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.identity, Document.Document, Document.DocumentName))
            Case CommonData.Enums.DocumentType.ProofOfAddress
              .Add(New ThisIsMeAPI.ThisIsMeFile(ThisIsMeAPI.module.address, Document.Document, Document.DocumentName))
            Case CommonData.Enums.DocumentType.BankStatement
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

          If DocumentTypeID = CommonData.Enums.DocumentType.Identity Then
            'ThisIsMeAPI.AppendIdentityModule()
          ElseIf DocumentTypeID = CommonData.Enums.DocumentType.ProofOfAddress Then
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

    Public Shared Function CreateRecurringTradeRequest(PortfolioTypeID As Integer, DebitOrderDay As Integer, InstrumentID As Integer, Amount As Decimal) As Trades.RecurringTradeRequest
      Try

        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID)

        If Portfolio IsNot Nothing Then

          ' First Find Unsent Recurring Trade Requests
          Dim rtrl = Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(Portfolio.PortfolioID)
          Dim rtr As Trades.RecurringTradeRequest

          If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then

            'Since we dont have any unsent, check for active.. 
            rtrl = Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Portfolio.PortfolioID, True)

            ' Check that there is only one record returned. Otherwise we have a problem.
            If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
              ' No active, so create a new one..
              rtr = Trades.RecurringTradeRequest.NewRecurringTradeRequest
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
            .PortfolioID = Portfolio.PortfolioID
            .DebitOrderDay = DebitOrderDay
            .DebitOrderFrequencyID = CommonData.Enums.DebitOrderFrequency.Monthly


            ' Create Purchase Trade Request
            With rtr.RecurringTradeRequestDetailList
              If .Count > 0 AndAlso Not .Where(Function(f) f.InstrumentID = InstrumentID).FirstOrDefault Is Nothing Then
                ' Update
                Dim Detail = .Where(Function(f) f.InstrumentID = InstrumentID).First
                Detail.Amount = Abs(Amount)

              Else
                ' Add new
                Dim rtrd As Trades.RecurringTradeRequestDetail = .AddNew()
                With rtrd
                  .InstrumentID = InstrumentID
                  .Amount = Abs(Amount)
                End With
                .Add(rtrd)
              End If
            End With

          End With

          Return rtr
        Else
          Return Nothing
        End If
      Catch ex As Exception
        Throw ex
      End Try


    End Function

    Public Shared Function CancelRecurringTradeRequest(PortfolioTypeID As Integer, InstrumentID As Integer) As Trades.RecurringTradeRequest
      Try

        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID)

        If Portfolio IsNot Nothing Then
          ' First Create/find Existing Recurring Trade Requests
          Dim rtrl = Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList(Portfolio.PortfolioID)
          Dim rtr As Trades.RecurringTradeRequest

          If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
            rtrl = Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Portfolio.PortfolioID, True)
            ' Check that there is only one record returned. Otherwise we have a problem.
            If Singular.Misc.IsNullNothingOrEmpty(rtrl) OrElse rtrl.Count = 0 Then
              Return Nothing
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

    Public Shared Function CreatePurchaseTradeRequest(PortfolioTypeID As Integer, InstrumentID As Integer, PaymentMethodID As Integer, Amount As Decimal) As Trades.TradeBatch

      Try

        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID)

        If Portfolio IsNot Nothing Then
          ' First Create/find batch
          Dim tb = Trades.TradeBatch.NewTradeBatch
          With tb

            .PortfolioID = Portfolio.PortfolioID
            .PaymentMethodID = PaymentMethodID
            .TradeTypeID = CommonData.Enums.TradeType.Purchase


            ' Create Purchase Trade Request
            With tb.TradeRequestList
              Dim tr As Trades.TradeRequest = .AddNew()
              With tr
                .ProcessBalanceCheck = False
                .InstrumentID = InstrumentID
                .Amount = Abs(Amount)
              End With
              .Add(tr)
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

    Public Shared Function CreateSaleTradeRequest(PortfolioTypeID As Integer, InstrumentID As Integer, Amount As Decimal, Optional Percentage As Decimal = 0.0) As Trades.TradeBatch

      Singular.Web.WebError.LogError("CreateSaleTradeRequest", "", "Entering function", "", "")
      Try

        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID)

        If Portfolio IsNot Nothing Then
          ' First Create/find batch
          Dim tb = Trades.TradeBatch.NewTradeBatch
          With tb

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
                  .InstrumentID = InstrumentID
                Catch ex As Exception
                  Singular.Web.WebError.LogError("CreateSaleTradeRequest", "", "Exception setting InstrumentID", "", "")
                End Try
                '.NoOfUnits = -Abs(NoOfUnits)
                .Amount = -Abs(Amount)
                .Percentage = Percentage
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

    Public Shared Function CreateSwitchTradeRequest(PortfolioTypeID As Integer, InstrumentID_From As Integer, InstrumentID_To As Integer, Amount As Decimal) As Trades.TradeBatch

      Try


        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID)

        If Portfolio IsNot Nothing Then

          ' First Create/find batch
          Dim tb = Trades.TradeBatch.NewTradeBatch
          With tb

            .PortfolioID = Portfolio.PortfolioID
            .PaymentMethodID = Nothing
            .TradeTypeID = CommonData.Enums.TradeType.Switch

            ' Create Switch Trade Request
            With tb.TradeRequestList
              Dim tr_from As Trades.TradeRequest = .AddNew()
              With tr_from
                Singular.SystemSettings.ResetSettings(Of SystemSettings.CodeFuncAPISettings)()
                .ProcessBalanceCheck = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.CodeFuncAPISettings).ProcessBalanceCheck
                .InstrumentID = InstrumentID_From
                .Amount = -Abs(Amount)
              End With
              .Add(tr_from)

              Dim tr_to As Trades.TradeRequest = .AddNew()
              With tr_to
                .ProcessBalanceCheck = False
                .InstrumentID = InstrumentID_To
                .Amount = Abs(Amount)
              End With
              .Add(tr_to)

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

    Public Shared Function CheckAmountThreshold(GlobalInstrumentBalance As GlobalAPI.Contract.PortfolioBalance.InstrumentBalance, ByRef Amount As Decimal, ByRef NoOfUnits As Decimal) As Boolean

      If Abs(Amount) <= GlobalInstrumentBalance.ValueAvailable AndAlso Abs(Amount) >= (GlobalInstrumentBalance.ValueAvailable * 0.9) Then
        'Amount = 0
        NoOfUnits = -GlobalInstrumentBalance.UnitsAvailable
        Return True
      End If
      Return False

    End Function

    Public Shared Function GetGlobalInstrumentBalance(PortfolioID As Integer, InstrumentID As Integer) As GlobalAPI.Contract.PortfolioBalance.InstrumentBalance

      Dim Investor = Investors.Investor.GetInvestor()
      If Not API.GlobalAPI.Contract.CheckContract(Investor, PortfolioID, False) Then Return Nothing

      Dim Instrument = Maintenance.InstrumentList.GetInstrumentList(InstrumentID).FirstOrDefault
      Dim GlobalBalance = GetInvestorPortfolioBalance(Investor, PortfolioID)
      Dim GlobalInstrumentBalance As GlobalAPI.Contract.PortfolioBalance.InstrumentBalance = Nothing

      If GlobalBalance IsNot Nothing AndAlso GlobalBalance.Instruments.Count > 0 Then
        GlobalInstrumentBalance = GlobalBalance.Instruments.Where(Function(f) If(Instrument.InvestableTypeID = CommonData.Enums.InvestableType.Instrument, f.InstrumentCode = Instrument.InstrumentCode, f.Instrument = Instrument.InstrumentName)).FirstOrDefault
        If GlobalInstrumentBalance Is Nothing Then Singular.Web.WebError.LogError(New Exception("Unable to find GlobalInstrumentBalance for InstrumentID: " & InstrumentID & " for PortfolioID: " & PortfolioID))
      End If

      Return GlobalInstrumentBalance

    End Function

    Public Shared Function CheckReadyToInvest() As Boolean

      'this will only happen when running from the scheduler
      If System.Web.HttpContext.Current Is Nothing AndAlso Singular.Settings.CurrentUserID = 0 Then Return True
      If Debugger.IsAttached Then Return True

      Dim Investor = Investors.Investor.GetInvestor()
      Return (Investor.InvestorStatusID >= CommonData.Enums.InvestorStatus.FICAVerified)

    End Function

    Public Shared Function CheckAvailableBalance_OLD(Investor As Investors.Investor, PortfolioID As Integer, InstrumentID As Integer, Amount As Decimal, NoOfUnits As Decimal) As Boolean

      ' NB!!!! This currently only applies to a sale, if this changes,then we will need to include the Trade type in this function.

      If Not API.GlobalAPI.Contract.CheckContract(Investor, PortfolioID, False) Then Return False

      Dim PendingInstrumentTrades = Trades.ROTradeRequestList.GetROTradeRequestList(PortfolioID, True).Where(Function(f) f.InstrumentID = InstrumentID)
      Dim PendingAmount As Decimal = 0.0
      'Dim PendingUnits As Decimal = 0

      For Each tr In PendingInstrumentTrades
        If tr.Amount < 0 Then
          PendingAmount += tr.Amount
          ' PendingUnits += tr.NoOfUnits
        End If
      Next

      Dim Instrument = Maintenance.InstrumentList.GetInstrumentList(InstrumentID).FirstOrDefault

      Dim GlobalBalance = GetInvestorPortfolioBalance(Investor, PortfolioID)

      Dim GlobalInstrumentBalance As GlobalAPI.Contract.PortfolioBalance.InstrumentBalance

      If GlobalBalance IsNot Nothing AndAlso GlobalBalance.Instruments.Count > 0 Then

        GlobalInstrumentBalance = GlobalBalance.Instruments.Where(Function(f) f.InstrumentCode = Instrument.InstrumentCode).FirstOrDefault

        ' Check the balance is less than the trade threshold before allowing the trade to be processed.
        If GlobalInstrumentBalance IsNot Nothing AndAlso Abs(Amount) <= (GlobalInstrumentBalance.ValueAvailable + PendingAmount) Then
          Return True
        Else
          Return False
        End If

      End If

      Return False

    End Function

#End Region

#Region " Portfolio "

    Public Shared Function GetInvestorPortfolioBalance(Investor As Investors.Investor, PortfolioID As Integer) As GlobalAPI.Contract.PortfolioBalance

      Dim ContractBalances As GlobalAPI.Contract.PortfolioBalance

      Dim PortfolioList = Investors.PortfolioList.GetPortfolioList(Investor.InvestorID)
      Dim Portfolio = PortfolioList.Where(Function(f) f.PortfolioID = PortfolioID).First

      Dim PendingTrades = Trades.ROTradeRequestList.GetROTradeRequestList(PortfolioID, True)

      Dim Instruments = Maintenance.ROInstrumentList.GetROInstrumentList()

      Dim IRR As Decimal = 0

      IRR = GlobalAPI.Contract.GetIRRCalculation(Investor.IDNo, Portfolio.PortfolioTypeID)
      Dim ROTranSummary As Investors.ROTransactionSummaryList

      '' MYSQL Issue Workaround, not sure what should happen if this fails in live.
      Dim NetContributions As Decimal = 0
      Try
        ROTranSummary = Investors.ROTransactionSummaryList.GetROTransactionSummaryList(Investor.IDNo, Portfolio.PortfolioTypeID)
        NetContributions = ROTranSummary.GetNetAmount()
      Catch ex As Exception
        Singular.Web.WebError.LogError(ex, "GetROTransactionSummaryList", "Failed to get Net Contributions Value for Investor ID: " & Investor.IDNo)
        NetContributions = 0.0
      End Try

      '' MYSQL Issue Workaround, not sure what should happen if this fails in live.
      Dim Dividends As Decimal = 0
      Try
        Dividends = Investors.ROPortfolioDistributionList.GetROPortfolioDistributionList(Investor.IDNo, Portfolio.PortfolioTypeID).GetNetAmount()
      Catch ex As Exception
        Singular.Web.WebError.LogError(ex, "GetROPortfolioDistributionList", "Failed to get Dividend value for Investor ID: " & Investor.IDNo)
        Dividends = 0.0
      End Try

      If Not API.GlobalAPI.Contract.CheckContract(Investor, PortfolioID, False) Then
        ContractBalances = New GlobalAPI.Contract.PortfolioBalance
      Else
        ' Get available Balance from Global Take Global's pending trades into account as well.
        ContractBalances = API.GlobalAPI.Contract.GetContractBalances(Investor.IDNo, Portfolio.PortfolioTypeID, Instruments)
      End If

      ContractBalances.IRR = IRR
      ContractBalances.NetContributions = NetContributions
      ContractBalances.Dividends = Dividends
      'Dim links = (From pt In PendingTrades
      '            Where Not String.IsNullOrEmpty(pt.self_link)
      '            Group By pt.self_link Into Group
      '            Select self_link).ToList

      'For Each link In links
      '  Dim amt As Decimal = 0
      '  If API.GlobalAPI.Contributions.PendingDirectDebitTradeDone(link, amt) Then

      '    Dim cmd2 As Singular.CommandProc = Nothing
      '    Dim cmd As New Singular.CommandProc("[CmdProcs].[cmdUpdTradeLinks]")
      '    cmd.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
      '    cmd.Parameters.AddWithValue("@self_link", link)
      '    cmd.CommandType = CommandType.StoredProcedure
      '    cmd.FetchType = Singular.CommandProc.FetchTypes.DataRow
      '    cmd2 = cmd.Execute()

      '    If IsNothing(cmd2) OrElse Singular.Misc.IsNullNothingOrEmpty(cmd2.DataRow(0)) Then
      '      Throw New Exception("Pending Trade links not updated.")
      '    End If

      '    PendingTrades.ClearLinks(link)
      '  Else

      '  End If
      'Next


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
            End With
            ContractBalances.Instruments.Add(iNew)
            ContractBalances.PendingBalance += tr.Amount
          End If
        Next
      End If

      With ContractBalances
        For Each i In ContractBalances.Instruments
          If i.InstrumentCode = Maintenance.InstrumentList.GetInstrumentList(, True, , ).FirstOrDefault.InstrumentCode Then
            .AvailableBalance += -i.ValueAvailable
            .CashAvailable += i.ValueTotal
          End If
        Next

      End With

      Return ContractBalances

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
              Message += String.Format("{0} portfolio was succesfully added. <br/>", portfolioType)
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

    Public Shared Function CreateAndSignPortfolio(Investor As Investors.Investor, PortfolioTypeID As Integer) As Guid

      Dim OTP = Security.Crypto.GenerateOTP()

      If Not IsNothing(Investor) Then

        Dim cProc2 As Singular.CommandProc = Nothing
        Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdCreateAndSignPortfolio]")
        cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
        cProc.Parameters.AddWithValue("@PortfolioTypeID", PortfolioTypeID)
        cProc.CommandType = CommandType.StoredProcedure
        cProc.FetchType = Singular.CommandProc.FetchTypes.DataRow
        cProc2 = cProc.Execute()

        If IsNothing(cProc2) OrElse cProc2.DataRow(0) = "" Then

          Return Guid.Empty
        Else
          Return Guid.Parse(cProc2.DataRow(0))
        End If
      Else

        Return Guid.Empty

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


#End Region


#Region " Correspondence "

    Public Shared Function GenerateVerificationEmailSalt(EmailAddress As String, EmailVerificationTypeID As Integer, Optional PrimaryKeyID As Integer = 0) As String

      'Create Email Verification and return Salt

      Try

        Dim NewSalt = Uri.EscapeDataString(Convert.ToBase64String(Security.Crypto.CreateSalt()))
        Dim EmailVerification = Security.EmailVerification.NewEmailVerification
        With EmailVerification
          .EmailAddress = EmailAddress
          .EmailVerificationTypeID = EmailVerificationTypeID
          .PrimaryKeyID = PrimaryKeyID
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


    Public Shared Function GenerateRegistrationVerification(Registration As Security.Registration) As Boolean
      ' Creates a registration confirmation Email that will be sent by the scheduler.
      Dim Success As Boolean = False
      Try
        If (Registration.OTPTypeId = CommonData.Enums.OTPType.Email) Then
          Dim Salt As String = GenerateVerificationEmailSalt(Registration.EmailAddress, CommonData.Enums.EmailVerificationType.Registration, Registration.RegistrationID)
          Dim RegLink As String
          RegLink = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.CodeFuncAPISettings).RegistrationVerificationURL
          RegLink += Salt

          Dim Email = Singular.Emails.Email.NewEmail
          With Email
            .ToEmailAddress = Registration.EmailAddress
            .Subject = "etfSA Registration Confirmation"
            .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.NewUserActivation, CommonData.Enums.CommunicationPreferenceType.Email, {"ActivationLink", "FirstName"}, {RegLink, Registration.FirstName})

            .SendAndSave()
          End With

          Success = True
        ElseIf (Registration.OTPTypeId = CommonData.Enums.OTPType.Cellphone) Then

          Dim newOTP As String = ""
          While newOTP.Length < 4
            Dim rndChar As Integer = GetRandomCharInt()
            newOTP += rndChar.ToString()
          End While


          Dim OTP As New Security.RegistrationOTP With {
          .OTP = newOTP,
          .RegistrationID = Registration.RegistrationID
          }

          Dim sh As Singular.SaveHelper = OTP.TrySave(GetType(Security.RegistrationOTPList))
          If (sh.Success) Then

            Dim Sms = Singular.SmsSending.Sms.NewSms()
            Sms.Message = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.OTP,
                                                                                             CommonData.Enums.CommunicationPreferenceType.SMS, {"OTP", "DateTime"}, {newOTP, Now.ToString("dd-MM-yyy hh:mm:ss tt")})
            Sms.AddRecipient(Registration.CellNo, Registration.FirstName & " " & Registration.Surname)
            Sms.SendAndSave()

            Success = True
          Else
            Success = False
          End If
        End If

      Catch ex As Exception
        Throw ex
      End Try

      Return Success

    End Function

    Private Shared Function GetRandomCharInt() As Integer

      Dim arr(0) As Byte
      Dim rndCrypt As New System.Security.Cryptography.RNGCryptoServiceProvider
      rndCrypt.GetBytes(arr)
      Return (arr(0) Mod 93 + 33)

    End Function


    Public Shared Function GenerateForgotPasswordEmail(EmailAddress As String) As Boolean

      Dim Success As Boolean = False
      Try
        Dim Salt As String = GenerateVerificationEmailSalt(EmailAddress, CommonData.Enums.EmailVerificationType.ForgotPassword)
        Dim ForgotPasswordLink As String
        ForgotPasswordLink = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.CodeFuncAPISettings).ForgotPasswordURL
        ForgotPasswordLink += Salt

        Dim Email = Singular.Emails.Email.NewEmail
        With Email
          .ToEmailAddress = EmailAddress
          .Subject = "etfSA - Forgot Password"
          .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.ForgotPassword,
                                                                                 CommonData.Enums.CommunicationPreferenceType.Email, {"ResetPasswordLink"}, {ForgotPasswordLink})
          .SendAndSave()
        End With

        Success = True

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
    Public Shared Function SendOTP(Investor As Investors.Investor, Optional CommunicationPreferenceTypeID As Integer = 0, Optional CellNo As String = "") As Boolean

      Dim OTP = Security.Crypto.GenerateOTP()

      If Not IsNothing(Investor) Then

        Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdCreateOTP]")
        cProc.Parameters.AddWithValue("@InvestorID", Investor.InvestorID)
        cProc.Parameters.AddWithValue("@OTP", OTP)
        cProc.Parameters.AddWithValue("@MinutesToExpire", 5) ' Hour to Expire
        cProc.Parameters.AddWithValue("@CommunicationPreferenceTypeID", Singular.Misc.ZeroNothingDBNull(CommunicationPreferenceTypeID))
        cProc.Parameters.AddWithValue("@CellNo", CellNo)
        cProc.CommandType = CommandType.StoredProcedure
        cProc = cProc.Execute()

        If Singular.Misc.IsNullNothing(CommunicationPreferenceTypeID, True) Then
          Dim OTPPreference As Investors.InvestorCommunicationPreference = Investor.InvestorCommunicationPreferenceList.GetItemByType(CommonData.Enums.CommunicationTypes.OTP)
          If OTPPreference Is Nothing Then Return False
          CommunicationPreferenceTypeID = OTPPreference.CommunicationPreferenceTypeID
        End If

        If Not Singular.Misc.IsNullNothing(CommunicationPreferenceTypeID, True) Then
          ' Send OTP

          If CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.Email Then
            'If Investor.OTPMethod = CommonData.Enums.OTPMethod.Email Then
            'Generate Email OTP
            Dim Email = Singular.Emails.Email.NewEmail
            With Email
              .ToEmailAddress = Investor.EmailAddress
              .Subject = "OTP"
              .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.OTP,
                                                                                             CommonData.Enums.CommunicationPreferenceType.Email, {"OTP"}, {OTP})
              .SendAndSave()
            End With

            Return True
          ElseIf CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.SMS Then
            'ElseIf Investor.OTPMethod = CommonData.Enums.OTPMethod.SMS Then
            'Generate SMS OTP

            Dim Sms = Singular.SmsSending.Sms.NewSms()
            Sms.Message = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.OTP,
                                                                                             CommonData.Enums.CommunicationPreferenceType.SMS, {"OTP", "DateTime"}, {OTP, Now.ToString("dd-MM-yyy hh:mm:ss tt")})
            Sms.AddRecipient(Investor.CellNo, Investor.FirstName & " " & Investor.Surname)
            Sms.SendAndSave()

            Return True
          End If

        End If

      End If

      Return False

    End Function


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

        If CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.SMS AndAlso Singular.Misc.IsNullNothingOrEmpty(Investor.CellNo) Then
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

          'Generate SMS OTP
          'Dim OTPType As String = ""
          'OTPType = IIf(CommunicationPreferenceTypeID = CommonData.Enums.CommunicationPreferenceType.Email, "Email", "SMS")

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
            .Size = 100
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
          Dim UpdatedInvestor = Investors.Investor.GetInvestor()
          Dim OTPPreference As Investors.InvestorCommunicationPreference = UpdatedInvestor.InvestorCommunicationPreferenceList.GetItemByType(CommonData.Enums.CommunicationTypes.OTP)
          UpdateInvestorCommunicationPreferences(UpdatedInvestor, OTPPreference.CommunicationPreferenceTypeID)
          UpdatedInvestor.TrySave(GetType(Investors.InvestorList))
        End If

        Return cProc.DataRow(0).ToString

      Else
        Return "Investor Not Found"
      End If

    End Function


    Public Shared Function GetDetailedStatementFromGlobal(Investor As Investors.Investor, PortfolioTypeID As Integer, StartDate As Date, EndDate As Date) As Singular.Documents.Document


      Dim DetailedStatement = Singular.Documents.Document.NewDocument
      'DetailedStatement = Singular.Documents.Document.GetDocument(17)

      'If DetailedStatement Is Nothing Then
      Try
        Dim Portfolio = Integration.InvestorIntegration.GetPortfolioObject(PortfolioTypeID, Investor.InvestorID)

        With Portfolio
          Dim GlobalDoc As Object = GlobalAPI.Statement.GetDetailedStatement(Investor.IDNo, PortfolioTypeID, StartDate, EndDate)
          Select Case Portfolio.PortfolioTypeID
            Case CommonData.Enums.PortfolioTypeID.Normal
              DetailedStatement.DocumentName = "Normal_Statement_" + StartDate.ToString("MMM-yyyy") + ".pdf"
            Case CommonData.Enums.PortfolioTypeID.TaxFree
              DetailedStatement.DocumentName = "TaxFree_Statement_" + StartDate.ToString("MMM-yyyy") + ".pdf"
            Case CommonData.Enums.PortfolioTypeID.RetirementAnnuity
              DetailedStatement.DocumentName = "RetirementAnnuity_Statement_" + StartDate.ToString("MMM-yyyy") + ".pdf"
          End Select
          If IsNothing(GlobalDoc) Then Return Nothing
          DetailedStatement.Document = GlobalDoc

        End With

      Catch ex As Exception
        Throw ex
      End Try
      'End If

      Return DetailedStatement

    End Function


    Public Shared Function GenerateStatementEmails() As Boolean

      Dim Success As Boolean = False
      Try

        Dim StartDate As Date = Singular.Misc.Dates.DateMonthStart(DateAdd(DateInterval.Month, -1, Now))
        Dim EndDate As Date = Singular.Misc.Dates.DateMonthEnd(StartDate)

        Dim InvestorList = Investors.InvestorList.GetInvestorListAll().Where(Function(f) f.InvestorStatusID >= CommonData.Enums.InvestorStatus.ReadyToInvest)
        For Each Investor In InvestorList
          Dim PortfolioList = Investors.PortfolioList.GetPortfolioList(Investor.InvestorID)
          For Each Portfolio In PortfolioList
            Dim DetailedStatement As Singular.Documents.Document

            DetailedStatement = Integration.InvestorIntegration.GetDetailedStatementFromGlobal(Investor, Portfolio.PortfolioTypeID, StartDate, EndDate)
            If Not IsNothing(DetailedStatement) Then
              Dim Email = Singular.Emails.Email.NewEmail
              Dim EmailAttactment = Singular.Emails.EmailAttachment.NewEmailAttachment(DetailedStatement.DocumentName, DetailedStatement.Document)
              With Email
                .Subject = "etfSA Monthly Statement"
                .ToEmailAddress = Investor.EmailAddress
                .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.MonthlyStatement, CommonData.Enums.CommunicationPreferenceType.Email, {""}, {""})
                .EmailAttachmentList.Add(EmailAttactment)

                .TrySave(GetType(Singular.Emails.EmailList))
              End With
            End If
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

#Region " Generic "

    Public Shared Function GetPortfolioObject(guidString As String) As Investors.Portfolio
      Return Investors.PortfolioList.GetPortfolioList(Guid.Parse(guidString)).GetItem(Guid.Parse(guidString))
    End Function

    Public Shared Function GetPortfolioObject(PortfolioTypeID As Integer) As Investors.Portfolio
      Return Investors.PortfolioList.GetPortfolioList().Where(Function(f) f.PortfolioTypeID = PortfolioTypeID).FirstOrDefault
    End Function

    Public Shared Function GetPortfolioObject(PortfolioTypeID As Integer, InvestorID As Integer) As Investors.Portfolio
      Return Investors.PortfolioList.GetPortfolioList(InvestorID, Nothing).Where(Function(f) f.PortfolioTypeID = PortfolioTypeID).FirstOrDefault
    End Function

    Public Shared Function MarkReadyToInvest(Investor As Investors.Investor) As Boolean

      Try
        If Investor.InvestorStatusID = 8 Then
          Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdReadyToInvest]")
          cProc.Parameters.AddWithValue("@InvestorID", Security.ETWebSecurity.CurrentIdentity.InvestorID)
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


#End Region


  End Class

End Namespace