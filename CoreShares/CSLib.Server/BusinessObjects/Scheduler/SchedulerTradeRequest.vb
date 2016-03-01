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
  Public Class SchedulerTradeRequest
    Inherits SingularBusinessBase(Of SchedulerTradeRequest)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared PortfolioIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.PortfolioID, "ID")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property PortfolioID() As Integer
      Get
        Return GetProperty(PortfolioIDProperty)
      End Get
    End Property

    Public Shared InstrumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InstrumentID, "Instrument")
    ''' <summary>
    ''' Gets the Instrument value
    ''' </summary>
    <Display(Name:="Instrument", Description:="")>
  Public ReadOnly Property InstrumentID() As Integer
      Get
        Return GetProperty(InstrumentIDProperty)
      End Get
    End Property

    Public Shared InstrumentProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Instrument, "Instrument")
    ''' <summary>
    ''' Gets the Instrument value
    ''' </summary>
    <Display(Name:="Instrument", Description:="")>
  Public ReadOnly Property Instrument() As String
      Get
        Return GetProperty(InstrumentProperty)
      End Get
    End Property

    Public Shared InstrumentCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InstrumentCode, "ID")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(Name:="ID", Description:="")>
  Public ReadOnly Property InstrumentCode() As String
      Get
        Return GetProperty(InstrumentCodeProperty)
      End Get
    End Property

    Public Shared PaymentMethodIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.PaymentMethodID, "Payment Method")
    ''' <summary>
    ''' Gets the Payment Method value
    ''' </summary>
    <Display(Name:="Payment Method", Description:="")>
  Public ReadOnly Property PaymentMethodID() As Integer
      Get
        Return GetProperty(PaymentMethodIDProperty)
      End Get
    End Property

    Public Shared PaymentMethodProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.PaymentMethod, "Payment Method")
    ''' <summary>
    ''' Gets the Payment Method value
    ''' </summary>
    <Display(Name:="Payment Method", Description:="")>
  Public ReadOnly Property PaymentMethod() As String
      Get
        Return GetProperty(PaymentMethodProperty)
      End Get
    End Property

    Public Shared TradeTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.TradeTypeID, "Trade Type")
    ''' <summary>
    ''' Gets the Trade Type value
    ''' </summary>
    <Display(Name:="Trade Type", Description:="")>
  Public ReadOnly Property TradeTypeID() As Integer
      Get
        Return GetProperty(TradeTypeIDProperty)
      End Get
    End Property

    Public Shared TradeTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TradeType, "Trade Type")
    ''' <summary>
    ''' Gets the Trade Type value
    ''' </summary>
    <Display(Name:="Trade Type", Description:="")>
  Public ReadOnly Property TradeType() As String
      Get
        Return GetProperty(TradeTypeProperty)
      End Get
    End Property

    Public Shared AmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Amount, "Amount")
    ''' <summary>
    ''' Gets the Amount value
    ''' </summary>
    <Display(Name:="Amount", Description:="")>
  Public ReadOnly Property Amount() As Decimal
      Get
        Return GetProperty(AmountProperty)
      End Get
    End Property

    Public Shared NoOfUnitsProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.NoOfUnits, "No Of Units")
    ''' <summary>
    ''' Gets the NoOfUnits value
    ''' </summary>
    <Display(Name:="No Of Units", Description:="")>
    Public ReadOnly Property NoOfUnits() As Decimal
      Get
        Return GetProperty(NoOfUnitsProperty)
      End Get
    End Property

    Public Shared TaxFreeProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.TaxFree, "Tax Free", False)
    ''' <summary>
    ''' Gets the Tax Free value
    ''' </summary>
    <Display(Name:="Tax Free", Description:="")>
  Public ReadOnly Property TaxFree() As Boolean
      Get
        Return GetProperty(TaxFreeProperty)
      End Get
    End Property

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "Investor")
    ''' <summary>
    ''' Gets the Investor value
    ''' </summary>
    <Display(Name:="Investor", Description:="")>
  Public ReadOnly Property InvestorID() As Integer
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared IDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID No")
    ''' <summary>
    ''' Gets the ID No value
    ''' </summary>
    <Display(Name:="ID No", Description:="")>
  Public ReadOnly Property IDNo() As String
      Get
        Return GetProperty(IDNoProperty)
      End Get
    End Property

    Public Shared SellIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.SellInd, "Sell")
    ''' <summary>
    ''' Gets the Sell value
    ''' </summary>
    <Display(Name:="Sell", Description:="")>
    Public ReadOnly Property SellInd() As Boolean
      Get
        Return GetProperty(SellIndProperty)
      End Get
    End Property

    Public Shared MoneyMarketIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.MoneyMarketInd, "Money Market")
    ''' <summary>
    ''' Gets the Money Market value
    ''' </summary>
    <Display(Name:="Money Market", Description:="")>
    Public ReadOnly Property MoneyMarketInd() As Boolean
      Get
        Return GetProperty(MoneyMarketIndProperty)
      End Get
    End Property

    Public Shared SubmittedDateTimeProperty As PropertyInfo(Of Date?) = RegisterProperty(Of Date?)(Function(c) c.SubmittedDateTime, "Submitted Date Time", CType(Nothing, Date?))
    ''' <summary>
    ''' Gets and sets the Submitted Date Time value
    ''' </summary>
    <Display(Name:="Submitted Date Time", Description:="")>
    Public Property SubmittedDateTime As Date?
      Get
        Return GetProperty(SubmittedDateTimeProperty)
      End Get
      Set(Value As Date?)
        SetProperty(SubmittedDateTimeProperty, Value)
        For Each tr In TradeRequestList
          tr.SubmittedDateTime = Now
        Next
      End Set
    End Property

    Public Shared AccountNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.AccountNo, "Account No")
    ''' <summary>
    ''' Gets the ID No value
    ''' </summary>
    <Display(Name:="Account No", Description:="")>
    Public ReadOnly Property AccountNo() As String
      Get
        Return GetProperty(AccountNoProperty)
      End Get
    End Property

#End Region

#Region " Child Lists "

    Public Shared TradeRequestListProperty As PropertyInfo(Of TradeRequestList) = RegisterProperty(Of TradeRequestList)(Function(c) c.TradeRequestList, "Trade Request List")

    Public ReadOnly Property TradeRequestList() As TradeRequestList
      Get
        If GetProperty(TradeRequestListProperty) Is Nothing Then
          LoadProperty(TradeRequestListProperty, TradeRequestList.NewTradeRequestList())
        End If
        Return GetProperty(TradeRequestListProperty)
      End Get
    End Property

    Public Shared RecurringTradeRequestDetailListProperty As PropertyInfo(Of RecurringTradeRequestDetailList) = RegisterProperty(Of RecurringTradeRequestDetailList)(Function(c) c.RecurringTradeRequestDetailList, "Recurring Trade Request Detail List")

    Public ReadOnly Property RecurringTradeRequestDetailList() As RecurringTradeRequestDetailList
      Get
        If GetProperty(RecurringTradeRequestDetailListProperty) Is Nothing Then
          LoadProperty(RecurringTradeRequestDetailListProperty, RecurringTradeRequestDetailList.NewRecurringTradeRequestDetailList())
        End If
        Return GetProperty(RecurringTradeRequestDetailListProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Friend Sub SubmitTradeToGlobal()

      If TradeTypeID = CommonData.Enums.TradeType.Switch Then
        'switch to or from an instrument to a money mark account
        If SellInd Then

        Else

        End If

      ElseIf TradeTypeID = CommonData.Enums.TradeType.Purchase Then
        Select Case PaymentMethodID
          Case CommonData.Enums.PaymentMethod.RecurringDebit
            API.GlobalAPI.Contributions.CancelRecurringContribution(IDNo, TaxFree)
            Dim bank_oid As String = CSLib.API.GlobalAPI.Banks.GetBankAccount(AccountNo).id
            Dim InstrumentAmounts = (From rtrd In Me.RecurringTradeRequestDetailList
                                     Join i In CommonData.Lists.InstrumentList On rtrd.InstrumentID Equals i.InstrumentID
                                     Select i.InstrumentCode, rtrd.Amount).ToDictionary(Function(f) f.InstrumentCode, Function(f) Math.Round(CDec(f.Amount) / Me.Amount * 100, 2))

            Dim TotalAmountSplit As Decimal = InstrumentAmounts.Sum(Function(f) f.Value)
            If TotalAmountSplit <> 100 Then
              Dim max = InstrumentAmounts.Aggregate(Function(l, r) If(l.Value > r.Value, l, r)).Key
              InstrumentAmounts(max) += (100 - TotalAmountSplit)
            End If
            API.GlobalAPI.Contributions.PostRecurringContribution(IDNo, TaxFree, Amount, Now.Date, InstrumentAmounts, bank_oid)
          Case Else
            API.GlobalAPI.Contributions.PostLumpSumContribution(IDNo, TaxFree, Amount, PaymentMethod, New Dictionary(Of String, Decimal) From {{InstrumentCode, 100.0}})
        End Select

        Me.SubmittedDateTime = Now


      ElseIf TradeTypeID = CommonData.Enums.TradeType.Withdrawal Then


      End If

    End Sub

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(PortfolioIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.Instrument.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Scheduler Trade Request")
        Else
          Return String.Format("Blank {0}", "Scheduler Trade Request")
        End If
      Else
        Return Me.Instrument
      End If

    End Function

    Protected Overrides ReadOnly Property TableReferencesToIgnore() As String()
      Get
        Return New String() {""}
      End Get
    End Property

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewSchedulerTradeRequest() method.

    End Sub

    Public Shared Function NewSchedulerTradeRequest() As SchedulerTradeRequest

      Return DataPortal.CreateChild(Of SchedulerTradeRequest)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetSchedulerTradeRequest(dr As SafeDataReader) As SchedulerTradeRequest

      Dim s As New SchedulerTradeRequest()
      s.Fetch(dr)
      Return s

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(PortfolioIDProperty, .GetInt32(0))
          LoadProperty(InstrumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(InstrumentProperty, .GetString(2))
          LoadProperty(InstrumentCodeProperty, .GetString(3))
          LoadProperty(PaymentMethodIDProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
          LoadProperty(PaymentMethodProperty, .GetString(5))
          LoadProperty(TradeTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(6)))
          LoadProperty(TradeTypeProperty, .GetString(7))
          LoadProperty(AmountProperty, .GetDecimal(8))
          LoadProperty(NoOfUnitsProperty, .GetDecimal(9))
          LoadProperty(TaxFreeProperty, .GetBoolean(10))
          LoadProperty(InvestorIDProperty, Singular.Misc.ZeroNothing(.GetInt32(11)))
          LoadProperty(IDNoProperty, .GetString(12))
          LoadProperty(SellIndProperty, .GetBoolean(13))
          LoadProperty(MoneyMarketIndProperty, .GetBoolean(14))
          LoadProperty(AccountNoProperty, .GetString(15))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      cm.Parameters.AddWithValue("@PortfolioID", GetProperty(PortfolioIDProperty))
      cm.Parameters.AddWithValue("@TradeTypeID", GetProperty(TradeTypeIDProperty))
      cm.Parameters.AddWithValue("@InstrumentID", GetProperty(InstrumentIDProperty))
      cm.Parameters.AddWithValue("@PaymentMethodID", GetProperty(PaymentMethodIDProperty))
      cm.Parameters.AddWithValue("@SubmittedDateTime", GetProperty(SubmittedDateTimeProperty))
      Return Sub()
               'Post Save

             End Sub

    End Function

    Protected Overrides Sub SaveChildren()

      UpdateChild(GetProperty(TradeRequestListProperty))
      UpdateChild(GetProperty(RecurringTradeRequestDetailListProperty))

    End Sub

    Protected Overrides Function CanUpdate() As UpdateType

      If Me.TradeTypeID = CommonData.Enums.TradeType.Purchase AndAlso Me.PaymentMethodID = CommonData.Enums.PaymentMethod.RecurringDebit Then
        Return MyBase.CanUpdate()
      Else
        Return UpdateType.ChildrenOnly
      End If

    End Function

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@PortfolioID", GetProperty(PortfolioIDProperty))
    End Sub

#End Region

  End Class

End Namespace