'' Generated 17 Dec 2015 12:19 - Singular Systems Object Generator Version 2.2.677
'Imports Csla
'Imports Csla.Serialization
'Imports Csla.Data
'Imports System.ComponentModel
'Imports System.ComponentModel.DataAnnotations
'#If SILVERLIGHT = False Then
'Imports System.Data.SqlClient
'#End If

'Namespace Trades

'  <Serializable()> _
'  Public Class TradeRequest
'    Inherits CSBusinessBase(Of TradeRequest)

'#Region " Properties and Methods "

'#Region " Properties "

'    Public Shared TradeRequestIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.TradeRequestID, "ID", 0)
'    ''' <summary>
'    ''' Gets the ID value
'    ''' </summary>
'    <Display(AutoGenerateField:=False), Key>
'    Public ReadOnly Property TradeRequestID() As Integer
'      Get
'        Return GetProperty(TradeRequestIDProperty)
'      End Get
'    End Property

'    Public Shared PortfolioIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PortfolioID, "Portfolio", Nothing)
'    ''' <summary>
'    ''' Gets and sets the Portfolio value
'    ''' </summary>
'    <Display(Name:="Portfolio", Description:=""),
'    Required(ErrorMessage:="Portfolio required")>
'    Public Property PortfolioID() As Integer?
'      Get
'        Return GetProperty(PortfolioIDProperty)
'      End Get
'      Set(ByVal Value As Integer?)
'        SetProperty(PortfolioIDProperty, Value)
'      End Set
'    End Property

'    Public Shared InstrumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InstrumentID, "Instrument", Nothing)
'    ''' <summary>
'    ''' Gets and sets the Instrument value
'    ''' </summary>
'    <Display(Name:="Instrument", Description:=""),
'    Required(ErrorMessage:="Instrument required")>
'    Public Property InstrumentID() As Integer?
'      Get
'        Return GetProperty(InstrumentIDProperty)
'      End Get
'      Set(ByVal Value As Integer?)
'        SetProperty(InstrumentIDProperty, Value)
'      End Set
'    End Property

'    Public Shared TradeTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.TradeTypeID, "Trade Type", Nothing)
'    ''' <summary>
'    ''' Gets and sets the Trade Type value
'    ''' </summary>
'    <Display(Name:="Trade Type", Description:=""),
'    Required(ErrorMessage:="Trade Type required")>
'    Public Property TradeTypeID() As Integer?
'      Get
'        Return GetProperty(TradeTypeIDProperty)
'      End Get
'      Set(ByVal Value As Integer?)
'        SetProperty(TradeTypeIDProperty, Value)
'      End Set
'    End Property

'    Public Shared PaymentMethodIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PaymentMethodID, "Payment Method", Nothing)
'    ''' <summary>
'    ''' Gets and sets the Trade Type value
'    ''' </summary>
'    <Display(Name:="Payment Method", Description:="")>
'    Public Property PaymentMethodID() As Integer?
'      Get
'        Return GetProperty(PaymentMethodIDProperty)
'      End Get
'      Set(ByVal Value As Integer?)
'        SetProperty(PaymentMethodIDProperty, Value)
'      End Set
'    End Property

'    Public Shared RequestDateTimeProperty As PropertyInfo(Of Date) = RegisterProperty(Of Date)(Function(c) c.RequestDateTime, "Request Date Time")
'    ''' <summary>
'    ''' Gets and sets the Request Date Time value
'    ''' </summary>
'    <Display(Name:="Request Date Time", Description:=""),
'    Required(ErrorMessage:="Request Date Time required")>
'    Public Property RequestDateTime As Date
'      Get
'        Return GetProperty(RequestDateTimeProperty)
'      End Get
'      Set(ByVal Value As Date)
'        SetProperty(RequestDateTimeProperty, Value)
'      End Set
'    End Property

'    Public Shared NoOfUnitsProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.NoOfUnits, "No Of Units", 0D)
'    ''' <summary>
'    ''' Gets and sets the No Of Units value
'    ''' </summary>
'    <Display(Name:="No Of Units", Description:=""),
'    Required(ErrorMessage:="No Of Units required")>
'    Public Property NoOfUnits() As Decimal
'      Get
'        Return GetProperty(NoOfUnitsProperty)
'      End Get
'      Set(ByVal Value As Decimal)
'        SetProperty(NoOfUnitsProperty, Value)
'      End Set
'    End Property

'    Public Shared AmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Amount, "Amount", 0D)
'    ''' <summary>
'    ''' Gets and sets the Amount value
'    ''' </summary>
'    <Display(Name:="Amount", Description:="")>
'    Public Property Amount() As Decimal
'      Get
'        Return GetProperty(AmountProperty)
'      End Get
'      Set(ByVal Value As Decimal)
'        SetProperty(AmountProperty, Value)
'      End Set
'    End Property

