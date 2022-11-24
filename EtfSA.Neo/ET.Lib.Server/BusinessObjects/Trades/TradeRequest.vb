' Generated 09 Mar 2016 14:01 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Trades

  <Serializable()> _
  Public Class TradeRequest
    Inherits ETBusinessBase(Of TradeRequest)

#Region " Properties and Methods "

#Region " Properties "

    'Set to True when creating a sale, to ensure that the availabale balance is checked bofore saving. And to Apply 90% trade threshold.
    Public ProcessBalanceCheck As Boolean = False

    ' Instrument Balance from Global. (Only fetched if ProcessBalanceCheck is True)
    Public GlobalInstrumentBalance As API.GlobalAPI.Contract.PortfolioBalance.InstrumentBalance = Nothing

    Public Shared TradeRequestIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.TradeRequestID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property TradeRequestID() As Integer
      Get
        Return GetProperty(TradeRequestIDProperty)
      End Get
    End Property

    Public Shared TradeBatchIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.TradeBatchID, "Trade Batch", Nothing)
    ''' <summary>
    ''' Gets the Trade Batch value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property TradeBatchID() As Integer?
      Get
        Return GetProperty(TradeBatchIDProperty)
      End Get
    End Property

    Public Shared InstrumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InstrumentID, "Instrument", Nothing)
    ''' <summary>
    ''' Gets and sets the Instrument value
    ''' </summary>
    <Display(Name:="Instrument", Description:=""),
    Required(ErrorMessage:="Instrument required")>
    Public Property InstrumentID() As Integer?
      Get
        Return GetProperty(InstrumentIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InstrumentIDProperty, Value)
        If ProcessBalanceCheck AndAlso Not IsNothing(Singular.Misc.ZeroNothing(Value)) Then
          GlobalInstrumentBalance = Integration.InvestorIntegration.GetGlobalInstrumentBalance(Me.GetParent.PortfolioID, Value)
        End If
      End Set
    End Property

    Public Shared RequestDateTimeProperty As PropertyInfo(Of DateTime) = RegisterProperty(Of DateTime)(Function(c) c.RequestDateTime, "Request Date Time")
    ''' <summary>
    ''' Gets and sets the Request Date Time value
    ''' </summary>
    <Display(Name:="Request Date Time", Description:=""),
    Required(ErrorMessage:="Request Date Time required")>
    Public Property RequestDateTime As DateTime
      Get
        Return GetProperty(RequestDateTimeProperty)
      End Get
      Set(ByVal Value As DateTime)
        SetProperty(RequestDateTimeProperty, Value)
      End Set
    End Property

    Public Shared NoOfUnitsProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.NoOfUnits, "No Of Units", CDec(0))
    ''' <summary>
    ''' Gets and sets the No Of Units value
    ''' </summary>
    <Display(Name:="No Of Units", Description:=""),
    Required(ErrorMessage:="No Of Units required")>
    Public Property NoOfUnits() As Decimal
      Get
        Return GetProperty(NoOfUnitsProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(NoOfUnitsProperty, Value)
      End Set
    End Property

    Public Shared AmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Amount, "Amount", CDec(0))
    ''' <summary>
    ''' Gets and sets the Amount value
    ''' </summary>
    <Display(Name:="Amount", Description:=""),
    Required(ErrorMessage:="Amount required")>
    Public Property Amount() As Decimal
      Get
        Return GetProperty(AmountProperty)
      End Get
      Set(ByVal Value As Decimal)
        If ProcessBalanceCheck AndAlso Not IsNothing(GlobalInstrumentBalance) AndAlso Not IsNothing(Singular.Misc.ZeroNothing(Value)) Then
          If Integration.InvestorIntegration.CheckAmountThreshold(GlobalInstrumentBalance, Value, Me.NoOfUnits) Then
            PropertyHasChanged(NoOfUnitsProperty)
          End If
        End If
        SetProperty(AmountProperty, Value)
      End Set
    End Property

    Public Shared PercentageProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Percentage, "Percentage", CDec(0))
    ''' <summary>
    ''' Gets and sets the Percentage value
    ''' </summary>
    <Display(Name:="Percentage", Description:="Maximum amount in Percentage"),
    Required(ErrorMessage:="Percentage required")>
    Public Property Percentage() As Decimal
      Get
        Return GetProperty(PercentageProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(PercentageProperty, Value)
      End Set
    End Property

    Public Shared SubmittedDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.SubmittedDateTime, "Submitted Date Time", CType(Nothing, DateTime?))
    ''' <summary>
    ''' Gets and sets the Submitted Date Time value
    ''' </summary>
    <Display(Name:="Submitted Date Time", Description:="Date the Trade request was successfully submitted to Global.")>
    Public Property SubmittedDateTime As DateTime?
      Get
        Return GetProperty(SubmittedDateTimeProperty)
      End Get
      Set(Value As DateTime?)
        SetProperty(SubmittedDateTimeProperty, Value)
      End Set
    End Property

    Public Shared CancelledDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.CancelledDateTime, "Cancelled Date Time", CType(Nothing, DateTime?))
    ''' <summary>
    ''' Gets and sets the Cancelled Date Time value
    ''' </summary>
    <Display(Name:="Cancelled Date Time", Description:="Date and time the request failed to submit")>
    Public Property CancelledDateTime As DateTime?
      Get
        Return GetProperty(CancelledDateTimeProperty)
      End Get
      Set(Value As DateTime?)
        SetProperty(CancelledDateTimeProperty, Value)
      End Set
    End Property

    Public Shared CancelledReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CancelledReason, "Cancelled Reason", "")
    ''' <summary>
    ''' Gets and sets the Cancelled Reason value
    ''' </summary>
    <Display(Name:="Cancelled Reason", Description:="reason/error for failed submission of trade request"),
    StringLength(200, ErrorMessage:="Cancelled Reason cannot be more than 200 characters")>
    Public Property CancelledReason() As String
      Get
        Return GetProperty(CancelledReasonProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CancelledReasonProperty, Value)
      End Set
    End Property

    Public Shared self_linkProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.self_link, "self_link", "")
    ''' <summary>
    ''' Gets and sets the Cancelled Reason value
    ''' </summary>
    <Display(Name:="self_link", Description:="Link to the trade on the Global system"),
    StringLength(500, ErrorMessage:="self_link cannot be more than 500 characters")>
    Public Property self_link() As String
      Get
        Return GetProperty(self_linkProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(self_linkProperty, Value)
      End Set
    End Property

    Public Shared SourceOfFundsIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.SourceOfFundsID, "Source Of Funds", 0)
    ''' <summary>
    ''' Gets and sets the Source of Funds ID
    ''' </summary>
    <Display(Name:="Source of Funds", Description:="An ID reference of the selected Source of Funds")>
    Public Property SourceOfFundsID As Integer
      Get
        Return GetProperty(SourceOfFundsIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(SourceOfFundsIDProperty, Value)
      End Set
    End Property

    Public Shared SourceOfFundsAdditionInfoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.SourceOfFundsAdditionInfo, "Source Of Funds Addition Info", "")
    ''' <summary>
    ''' Gets and sets the Source of Funds Additional Info value
    ''' </summary>
    <Display(Name:="Source of Funds Additional", Description:="Source of Funds Additional Info when required")>
    Public Property SourceOfFundsAdditionInfo As String
      Get
        Return GetProperty(SourceOfFundsAdditionInfoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SourceOfFundsAdditionInfoProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Friend Sub ChangeParentTradeBatch(ByRef newTradeBatch As TradeBatch)

      LoadProperty(TradeBatchIDProperty, Nothing)
      Me.SetParent(newTradeBatch)

    End Sub

    Public Function GetParent() As TradeBatch

      If IsNothing(Me.Parent) Then
        Return Nothing
      Else
        Return CType(CType(Me.Parent, TradeRequestList).Parent, TradeBatch)
      End If

    End Function

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(TradeRequestIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.TradeRequestID.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Trade Request")
        Else
          Return String.Format("Blank {0}", "Trade Request")
        End If
      Else
        Return Me.TradeRequestID.ToString()
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      With AddWebRule(AmountProperty)
        .AddTriggerProperties({NoOfUnitsProperty})
        .ServerRuleFunction = Function(c)
                                If c.ProcessBalanceCheck AndAlso c.GetParent() IsNot Nothing Then
                                  Return Integration.InvestorIntegration.CheckAvailableBalance(c.GetParent.PortfolioID, c.InstrumentID, c.GlobalInstrumentBalance, c.Amount, c.NoOfUnits)
                                  'If Integration.InvestorIntegration.CheckAvailableBalance(c.GetParent.PortfolioID, c.InstrumentID, GlobalInstrumentBalance, c.Amount, c.NoOfUnits) Then
                                  '  Return ""
                                  'Else
                                  '  Return "Your sell instruction plus the related " & vbCrLf &
                                  '         "costs exceed the amount in this " & vbCrLf &
                                  '         "account. Please enter a lower amount."
                                  'End If
                                End If
                                Return ""
                              End Function
      End With


      With AddWebRule(AmountProperty)
        .AddTriggerProperties({NoOfUnitsProperty, PercentageProperty})
        .ServerRuleFunction = Function(c)
                                'If (NoOfUnits <> 0 And Amount = 0 And Percentage = 0) Or (NoOfUnits = 0 And Amount <> 0 And Percentage = 0) Or (NoOfUnits = 0 And Amount = 0 And Percentage <> 0) Then
                                If Amount <> 0 AndAlso Not (NoOfUnits <> 0 AndAlso Percentage <> 0) Then
                                  Return ""
                                Else
                                  Return "A trade value must always be supplied for Amount and can only be supplied for one of the following fields: (NoOfUnits or Percentage)"
                                End If
                              End Function
      End With



    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewTradeRequest() method.

    End Sub

    Public Shared Function NewTradeRequest() As TradeRequest

      Return DataPortal.CreateChild(Of TradeRequest)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetTradeRequest(dr As SafeDataReader) As TradeRequest

      Dim t As New TradeRequest()
      t.Fetch(dr)
      Return t

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(TradeRequestIDProperty, .GetInt32(0))
          LoadProperty(GuidProperty, .GetGuid(1))
          LoadProperty(TradeBatchIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(InstrumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
          LoadProperty(RequestDateTimeProperty, .GetValue(4))
          LoadProperty(NoOfUnitsProperty, .GetDecimal(5))
          LoadProperty(AmountProperty, .GetDecimal(6))
          LoadProperty(PercentageProperty, .GetDecimal(7))
          LoadProperty(SubmittedDateTimeProperty, .GetValue(8))
          LoadProperty(CancelledDateTimeProperty, .GetValue(9))
          LoadProperty(CancelledReasonProperty, .GetString(10))
          LoadProperty(self_linkProperty, .GetString(11))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, TradeRequestIDProperty)

      If Not Me.IsNew Then
        cm.Parameters.AddWithValue("@RequestDateTime", RequestDateTime)
      End If

      cm.Parameters.AddWithValue("@RecordUID", Guid)
      cm.Parameters.AddWithValue("@TradeBatchID", Me.GetParent().TradeBatchID)
      cm.Parameters.AddWithValue("@InstrumentID", GetProperty(InstrumentIDProperty))

      cm.Parameters.AddWithValue("@NoOfUnits", GetProperty(NoOfUnitsProperty))
      cm.Parameters.AddWithValue("@Amount", GetProperty(AmountProperty))
      cm.Parameters.AddWithValue("@Percentage", GetProperty(PercentageProperty))
      cm.Parameters.AddWithValue("@SubmittedDateTime", Singular.Misc.NothingDBNull(SubmittedDateTime))
      cm.Parameters.AddWithValue("@CancelledDateTime", Singular.Misc.NothingDBNull(CancelledDateTime))
      cm.Parameters.AddWithValue("@CancelledReason", GetProperty(CancelledReasonProperty))
      cm.Parameters.AddWithValue("@self_link", GetProperty(self_linkProperty))
      cm.Parameters.AddWithValue("SourceOfFundsID", GetProperty(SourceOfFundsIDProperty))
      cm.Parameters.AddWithValue("SourceOfFundsAddtionalInfo", GetProperty(SourceOfFundsAdditionInfoProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(TradeRequestIDProperty, cm.Parameters("@TradeRequestID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@TradeRequestID", GetProperty(TradeRequestIDProperty))
    End Sub

#End Region

  End Class

End Namespace