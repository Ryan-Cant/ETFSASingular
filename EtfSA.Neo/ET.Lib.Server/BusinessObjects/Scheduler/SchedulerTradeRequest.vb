' Generated 26 Feb 2016 08:50 - Singular Systems Object Generator Version 2.2.677
Imports ET.Api.Models
Imports ET.Lib.API.GlobalAPI
Imports ET.Lib.API.GlobalAPI.Models.AggregatePortfolio
Imports ET.Lib.Trades

Namespace Scheduler

  <Serializable()>
  Public Class SchedulerTradeRequest
    Inherits SingularBusinessBase(Of SchedulerTradeRequest)

#Region " Business Methods "

    Private mInvestorList As Investors.InvestorList = Investors.InvestorList.NewInvestorList
    Public ReadOnly Property Investor(InvestorID As Integer) As Investors.Investor
      Get
        Dim obj = mInvestorList.Where(Function(f) f.InvestorID = InvestorID).FirstOrDefault
        If obj Is Nothing Then
          obj = Investors.Investor.GetInvestor(InvestorID)
          mInvestorList.Add(obj)
        End If
        Return obj
      End Get
    End Property

    Private mPortfolioList As Investors.PortfolioList = Investors.PortfolioList.NewPortfolioList
    Public ReadOnly Property Portfolio(InvestorID As Integer, PortfolioID As Integer) As Investors.Portfolio
      Get
        Dim obj = mPortfolioList.Where(Function(f) f.PortfolioID = PortfolioID).FirstOrDefault
        If obj Is Nothing Then
          obj = Investors.Portfolio.GetPortfolio(InvestorID, PortfolioID)
          mPortfolioList.Add(obj)
        End If
        Return obj
      End Get
    End Property

    Public Sub SubmitTradesToGlobal(Optional WriteProgress As Action(Of String) = Nothing)

      'TODO: If there have been any bank detail changes today then update any affected recurring contributions

      SubmitPurchases(WriteProgress)
      SubmitSales(WriteProgress)
      SubmitSwitches(WriteProgress)
      SubmitRecurringContributions(WriteProgress)

    End Sub

    Private Sub ProcessBankAccountChanges(Optional WriteProgress As Action(Of String) = Nothing)

      Dim list = Trades.ROBankDetailsChangedOnDateList.GetROBankDetailsChangedOnDateList(Now.Date)
      For Each item In list
        Dim i = Investor(item.InvestorID)
        Dim PL = Investors.PortfolioList.GetPortfolioList(i.InvestorID)
        For Each p In PL
          'Dim TaxFreeInd = CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID).TaxFree
          'Dim c = API.GlobalAPI.Contract.GetContract(i.IDNo, TaxFreeInd)
          'Dim recs = c.links("")

          Dim RTRL = RecurringTradeRequestList.GetRecurringTradeRequestList(p.PortfolioID, True, i.InvestorID)
          Dim RTRL_New = RecurringTradeRequestList.NewRecurringTradeRequestList()
          For Each rtr In RTRL
            rtr.EndDate = Now

            Dim rtr_new = ET.Lib.Trades.RecurringTradeRequest.NewRecurringTradeRequest(rtr)
            RTRL_New.Add(rtr_new)

          Next
          RTRL.Save()
          RTRL_New.Save()

        Next
      Next

    End Sub

    Private Sub SubmitPurchases(Optional WriteProgress As Action(Of String) = Nothing)

      Dim PurchaseList = TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Purchase)

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} purchases", PurchaseList.Count))

      For Each purchase In PurchaseList
        Try

          Dim portfolio = Investors.Portfolio.GetPortfolio(purchase.InvestorID, purchase.PortfolioID)
          Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
          Dim WasAdded = False
          Dim contract As Contract.ContractSummary = Nothing
          If Not API.GlobalAPI.Contract.CheckContract(investor, portfolio, True, WasAdded, contract) Then

            'this will check if the person exists and then if the contract exists. If either do not exist they will be added
            purchase.CancelledDateTime = Now
            purchase.CancelledReason = "Unable to create contract"
          Else
            ' This is to ensure that we give some time between submitting trades after creating the contract. (It will not run immediately after creating the contract.)
            If Not WasAdded Then
              Dim pm = CommonData.Lists.ROPaymentMethodList.GetItem(purchase.PaymentMethodID)
              Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
              Dim InvestorBankDetailList = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd)
              Dim InvestorBankDetail = InvestorBankDetailList.OrderByDescending(Function(c) c.ThirdPartyInd).FirstOrDefault
              'get's the unique ID from Global. If the bank detail hasn't ever been submitted this will submit it as well
              Dim bank_oid As String = Banks.GetBankAccountOID(contract, InvestorBankDetail, investor, Not InvestorBankDetail.ThirdPartyInd)

              If InvestorBankDetail.ThirdPartyInd AndAlso bank_oid = "" Then

                Dim Email As New Emails.Email With {
                  .ToEmailAddress = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).AlertEmailAddresses,
                  .Subject = "3rd party banking details don't exist at TAU/WP",
                  .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.ThirdPartyBankDetailDontExistTAU, CommonData.Enums.CommunicationPreferenceType.Email, {"InvestorName"}, {investor.FirstName + " " + investor.Surname})
                }
                Email.TrySave(GetType(Emails.EmailList))

                Continue For
              End If

              Select Case purchase.PaymentMethodID
                Case Enums.PaymentMethod.DirectDebit
                  Dim PurchaseQuery = From trade In purchase.TradeRequestList
                                      Join instrument In CommonData.Lists.InstrumentList On instrument.InstrumentID Equals trade.InstrumentID
                                      Select New With {.Instrument = instrument,
                                                     .InstrumentID = instrument.InstrumentID,
                                                     .Amount = trade.Amount}
                  'process the direct debit purchases
                  Dim TotalAmount = PurchaseQuery.Sum(Function(f) f.Amount)
                  Dim InstrumentAmounts = (From p In PurchaseQuery
                                           Select p.InstrumentID, p.Amount).ToDictionary(Function(f) f.InstrumentID, Function(f) Math.Round(CDec(f.Amount) / TotalAmount * 100, 2))
                  Dim TotalAmountSplit As Decimal = InstrumentAmounts.Sum(Function(f) f.Value)
                  If TotalAmountSplit <> 100 Then
                    Dim max = InstrumentAmounts.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
                    InstrumentAmounts(max) += (100 - TotalAmountSplit)
                  End If

                  Dim self_link As String = ""
                  Dim FailedReason As String = ""
                  API.GlobalAPI.Contributions.PostLumpSumContribution(investor.IDNo, portfoliotype.TaxFree, TotalAmount, pm.PaymentMethodName, InstrumentAmounts, portfolio.PortfolioTypeID, bank_oid, FailedReason, self_link)
                  For Each tr In purchase.TradeRequestList
                    tr.self_link = self_link
                    If Not String.IsNullOrEmpty(FailedReason) Then
                      tr.CancelledDateTime = Now
                      purchase.CancelledDateTime = Now
                    End If
                    tr.CancelledReason = FailedReason
                    purchase.CancelledReason = FailedReason
                  Next
                  If Not purchase.CancelledDateTime.HasValue Then purchase.MarkAsSent()

                Case Enums.PaymentMethod.EFT
                  For Each tr In purchase.TradeRequestList
                    Dim instrument = CommonData.Lists.InstrumentList.GetItem(tr.InstrumentID)
                    Dim self_link As String = ""
                    Dim FailedReason As String = ""
                    If API.GlobalAPI.Contributions.PostLumpSumContribution(investor.IDNo, portfoliotype.TaxFree, tr.Amount, pm.PaymentMethodName,
                                                                         New Dictionary(Of Integer, Decimal) From {{instrument.InstrumentID, 100.0}}, portfolio.PortfolioTypeID, "", FailedReason, self_link) Then

                      tr.self_link = self_link
                      purchase.MarkAsSent()
                    Else
                      tr.CancelledDateTime = Now
                      tr.CancelledReason = FailedReason
                      purchase.CancelledDateTime = Now
                      purchase.CancelledReason = FailedReason
                    End If
                  Next
              End Select
            End If
          End If
        Catch ex As Exception
          purchase.CancelledReason = String.Format("See WebErrors, ErrorID: {0}", Singular.Web.WebError.LogError(ex))
          purchase.CancelledDateTime = Now
        Finally
          PurchaseList.Save()
        End Try
      Next

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} purchases", PurchaseList.Count))

    End Sub

    Private Sub SubmitRecurringContributions(Optional WriteProgress As Action(Of String) = Nothing)

      Dim RecurringTradeRequestList = Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList()
      Dim RecurringTradeRequestList_Active = Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Nothing, False)
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} recurring purchases", RecurringTradeRequestList.Count))

      For Each rtr In RecurringTradeRequestList_Active
        Dim p = Me.Portfolio(rtr.InvestorID, rtr.PortfolioID)
        Dim i = Me.Investor(p.InvestorID)
        Dim pt = CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID)
        Dim forceCancellation As Boolean = False

        Dim doCancel = Contributions.CancelRecurringContribution(i.IDNo, pt.PortfolioTypeID, forceCancellation)

        If doCancel OrElse forceCancellation Then
          rtr.CancelSubmittedDateTime = Now
        End If
      Next

      RecurringTradeRequestList_Active.TrySave()

      For Each rtr In RecurringTradeRequestList
        Try
          If rtr.RecurringTradeRequestDetailList.Count = 0 Then
            'do nothing, just cancel the old one
          Else
            Dim p = Me.Portfolio(rtr.InvestorID, rtr.PortfolioID)
            Dim i = Me.Investor(p.InvestorID)
            Dim pt = CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID)
            Dim banklist = i.InvestorBankDetailList.Where(Function(f) Not f.OldInd)
            Dim bank = banklist.OrderByDescending(Function(c) c.ThirdPartyInd).FirstOrDefault

            Dim WasAdded = False
            Dim contract As Contract.ContractSummary = Nothing
            If Not API.GlobalAPI.Contract.CheckContract(i, p, True, WasAdded, contract) Then
              'this will check if the person exists and then if the contract exists. If either do not exist they will be added
              rtr.CancelSubmittedDateTime = Now
            Else
              ' This is to ensure that we give some time between submitting trades after creating the contract. (It will not run immediatly after creating the contract.)
              If Not WasAdded Then

                Dim TotalAmount = rtr.RecurringTradeRequestDetailList.Sum(Function(f) f.Amount)
                Dim InstrumentAmounts = (From rtrd In rtr.RecurringTradeRequestDetailList
                                         Join ins In CommonData.Lists.InstrumentList On rtrd.InstrumentID Equals ins.InstrumentID
                                         Select ins.InstrumentID, rtrd.Amount).ToDictionary(Function(f) f.InstrumentID, Function(f) Math.Round(CDec(f.Amount) / TotalAmount * 100, 2))

                Dim TotalAmountSplit As Decimal = InstrumentAmounts.Sum(Function(f) f.Value)
                If TotalAmountSplit <> 100 Then
                  Dim max = InstrumentAmounts.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
                  InstrumentAmounts(max) += (100 - TotalAmountSplit)
                End If

                Dim bank_oid As String = Banks.GetBankAccountOID(contract, bank, i, Not bank.ThirdPartyInd)

                If bank.ThirdPartyInd AndAlso bank_oid = "" Then

                  Dim Email As New Emails.Email With {
                    .ToEmailAddress = Singular.SystemSettings.GetSystemSetting(Of SystemSettings.GeneralSettings).AlertEmailAddresses,
                    .Subject = "3rd party banking details don't exist at TAU/WP",
                    .Body = CommonData.Lists.CommunicationTypeList.GetMessageFromTemplates(CommonData.Enums.CommunicationTypes.ThirdPartyBankDetailDontExistTAU, CommonData.Enums.CommunicationPreferenceType.Email, {"InvestorName"}, {i.FirstName + " " + i.Surname})
                  }
                  Email.TrySave(GetType(Emails.EmailList))

                  Continue For
                End If


                Dim StartDate As Date = New Date(rtr.StartDate.Value.Year, rtr.StartDate.Value.Month, rtr.DebitOrderDay)
                While StartDate < Now
                  StartDate = StartDate.AddMonths(1)
                End While
                Contributions.PostRecurringContribution(i.IDNo, pt.TaxFree, TotalAmount, StartDate, InstrumentAmounts, bank_oid, p.PortfolioTypeID)
                rtr.MarkAsSent()
              End If
            End If
          End If

        Catch ex As Exception
          If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Error Submitting recurring purchases. ({0})", Singular.Debug.RecurseExceptionMessage(ex)))
          If WriteProgress IsNot Nothing Then WriteProgress(ex.StackTrace)
          'TODO fill in cancel reason and datetime
        Finally
          RecurringTradeRequestList.Save()
        End Try
      Next

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} recurring purchases", RecurringTradeRequestList.Count))


    End Sub

    Private Sub SubmitSales(Optional WriteProgress As Action(Of String) = Nothing)

      Dim SaleList = Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Withdrawal)
      'Need to check if the SaleList has any TradeBatches that contain trade with mixed instrument types.
      'If there are mixed instrument types then they need to be separated into a new TradeBatch
      SaleList = CreateUniqueTradeForSalesBatchByInvestableType(SaleList)

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} sales", SaleList.Count))
      For Each sale In SaleList
        Try
          'Single is used so that if there is more than one instrument type in the trade requests then an exception is thrown
          'The process above should always ensure this never happens
          Dim InvestableType = CType((From tr In sale.TradeRequestList
                                      Join i In CommonData.Lists.InstrumentList On tr.InstrumentID Equals i.InstrumentID
                                      Group By i.InvestableTypeID Into Group
                                      Select InvestableTypeID).Single, CommonData.Enums.InvestableType)

          Dim portfolio = Investors.Portfolio.GetPortfolio(sale.InvestorID, sale.PortfolioID)
          Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
          Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
          Dim bank = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd AndAlso Not f.ThirdPartyInd).FirstOrDefault

          Dim contract As Contract.ContractSummary = API.GlobalAPI.Contract.GetContractSummary(investor.IDNo, portfolio.PortfolioTypeID)
          Dim bank_oid As String = Banks.GetBankAccountOID(contract, bank, investor, True)

          If InvestableType = CommonData.Enums.InvestableType.ModelPortfolio Then
            For Each tr In sale.TradeRequestList
              Dim modelPortfolioInstrument = CommonData.Lists.InstrumentList.GetItem(tr.InstrumentID)
              Dim apva = AggregatePortfolioValueAvailableModel.GetAggregatePortfolioValueAvailableModel(contract.id)
              'sale amounts are negative so we need to turn in to a positive
              Dim dict = apva.CalculateSaleSplits(modelPortfolioInstrument.InstrumentName, tr)

              Dim self_link As String = ""
              API.GlobalAPI.Withdrawals.PostWithdrawal(investor.IDNo, portfolio.PortfolioTypeID, Now, tr.Amount, bank_oid, dict, New List(Of Tuple(Of Maintenance.Instrument, Decimal))(), modelPortfolioInstrument, self_link)
              tr.self_link = self_link

            Next
          Else
            'process for 'Normal' instrument types
            Dim TotalAmount = sale.TradeRequestList.Sum(Function(f) f.Amount)
            Dim InstrumentAmounts = (From s In sale.TradeRequestList
                                     Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                     Where s.NoOfUnits = 0
                                     Select New Tuple(Of Maintenance.Instrument, Decimal, Decimal)(ins, Math.Abs(s.Amount), 0)).ToList

            'we will only have items in the list if the trade submitted is greater than 90% of the holding
            Dim InstrumentQuantities = (From s In sale.TradeRequestList
                                        Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                        Where s.NoOfUnits <> 0
                                        Select New Tuple(Of Maintenance.Instrument, Decimal)(ins, Math.Abs(s.NoOfUnits))).ToList

            Dim self_link As String = ""
            API.GlobalAPI.Withdrawals.PostWithdrawal(investor.IDNo, portfolio.PortfolioTypeID, Now, TotalAmount, bank_oid, InstrumentAmounts, InstrumentQuantities, Nothing, self_link)
            For Each tr In sale.TradeRequestList
              tr.self_link = self_link
            Next
          End If

          sale.MarkAsSent()
        Catch ex As Exception
          sale.CancelledReason = String.Format("See WebErrors, ErrorID: {0}", Singular.Web.WebError.LogError(ex))
          sale.CancelledDateTime = Now
        Finally
          SaleList.Save()
        End Try
      Next

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} sales", SaleList.Count))

    End Sub



    Private Sub SubmitSwitches(Optional WriteProgress As Action(Of String) = Nothing)

      Dim SwitchList = Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Switch)

      'Need to check if the SaleList has any TradeBatches that contain trade with mixed instrument types.
      'If there are mixed instrument types then they need to be separated into a new TradeBatch
      SwitchList = CreateUniqueTradeForSalesBatchByInvestableType(SwitchList)

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} switches", SwitchList.Count))
      For Each switch In SwitchList
        Try
          Dim TotalAmount = switch.TradeRequestList.Sum(Function(f) f.Amount)
          Dim TotalAmountBuy = switch.TradeRequestList.Where(Function(f) f.Amount > 0).Sum(Function(f) f.Amount)
          Dim TotalUnitsSell = switch.TradeRequestList.Where(Function(f) f.NoOfUnits < 0).Sum(Function(f) f.NoOfUnits)
          If TotalAmount <> 0 AndAlso Not TotalUnitsSell < 0 Then
            switch.CancelledDateTime = Now
            switch.CancelledReason = "Switches must sum to zero. Total instrument amount to 'sell' must equal instrument amount to 'buy'"
            Continue For
          End If

          Dim portfolio = Investors.Portfolio.GetPortfolio(switch.InvestorID, switch.PortfolioID)
          Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
          Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
          Dim bank = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault

          Dim InstrumentAmountSell As List(Of Tuple(Of Maintenance.Instrument, Decimal, Decimal)) = Nothing

          Dim InvestableType_Sale = CType((From tr In switch.TradeRequestList
                                           Join i In CommonData.Lists.InstrumentList On tr.InstrumentID Equals i.InstrumentID
                                           Where tr.Amount < 0
                                           Group By i.InvestableTypeID Into Group
                                           Select InvestableTypeID).Single, CommonData.Enums.InvestableType)

          Dim InstrumentUnitsSell_Instrument As List(Of Tuple(Of Maintenance.Instrument, Decimal)) = Nothing
          Dim modelPortfolioInstrument As Maintenance.Instrument = Nothing
          If InvestableType_Sale = CommonData.Enums.InvestableType.ModelPortfolio Then
            Dim tr = switch.TradeRequestList.Single(Function(f) f.Amount < 0)
            modelPortfolioInstrument = CommonData.Lists.InstrumentList.GetItem(tr.InstrumentID)
            Dim contract As Contract.ContractSummary = API.GlobalAPI.Contract.GetContractSummary(investor.IDNo, portfolio.PortfolioTypeID)
            Dim apva = AggregatePortfolioValueAvailableModel.GetAggregatePortfolioValueAvailableModel(contract.id)
            'sale amounts are negative so we need to turn in to a positive
            InstrumentAmountSell = apva.CalculateSaleSplits(modelPortfolioInstrument.InstrumentName, tr)
          Else
            InstrumentAmountSell = (From s In switch.TradeRequestList
                                    Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                    Where s.Amount < 0 And s.NoOfUnits = 0
                                    Select New Tuple(Of Maintenance.Instrument, Decimal, Decimal)(ins, s.Amount, 0)).ToList

            InstrumentUnitsSell_Instrument = (From s In switch.TradeRequestList
                                              Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                              Where s.NoOfUnits < 0
                                              Select New Tuple(Of Maintenance.Instrument, Decimal)(ins, s.NoOfUnits)).ToList
          End If

          Dim InstrumentAmountBuy = (From s In switch.TradeRequestList
                                     Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                     Where s.Amount > 0
                                     Select ins.InstrumentID, s.Amount).ToDictionary(Function(f) f.InstrumentID, Function(f) Math.Round(CDec(f.Amount) / TotalAmountBuy * 100, 2))

          Dim TotalAmountSplit As Decimal = InstrumentAmountBuy.Sum(Function(f) f.Value)
          If TotalAmountSplit <> 100 Then
            Dim max = InstrumentAmountBuy.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
            InstrumentAmountBuy(max) += 100 - TotalAmountSplit
          End If

          Dim self_link As String = ""
          API.GlobalAPI.Switch.PostSwitch(
            investor.IDNo,
            portfolio.PortfolioTypeID,
            InstrumentAmountBuy,
            InstrumentAmountSell,
            InstrumentUnitsSell_Instrument,
            modelPortfolioInstrument,
            self_link)

          For Each tr In switch.TradeRequestList
            tr.self_link = self_link
          Next

          switch.MarkAsSent()

        Catch ex As Exception
          switch.CancelledReason = String.Format("See WebErrors, ErrorID: {0}", Singular.Web.WebError.LogError(ex))
          switch.CancelledDateTime = Now
        Finally
          SwitchList.Save()
        End Try
      Next
      SwitchList.Save()
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} switches", SwitchList.Count))

    End Sub

    Private Shared Function CreateUniqueTradeForSalesBatchByInvestableType(List As TradeBatchList) As TradeBatchList

      'Need to check if the SaleList has any TradeBatches that contain trade with mixed instrument types.
      'If there are mixed instrument types then they need to be separated into a new TradeBatch
      Dim TradeBatchInvestableTypes = From tb In List
                                      From tr In tb.TradeRequestList
                                      Join i In CommonData.Lists.InstrumentList On tr.InstrumentID Equals i.InstrumentID
                                      Where tr.NoOfUnits < 0
                                      Group By tb.TradeBatchID, i.InvestableTypeID Into Count
                                      Where Count > 1
                                      Select TradeBatchID, InvestableTypeID, Count

      For Each item In TradeBatchInvestableTypes
        Dim tradeBatch = List.Where(Function(f) f.TradeBatchID = item.TradeBatchID).FirstOrDefault
        Dim newTradeBatch As TradeBatch = Nothing
        For Each tradeRequest In tradeBatch.TradeRequestList
          Dim i As Maintenance.Instrument = CommonData.Lists.InstrumentList.GetItem(tradeRequest.InstrumentID)
          If i.InvestableTypeID = CommonData.Enums.InvestableType.ModelPortfolio Then
            newTradeBatch = List.AddNew
            tradeBatch.CopyDetails(newTradeBatch)
            tradeRequest.ChangeParentTradeBatch(newTradeBatch)
          End If
        Next
      Next
      If List.IsDirty Then List = List.Save
      Return List

    End Function

#End Region

#Region " Data Access "

    Public Shared Function NewSchedulerTradeRequest() As SchedulerTradeRequest

      Return New SchedulerTradeRequest()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region


  End Class

End Namespace