'    Public Shared SubmittedDateTimeProperty As PropertyInfo(Of Date?) = RegisterProperty(Of Date?)(Function(c) c.SubmittedDateTime, "Submitted Date Time", CType(Nothing, Date?))
'    ''' <summary>
'    ''' Gets and sets the Submitted Date Time value
'    ''' </summary>
'    <Display(Name:="Submitted Date Time", Description:="")>
'    Public Property SubmittedDateTime As Date?
'      Get
'        Return GetProperty(SubmittedDateTimeProperty)
'      End Get
'      Set(Value As Date?)
'        SetProperty(SubmittedDateTimeProperty, Value)
'      End Set
'    End Property

'    Public Shared CancelledDateTimeProperty As PropertyInfo(Of Date?) = RegisterProperty(Of Date?)(Function(c) c.CancelledDateTime, "Cancelled Date Time", CType(Nothing, Date?))
'    ''' <summary>
'    ''' Gets and sets the Cancelled Date Time value
'    ''' </summary>
'    <Display(Name:="Cancelled Date Time", Description:="")>
'    Public Property CancelledDateTime As Date?
'      Get
'        Return GetProperty(CancelledDateTimeProperty)
'      End Get
'      Set(Value As Date?)
'        SetProperty(CancelledDateTimeProperty, Value)
'      End Set
'    End Property

'    Public Shared CancelledReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CancelledReason, "Cancelled Reason", "")
'    ''' <summary>
'    ''' Gets and sets the First Name value
'    ''' </summary>
'    <Display(Name:="Cancelled Reason", Description:="")>
'    Public Property CancelledReason() As String
'      Get
'        Return GetProperty(CancelledReasonProperty)
'      End Get
'      Set(ByVal Value As String)
'        SetProperty(CancelledReasonProperty, Value)
'      End Set
'    End Property

'    Public Shared PercentageProperty As PropertyInfo(Of Decimal?) = RegisterProperty(Of Decimal?)(Function(c) c.Percentage, "Percentage", Nothing)
'    ''' <summary>
'    ''' Gets and sets the Amount value
'    ''' </summary>
'    <Display(Name:="Percentage", Description:="")>
'    Public Property Percentage() As Decimal?
'      Get
'        Return GetProperty(PercentageProperty)
'      End Get
'      Set(ByVal Value As Decimal?)
'        SetProperty(PercentageProperty, Value)
'      End Set
'    End Property


