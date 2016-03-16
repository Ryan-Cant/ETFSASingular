' Generated 26 Feb 2016 08:50 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports System.Data.SqlClient
Imports CSLib.Trades

Namespace Scheduler

  <Serializable()> _
  Public Class SchedulerTradeRequestList
    Inherits SingularBusinessListBase(Of SchedulerTradeRequestList, SchedulerTradeRequest)

#Region " Business Methods "

    Public Function GetItem(PortfolioID As Integer, InstrumentID As Integer, TradeTypeID As Integer, PaymentMethodID As Integer, SellInd As Boolean) As SchedulerTradeRequest

      For Each child As SchedulerTradeRequest In Me
        If child.PortfolioID = PortfolioID AndAlso child.InstrumentID = InstrumentID AndAlso child.TradeTypeID = TradeTypeID AndAlso
          child.PaymentMethodID = PaymentMethodID AndAlso child.SellInd = SellInd Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItem(PortfolioID As Integer) As SchedulerTradeRequest

      For Each child As SchedulerTradeRequest In Me
        If child.PortfolioID = PortfolioID  Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Private Sub MarkAsSent(InvestorID As Integer, PortfolioID As Integer, PaymentMethodID As Integer, TradeTypeID As Integer)

      For Each trParent In Me.Where(Function(f) f.InvestorID = InvestorID AndAlso f.PortfolioID = PortfolioID AndAlso f.PaymentMethodID = PaymentMethodID AndAlso f.TradeTypeID = TradeTypeID)
        trParent.SubmittedDateTime = Now
        For Each tr In trParent.TradeRequestList
          tr.SubmittedDateTime = Now
        Next
      Next

    End Sub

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
    Public ReadOnly Property Portfolio(PortfolioID As Integer) As Investors.Portfolio
      Get
        Dim obj = mPortfolioList.Where(Function(f) f.PortfolioID = PortfolioID).FirstOrDefault
        If obj Is Nothing Then
          obj = Investors.Portfolio.GetPortfolio(PortfolioID)
          mPortfolioList.Add(obj)
        End If
        Return obj
      End Get
    End Property

    Public Sub SubmitTradesToGlobal(Optional WriteProgress As Action(Of String) = Nothing)

      SubmitPurchases(WriteProgress)
      SubmitRecurringContributions(WriteProgress)
      SubmitSales(WriteProgress)
      SubmitSwitches(WriteProgress)

    End Sub

    Private Sub SubmitPurchases(Optional WriteProgress As Action(Of String) = Nothing)

      Dim PurchaseList = CSLib.Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Purchase)

      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} purchases", PurchaseList.Count))

      For Each purchase In PurchaseList
        Dim portfolio = Investors.Portfolio.GetPortfolio(purchase.PortfolioID)
        Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
        If Not CSLib.API.GlobalAPI.Contract.CheckContract(investor, portfolio, True) Then
          'this will check if the person exists and then if the contract exists. If either do not exist they will be added
          purchase.CancelledDateTime = Now
          purchase.CancelledReason = "Unable to create contract"
        End If


        Dim pm = CommonData.Lists.ROPaymentMethodList.GetItem(purchase.PaymentMethodID)
        Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
        Dim bank = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault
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

            Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccount(bank, investor, True).id

            API.GlobalAPI.Contributions.PostLumpSumContribution(investor.IDNo, portfoliotype.TaxFree, TotalAmount, pm.PaymentMethod, InstrumentAmounts, bank_oid)

          Case CommonData.Enums.PaymentMethod.EFT
            For Each tr In purchase.TradeRequestList
              Dim instrument = CommonData.Lists.InstrumentList.GetItem(tr.InstrumentID)
              API.GlobalAPI.Contributions.PostLumpSumContribution(investor.IDNo, portfoliotype.TaxFree, tr.Amount, pm.PaymentMethod, New Dictionary(Of String, Decimal) From {{instrument.InstrumentCode, 100.0}})
            Next
        End Select
        purchase.MarkAsSent()
      Next

      PurchaseList.Save()
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} purchases", PurchaseList.Count))

    End Sub

    Private Sub SubmitRecurringContributions(Optional WriteProgress As Action(Of String) = Nothing)

      Dim RecurringTradeRequestList = CSLib.Trades.RecurringTradeRequestList.GetUnsentRecurringTradeRequestList()
      Dim RecurringTradeRequestList_Active = CSLib.Trades.RecurringTradeRequestList.GetRecurringTradeRequestList(Nothing, True)
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} recurring purchases", RecurringTradeRequestList.Count))

      For Each rtr In RecurringTradeRequestList
        Dim p = Me.Portfolio(rtr.PortfolioID)
        Dim i = Me.Investor(p.InvestorID)
        Dim pt = CommonData.Lists.PortFolioTypeList.GetItem(p.PortfolioTypeID)
        Dim bank = i.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault

        Dim rtr_Active = RecurringTradeRequestList_Active.Where(Function(f) f.PortfolioID = rtr.PortfolioID).FirstOrDefault
        If rtr_Active IsNot Nothing Then
          'cancel existing recurring contribution
          CSLib.API.GlobalAPI.Contributions.CancelRecurringContribution(i.IDNo, pt.TaxFree)
        End If

        If rtr.RecurringTradeRequestDetailList.Count = 0 Then
          'do nothing, just cancel the old one
        Else
          Dim TotalAmount = rtr.RecurringTradeRequestDetailList.Sum(Function(f) f.Amount)
          Dim InstrumentAmounts = (From rtrd In rtr.RecurringTradeRequestDetailList
                                   Join ins In CommonData.Lists.InstrumentList On rtrd.InstrumentID Equals ins.InstrumentID
                                   Select ins.InstrumentCode, rtrd.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Round(CDec(f.Amount) / TotalAmount * 100, 2))

          Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccount(bank, i, True).id
          CSLib.API.GlobalAPI.Contributions.PostRecurringContribution(i.IDNo, pt.TaxFree, TotalAmount, rtr.StartDate, InstrumentAmounts, bank_oid)
        End If
        rtr.MarkAsSent()
      Next

      RecurringTradeRequestList.Save()
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} recurring purchases", RecurringTradeRequestList.Count))


    End Sub

    Private Sub SubmitSales(Optional WriteProgress As Action(Of String) = Nothing)

      Dim SaleList = CSLib.Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Withdrawal)
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} sales", SaleList.Count))
      For Each sale In SaleList
        Dim portfolio = Investors.Portfolio.GetPortfolio(sale.PortfolioID)
        Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
        Dim pm = CommonData.Lists.ROPaymentMethodList.GetItem(sale.PaymentMethodID)
        Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
        Dim bank = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault

        Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccount(bank, investor, True).id

        Dim TotalAmount = sale.TradeRequestList.Sum(Function(f) f.Amount)
        Dim InstrumentAmounts = (From s In sale.TradeRequestList
                                 Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                 Select ins.InstrumentCode, s.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Round(CDec(f.Amount) / TotalAmount * 100, 2))

        Dim TotalAmountSplit As Decimal = InstrumentAmounts.Sum(Function(f) f.Value)
        If TotalAmountSplit <> 100 Then
          Dim max = InstrumentAmounts.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
          InstrumentAmounts(max) += (100 - TotalAmountSplit)
        End If

        API.GlobalAPI.Withdrawals.PostWithdrawal(investor.IDNo, portfoliotype.TaxFree, Now, TotalAmount, bank_oid, 100, InstrumentAmounts)

        sale.MarkAsSent()
      Next

      SaleList.Save()
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} sales", SaleList.Count))

    End Sub

    Private Sub SubmitSwitches(Optional WriteProgress As Action(Of String) = Nothing)

      Dim SwitchList = CSLib.Trades.TradeBatchList.GetUnsentTradeBatchList(CommonData.Enums.TradeType.Switch)
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Submitting {0} switches", SwitchList.Count))
      For Each switch In SwitchList
        Dim TotalAmount = switch.TradeRequestList.Sum(Function(f) f.Amount)
        If TotalAmount <> 0 Then
          switch.CancelledDateTime = Now
          switch.CancelledReason = "Switches must sum to zero. Total instrument amount to 'sell' must equal instrument amount to 'buy'"
          Continue For
        End If

        Dim portfolio = Investors.Portfolio.GetPortfolio(switch.PortfolioID)
        Dim investor = Investors.Investor.GetInvestor(portfolio.InvestorID)
        Dim pm = CommonData.Lists.ROPaymentMethodList.GetItem(switch.PaymentMethodID)
        Dim portfoliotype = CommonData.Lists.PortFolioTypeList.GetItem(portfolio.PortfolioTypeID)
        Dim bank = investor.InvestorBankDetailList.Where(Function(f) Not f.OldInd).FirstOrDefault

        Dim InstrumentAmountSell = (From s In switch.TradeRequestList
                                    Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                    Where s.Amount < 0
                                    Select ins.InstrumentCode, s.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) f.Amount)

        Dim InstrumentAmountBuy = (From s In switch.TradeRequestList
                                   Join ins In CommonData.Lists.InstrumentList On s.InstrumentID Equals ins.InstrumentID
                                   Where s.Amount < 0
                                   Select ins.InstrumentCode, s.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) f.Amount)
        API.GlobalAPI.Switch.PostSwitch(investor.IDNo, portfoliotype.TaxFree, InstrumentAmountBuy, InstrumentAmountSell)

        switch.MarkAsSent()
      Next
      SwitchList.Save()
      If WriteProgress IsNot Nothing Then WriteProgress(String.Format("Done submitting {0} switches", SwitchList.Count))

    End Sub

    Public Overrides Function ToString() As String

      Return "S"

    End Function

    Public Function GetTradeRequest(TradeRequestID As Integer) As TradeRequest

      Dim obj As TradeRequest = Nothing
      For Each parent As SchedulerTradeRequest In Me
        obj = parent.TradeRequestList.GetItem(TradeRequestID)
        If obj IsNot Nothing Then
          Return obj
        End If
      Next
      Return Nothing

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property TradeTypeID As Integer = -1

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewSchedulerTradeRequestList() As SchedulerTradeRequestList

      Return New SchedulerTradeRequestList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetSchedulerTradeRequestList(TradeTypeID As Integer) As SchedulerTradeRequestList

      Return DataPortal.Fetch(Of SchedulerTradeRequestList)(New Criteria() With {.TradeTypeID = TradeTypeID})

    End Function

    Public Shared Function GetSchedulerTradeRequestList() As SchedulerTradeRequestList

      Return DataPortal.Fetch(Of SchedulerTradeRequestList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(SchedulerTradeRequest.GetSchedulerTradeRequest(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As SchedulerTradeRequest = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.PortfolioID <> sdr.GetInt32(2) OrElse parent.InstrumentID <> sdr.GetInt32(3) OrElse
            parent.TradeTypeID <> sdr.GetInt32(4) OrElse parent.PaymentMethodID <> sdr.GetInt32(5) OrElse parent.SellInd <> sdr.GetBoolean(13) Then
            parent = Me.GetItem(sdr.GetInt32(2), sdr.GetInt32(3), sdr.GetInt32(4), sdr.GetInt32(5), sdr.GetBoolean(13))
          End If
          parent.TradeRequestList.RaiseListChangedEvents = False
          parent.TradeRequestList.Add(TradeRequest.GetTradeRequest(sdr))
          parent.TradeRequestList.RaiseListChangedEvents = True
        End While
      End If

      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.PortfolioID <> sdr.GetInt32(4) Then
            parent = Me.GetItem(sdr.GetInt32(4))
          End If
          parent.RecurringTradeRequestDetailList.RaiseListChangedEvents = False
          parent.RecurringTradeRequestDetailList.Add(RecurringTradeRequestDetail.GetRecurringTradeRequestDetail(sdr))
          parent.RecurringTradeRequestDetailList.RaiseListChangedEvents = True
        End While
      End If

      For Each child As SchedulerTradeRequest In Me
        child.CheckRules()
        For Each TradeRequest As TradeRequest In child.TradeRequestList
          TradeRequest.CheckRules()
        Next
      Next

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getSchedulerTradeRequestList"
            If crit.TradeTypeID <> -1 Then cm.Parameters.AddWithValue("@TradeTypeID", crit.TradeTypeID)
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End Region

  End Class

End Namespace