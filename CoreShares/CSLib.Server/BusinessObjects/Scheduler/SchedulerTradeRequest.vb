' Generated 26 Feb 2016 08:50 - Singular Systems Object Generator Version 2.2.677
Imports CSLib.Trades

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

      'If there have been any bank detail changes today then update any affected recurring contributions
      ProcessBankAccountChanges(WriteProgress)

      SubmitPurchases(WriteProgress)
      SubmitRecurringContributions(WriteProgress)
      SubmitSales(WriteProgress)
      SubmitSwitches(WriteProgress)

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

            Dim rtr_new = RecurringTradeRequest.NewRecurringTradeRequest(rtr)
            RTRL_New.Add(rtr_new)

          Next
          RTRL.Save()
          RTRL_New.Save()

        Next
      Next

    End Sub

    Private Sub SubmitPurchases(Optional WriteProgress As Action(Of String) = Nothing)

      Dim PurchaseList = CSLib.Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Purchase)

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} purchases", PurchaseList.Count))

      For Each purchase In PurchaseList
        Try

          Dim portfolio = Investors.Portfolio.GetPortfolio(purchase.InvestorID, purchase.PortfolioID)
          Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
          Dim WasAdded = False
          Dim contract As CSLib.API.GlobalAPI.Contract.Get_ContractSummary = Nothing
          If Not CSLib.API.GlobalAPI.Contract.CheckContract(investor, portfolio, True, WasAdded, contract) Then

            'this will check if the person exists and then if the contract exists. If either do not exist they will be added
            purchase.CancelledDateTime = Now
            purchase.CancelledReason = "Unable to create contract"
          Else
            ' This is to ensure that we give some time between submitting trades after creating the contract. (It will not run immediatly after creating the contract.)
            If Not WasAdded Then
              Dim pm = CommonData.Lists.ROPaymentMethodList.GetItem(purchase.PaymentMethodID)
              Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
              Dim InvestorBankDetail = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault
              'get's the unique ID from Global. If the bank detail hasn't ever been submitted this will submit it as well
              Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccountOID(contract, InvestorBankDetail, investor, True)
              Select Case purchase.PaymentMethodID
                Case CommonData.Enums.PaymentMethod.DirectDebit
                  Dim PurchaseQuery = From trade In purchase.TradeRequestList
                                      Join instrument In CommonData.Lists.InstrumentList On instrument.InstrumentID Equals trade.InstrumentID
                                      Select New With {.Instrument = instrument,
                                                       .InstrumentCode = instrument.InstrumentCode,
                                                       .Amount = trade.Amount}
                  'process the direct debit puchases
                  Dim TotalAmount = PurchaseQuery.Sum(Function(f) f.Amount)
                  Dim InstrumentAmounts = (From p In PurchaseQuery
                                           Select p.InstrumentCode, p.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Round(CDec(f.Amount) / TotalAmount * 100, 2))

                  Dim TotalAmountSplit As Decimal = InstrumentAmounts.Sum(Function(f) f.Value)
                  If TotalAmountSplit <> 100 Then
                    Dim max = InstrumentAmounts.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
                    InstrumentAmounts(max) += (100 - TotalAmountSplit)
                  End If


                  Dim self_link As String = ""
                  Dim FailedReason As String = ""
                  API.GlobalAPI.Contributions.PostLumpSumContribution(investor.IDNo, portfoliotype.TaxFree, TotalAmount, pm.PaymentMethod, InstrumentAmounts, portfolio.PortfolioTypeID, bank_oid, FailedReason, self_link)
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

                Case CommonData.Enums.PaymentMethod.EFT
                  For Each tr In purchase.TradeRequestList
                    Dim instrument = CommonData.Lists.InstrumentList.GetItem(tr.InstrumentID)
                    Dim self_link As String = ""
                    Dim FailedReason As String = ""
                    If API.GlobalAPI.Contributions.PostLumpSumContribution(investor.IDNo, portfoliotype.TaxFree, tr.Amount, pm.PaymentMethod,
                                                                           New Dictionary(Of String, Decimal) From {{instrument.InstrumentCode, 100.0}}, portfolio.PortfolioTypeID, "", FailedReason, self_link) Then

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
          purchase.CancelledReason = ex.Message
          purchase.CancelledDateTime = Now
        Finally
          PurchaseList.Save()
        End Try
      Next

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} purchases", PurchaseList.Count))

    End Sub

    Private Sub SubmitRecurringContributions(Optional WriteProgress As Action(Of String) = Nothing)

      Dim RecurringTradeRequestList = CSLib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList()
      Dim RecurringTradeRequestList_Active = CSLib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Nothing, False)
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} recurring purchases", RecurringTradeRequestList.Count))

      For Each rtr In RecurringTradeRequestList_Active
        Dim p = Me.Portfolio(rtr.InvestorID, rtr.PortfolioID)
        Dim i = Me.Investor(p.InvestorID)
        Dim pt = CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID)
        CSLib.API.GlobalAPI.Contributions.CancelRecurringContribution(i.IDNo, pt.TaxFree)
        rtr.CancelSubmittedDateTime = Now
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
            Dim bank = i.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault

            Dim WasAdded = False
            Dim contract As CSLib.API.GlobalAPI.Contract.Get_ContractSummary = Nothing
            If Not CSLib.API.GlobalAPI.Contract.CheckContract(i, p, True, WasAdded, contract) Then
              'this will check if the person exists and then if the contract exists. If either do not exist they will be added
              rtr.CancelSubmittedDateTime = Now
            Else
              ' This is to ensure that we give some time between submitting trades after creating the contract. (It will not run immediatly after creating the contract.)
              If Not WasAdded Then

                Dim TotalAmount = rtr.RecurringTradeRequestDetailList.Sum(Function(f) f.Amount)
                Dim InstrumentAmounts = (From rtrd In rtr.RecurringTradeRequestDetailList
                                         Join ins In CommonData.Lists.InstrumentList On rtrd.InstrumentID Equals ins.InstrumentID
                                         Select ins.InstrumentCode, rtrd.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Round(CDec(f.Amount) / TotalAmount * 100, 2))

                Dim TotalAmountSplit As Decimal = InstrumentAmounts.Sum(Function(f) f.Value)
                If TotalAmountSplit <> 100 Then
                  Dim max = InstrumentAmounts.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
                  InstrumentAmounts(max) += (100 - TotalAmountSplit)
                End If

                'Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccount(bank, i, True).id
                'Dim contract As CSLib.API.GlobalAPI.Contract.Get_Contract = CSLib.API.GlobalAPI.Contract.GetContract(i.IDNo, CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID).TaxFree)
                Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccountOID(contract, bank, i, True)

                Dim StartDate As Date = New Date(rtr.StartDate.Value.Year, rtr.StartDate.Value.Month, rtr.DebitOrderDay)
                While StartDate < Now
                  StartDate = StartDate.AddMonths(1)
                End While
                CSLib.API.GlobalAPI.Contributions.PostRecurringContribution(i.IDNo, pt.TaxFree, TotalAmount, StartDate, InstrumentAmounts, bank_oid, p.PortfolioTypeID)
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

      Dim SaleList = CSLib.Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Withdrawal)
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} sales", SaleList.Count))
      For Each sale In SaleList
        Try

          Dim portfolio = Investors.Portfolio.GetPortfolio(sale.InvestorID, sale.PortfolioID)
          Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
          Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
          Dim bank = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault

          'Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccount(bank, investor, True).id
          Dim contract As CSLib.API.GlobalAPI.Contract.Get_ContractSummary = CSLib.API.GlobalAPI.Contract.GetContractSummary(investor.IDNo, CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID).TaxFree)
          Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccountOID(contract, bank, investor, True)

          Dim TotalAmount = sale.TradeRequestList.Sum(Function(f) f.Amount)
          Dim InstrumentAmounts = (From s In sale.TradeRequestList
                                   Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                   Where s.NoOfUnits = 0
                                   Select ins.InstrumentCode, s.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Abs(f.Amount))

          'we will only have items in the list if the trade submitted is greater than 90% of the holding
          Dim InstrumentQuantities = (From s In sale.TradeRequestList
                                      Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                      Where s.NoOfUnits <> 0
                                      Select ins.InstrumentCode, s.NoOfUnits).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Abs(f.NoOfUnits))


          'Dim TotalAmountSplit As Decimal = InstrumentAmounts.Sum(Function(f) f.Value)
          'If TotalAmountSplit <> 100 Then
          '  Dim max = InstrumentAmounts.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
          '  InstrumentAmounts(max) += (100 - TotalAmountSplit)
          'End If
          Dim self_link As String = ""
          API.GlobalAPI.Withdrawals.PostWithdrawal(investor.IDNo, portfoliotype.TaxFree, Now, TotalAmount, bank_oid, InstrumentAmounts, InstrumentQuantities, self_link)
          For Each tr In sale.TradeRequestList
            tr.self_link = self_link
          Next

          sale.MarkAsSent()
        Catch ex As Exception
          sale.CancelledReason = ex.Message
          sale.CancelledDateTime = Now
        Finally
          SaleList.Save()
        End Try
      Next

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} sales", SaleList.Count))

    End Sub

    Private Sub SubmitSwitches(Optional WriteProgress As Action(Of String) = Nothing)

      Dim SwitchList = CSLib.Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Switch)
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

          Dim InstrumentAmountSell = (From s In switch.TradeRequestList
                                      Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                      Where s.Amount < 0 And s.NoOfUnits = 0
                                      Select ins.InstrumentCode, s.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) f.Amount)

          Dim InstrumentUnitsSell = (From s In switch.TradeRequestList
                                     Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                     Where s.NoOfUnits < 0
                                     Select ins.InstrumentCode, s.NoOfUnits).ToDictionary(Function(f) f.InstrumentCode, Function(f) f.NoOfUnits)

          Dim InstrumentAmountBuy = (From s In switch.TradeRequestList
                                     Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                     Where s.Amount > 0
                                     Select ins.InstrumentCode, s.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Round(CDec(f.Amount) / TotalAmountBuy * 100, 2))
          Dim TotalAmountSplit As Decimal = InstrumentAmountBuy.Sum(Function(f) f.Value)
          If TotalAmountSplit <> 100 Then
            Dim max = InstrumentAmountBuy.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
            InstrumentAmountBuy(max) += (100 - TotalAmountSplit)
          End If

          Dim self_link As String = ""
          API.GlobalAPI.Switch.PostSwitch(investor.IDNo, portfoliotype.TaxFree, InstrumentAmountBuy, InstrumentAmountSell, InstrumentUnitsSell, self_link)
          For Each tr In switch.TradeRequestList
            tr.self_link = self_link
          Next
          switch.MarkAsSent()
        Catch ex As Exception
          switch.CancelledReason = ex.Message
          switch.CancelledDateTime = Now
        Finally
          SwitchList.Save()
        End Try
      Next
      SwitchList.Save()
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} switches", SwitchList.Count))

    End Sub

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