'    ' Set this to true if a balance check needs to be processed before saving.
'    Public ProcessBalanceCheck As Boolean = False
'    Public ProcessAvailableUnitCheck As Boolean = False
'    'Public Shared ProcessBalanceCheckProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ProcessBalanceCheck, "Process Balance Check", False)
'    ' ''' <summary>
'    ' ''' Gets and sets the First Name value
'    ' ''' </summary>
'    '<Display(Name:="Process Balance Check", Description:="")>
'    'Public Property ProcessBalanceCheck() As Boolean
'    '  Get
'    '    Return GetProperty(ProcessBalanceCheckProperty)
'    '  End Get
'    '  Set(ByVal Value As Boolean)
'    '    SetProperty(ProcessBalanceCheckProperty, Value)
'    '  End Set
'    'End Property


'#End Region

'#Region " Methods "

'    Public Function GetParent() As Scheduler.SchedulerTradeRequest

'      If Me.Parent Is Nothing Then
'        Return Nothing
'      ElseIf CType(Me.Parent, TradeRequestList).Parent Is Nothing Then
'        Return Nothing
'      ElseIf TypeOf CType(Me.Parent, TradeRequestList).Parent Is Scheduler.SchedulerTradeRequest Then
'        Return CType(Me.Parent, TradeRequestList).Parent
'      Else
'        Return Nothing
'      End If

'    End Function

'    Protected Overrides Function GetIdValue() As Object

'      Return GetProperty(TradeRequestIDProperty)

'    End Function

'    Public Overrides Function ToString() As String

'      If Me.TradeRequestID.ToString().Length = 0 Then
'        If Me.IsNew Then
'          Return String.Format("New {0}", "Trade Request")
'        Else
'          Return String.Format("Blank {0}", "Trade Request")
'        End If
'      Else
'        Return Me.TradeRequestID.ToString()
'      End If

'    End Function

'#End Region

'#End Region

'#Region " Validation Rules "

'    Protected Overrides Sub AddBusinessRules()

'      MyBase.AddBusinessRules()

'      'Me.BusinessRules.AddRule(New Singular.Rules.DecimalIsNotZero(AmountProperty)) 'Activity server rule

'      With AddWebRule(AmountProperty)
'        .ServerRuleFunction = Function(c)
'                                If c.ProcessBalanceCheck Then
'                                  If CSLib.Integration.InvestorIntegration.CheckAvailableBalance(c.PortfolioID, c.Amount) Then
'                                    Return ""
'                                  Else
'                                    Return "Insufficient funds in trading account."
'                                  End If
'                                End If
'                                Return ""
'                              End Function
'      End With


'      With AddWebRule(NoOfUnitsProperty)
'        .ServerRuleFunction = Function(c)
'                                If c.ProcessAvailableUnitCheck Then
'                                  If CSLib.Integration.InvestorIntegration.CheckAvailableUnits(c.InstrumentID, c.NoOfUnits) Then
'                                    Return ""
'                                  Else
'                                    Return "Insufficient units available to sell.."
'                                  End If
'                                End If
'                                Return ""
'                              End Function
'      End With

'    End Sub

'#End Region

'#Region " Data Access & Factory Methods "

'    Protected Overrides Sub OnCreate()

'      'This is called when a new object is created
'      'Set any variables here, not in the constructor or NewTradeRequest() method.

'    End Sub

'    Public Shared Function NewTradeRequest() As TradeRequest

'      Return DataPortal.CreateChild(Of TradeRequest)()

'    End Function

'    Public Sub New()

'      MarkAsChild()

'    End Sub

'    Friend Shared Function GetTradeRequest(dr As SafeDataReader) As TradeRequest

'      Dim t As New TradeRequest()
'      t.Fetch(dr)
'      Return t

'    End Function

'    Protected Sub Fetch(sdr As SafeDataReader)

'      Using BypassPropertyChecks
'        With sdr
'          LoadProperty(TradeRequestIDProperty, .GetInt32(0))
'          LoadProperty(GuidProperty, .GetGuid(1))
'          LoadProperty(PortfolioIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
'          LoadProperty(InstrumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
'          LoadProperty(TradeTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
'          LoadProperty(PaymentMethodIDProperty, Singular.Misc.ZeroNothing(.GetInt32(5)))
'          LoadProperty(RequestDateTimeProperty, .GetValue(6))
'          LoadProperty(NoOfUnitsProperty, .GetDecimal(7))
'          LoadProperty(AmountProperty, .GetDecimal(8))
'          LoadProperty(PercentageProperty, .GetDecimal(9))
'          LoadProperty(SubmittedDateTimeProperty, .GetValue(10))
'          LoadProperty(CancelledDateTimeProperty, .GetValue(11))
'          LoadProperty(CancelledReasonProperty, .GetString(12))

'        End With
'      End Using

'      MarkAsChild()
'      MarkOld()
'      BusinessRules.CheckRules()

'    End Sub

'    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

'      AddPrimaryKeyParam(cm, TradeRequestIDProperty)

'      If GetParent() Is Nothing Then
'        cm.Parameters.AddWithValue("@InvestorID", CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
'      Else
'        cm.Parameters.AddWithValue("@InvestorID", GetParent.InvestorID)
'      End If

'      If Me.IsNew Then
'        cm.Parameters.AddWithValue("@RecordUID", Guid)
'        cm.Parameters.AddWithValue("@PortfolioID", GetProperty(PortfolioIDProperty))
'        cm.Parameters.AddWithValue("@InstrumentID", GetProperty(InstrumentIDProperty))
'        cm.Parameters.AddWithValue("@TradeTypeID", GetProperty(TradeTypeIDProperty))
'        cm.Parameters.AddWithValue("@PaymentMethodID", Singular.Misc.ZeroNothingDBNull(PaymentMethodID))
'        cm.Parameters.AddWithValue("@Amount", Singular.Misc.ZeroNothingDBNull(Amount))
'        cm.Parameters.AddWithValue("@NoOfUnits", Singular.Misc.ZeroNothingDBNull(NoOfUnits))
'        cm.Parameters.AddWithValue("@Percentage", Singular.Misc.ZeroNothingDBNull(Percentage))
'      Else
'        cm.Parameters.AddWithValue("@SubmittedDateTime", Singular.Misc.NothingDBNull(SubmittedDateTime))
'        cm.Parameters.AddWithValue("@CancelledDateTime", Singular.Misc.NothingDBNull(CancelledDateTime))
'        cm.Parameters.AddWithValue("@CancelledReason", GetProperty(CancelledReasonProperty))
'      End If


'      Return Sub()
'               'Post Save
'               If Me.IsNew Then
'                 LoadProperty(TradeRequestIDProperty, cm.Parameters("@TradeRequestID").Value)
'               End If
'             End Sub

'    End Function

'    Protected Overrides Sub SaveChildren()
'      'No Children
'    End Sub

'    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
'      cm.Parameters.AddWithValue("@TradeRequestID", GetProperty(TradeRequestIDProperty))
'    End Sub

'#End Region

'  End Class

'End Namespace