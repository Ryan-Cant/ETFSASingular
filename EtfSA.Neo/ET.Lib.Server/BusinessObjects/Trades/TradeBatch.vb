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
  Public Class TradeBatch
    Inherits ETBusinessBase(Of TradeBatch)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared TradeBatchIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.TradeBatchID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property TradeBatchID() As Integer
      Get
        Return GetProperty(TradeBatchIDProperty)
      End Get
    End Property

    Public Shared PortfolioIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.PortfolioID, "Portfolio", 0)
    ''' <summary>
    ''' Gets and sets the Portfolio value
    ''' </summary>
    <Display(Name:="Portfolio", Description:=""),
    Required(ErrorMessage:="Portfolio required")>
    Public Property PortfolioID() As Integer
      Get
        Return GetProperty(PortfolioIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(PortfolioIDProperty, Value)
      End Set
    End Property

    Public Shared TradeTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.TradeTypeID, "Trade Type", 0)
    ''' <summary>
    ''' Gets and sets the Trade Type value
    ''' </summary>
    <Display(Name:="Trade Type", Description:=""),
    Required(ErrorMessage:="Trade Type required")>
    Public Property TradeTypeID() As Integer
      Get
        Return GetProperty(TradeTypeIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(TradeTypeIDProperty, Value)
      End Set
    End Property

    Public Shared PaymentMethodIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PaymentMethodID, "Payment Method", Nothing)
    ''' <summary>
    ''' Gets and sets the Payment Method value
    ''' </summary>
    <Display(Name:="Payment Method", Description:="Payment method that will be used to action the trade.")>
    Public Property PaymentMethodID() As Integer?
      Get
        Return GetProperty(PaymentMethodIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(PaymentMethodIDProperty, Value)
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

    Public Shared CreatedDateProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.CreatedDate, "Created Date", New SmartDate(DateTime.Now()))
    ''' <summary>
    ''' Gets the Created Date value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property CreatedDate() As SmartDate
      Get
        Return GetProperty(CreatedDateProperty)
      End Get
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

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "Investor", Nothing)
    ''' <summary>
    ''' Gets and sets the Investor value
    ''' </summary>
    <Display(Name:="Investor"), Browsable(False)>
    Public ReadOnly Property InvestorID() As Integer
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared FailedSubmissionCountProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.FailedSubmissionCount, "Failed Submission Count", 0)
    ''' <summary>
    ''' Gets and sets the Submission Count value
    ''' </summary>
    <Display(Name:="Failed Submission Count", Description:="")>
    Public Property FailedSubmissionCount() As Integer
      Get
        Return GetProperty(FailedSubmissionCountProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(FailedSubmissionCountProperty, Value)
      End Set
    End Property

#End Region

#Region " Child Lists "

    Public Shared TradeRequestListProperty As PropertyInfo(Of TradeRequestList) = RegisterProperty(Of TradeRequestList)(Function(c) c.TradeRequestList, "Trade Request List")

    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property TradeRequestList() As TradeRequestList
      Get
        If GetProperty(TradeRequestListProperty) Is Nothing Then
          LoadProperty(TradeRequestListProperty, Trades.TradeRequestList.NewTradeRequestList())
        End If
        Return GetProperty(TradeRequestListProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Friend Sub CopyDetails(ByRef newTradeBatch As TradeBatch)

      With newTradeBatch
        .Guid = Guid.NewGuid()
        .PortfolioID = PortfolioID
        .TradeTypeID = TradeTypeID
        .PaymentMethodID = PaymentMethodID
        .SubmittedDateTime = SubmittedDateTime
        .CancelledDateTime = CancelledDateTime
        .CancelledReason = CancelledReason
      End With

    End Sub

    Sub MarkAsSent()

      Me.SubmittedDateTime = Now
      For Each tr In Me.TradeRequestList
        If Not Singular.Misc.IsNullNothingOrEmpty(tr.self_link) Then
          tr.SubmittedDateTime = Now
        End If
      Next

    End Sub

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(TradeBatchIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.TradeBatchID.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Trade Batch")
        Else
          Return String.Format("Blank {0}", "Trade Batch")
        End If
      Else
        Return Me.TradeBatchID.ToString()
      End If

    End Function

    Protected Overrides ReadOnly Property TableReferencesToIgnore() As String()
      Get
        Return New String() {"TradeRequests"}
      End Get
    End Property


#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      With AddWebRule(PaymentMethodIDProperty)
        .ServerRuleFunction = Function(c)
                                If c.PaymentMethodID = 3 Then
                                  Return "Recurring debir orders cannot be created from a trade request."
                                Else
                                  Return ""
                                End If
                              End Function

      End With

      With AddWebRule(PortfolioIDProperty)
        .ServerRuleFunction = Function(c)
                                If c IsNot Nothing Then
                                  If Integration.InvestorIntegration.CheckReadyToInvest() Then
                                    Return ""
                                  Else
                                    Return "Investor FICA status incomplete, this is required in order to process a trade."
                                  End If
                                End If
                                Return ""
                              End Function
      End With

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewTradeBatch() method.

    End Sub

    Public Shared Function NewTradeBatch() As TradeBatch

      Return DataPortal.CreateChild(Of TradeBatch)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetTradeBatch(dr As SafeDataReader) As TradeBatch

      Dim t As New TradeBatch()
      t.Fetch(dr)
      Return t

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(TradeBatchIDProperty, .GetInt32(0))
          LoadProperty(GuidProperty, .GetGuid(1))
          LoadProperty(PortfolioIDProperty, .GetInt32(2))
          LoadProperty(TradeTypeIDProperty, .GetInt32(3))
          LoadProperty(PaymentMethodIDProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
          LoadProperty(SubmittedDateTimeProperty, .GetValue(5))
          LoadProperty(CreatedDateProperty, .GetSmartDate(6))
          LoadProperty(CancelledDateTimeProperty, .GetValue(7))
          LoadProperty(CancelledReasonProperty, .GetString(8))
          LoadProperty(InvestorIDProperty, .GetInt32(9))
          LoadProperty(FailedSubmissionCountProperty, .GetInt32(10))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, TradeBatchIDProperty)

      If Me.IsNew Then
        ' This could be an output parameter if the Batch already exists, otherwise we will insert a new one
        cm.Parameters.AddWithValue("@RecordUID", Guid).Direction = ParameterDirection.InputOutput
      Else
        cm.Parameters.AddWithValue("@RecordUID", Guid)
        cm.Parameters.AddWithValue("@SubmittedDateTime", Singular.Misc.NothingDBNull(SubmittedDateTime))
        cm.Parameters.AddWithValue("@CancelledDateTime", Singular.Misc.NothingDBNull(CancelledDateTime))
        cm.Parameters.AddWithValue("@CancelledReason", GetProperty(CancelledReasonProperty))
        cm.Parameters.AddWithValue("@FailedSubmissionCount", Singular.Misc.NothingDBNull(FailedSubmissionCountProperty))
      End If

      cm.Parameters.AddWithValue("@PortfolioID", GetProperty(PortfolioIDProperty))
      cm.Parameters.AddWithValue("@TradeTypeID", GetProperty(TradeTypeIDProperty))
      cm.Parameters.AddWithValue("@PaymentMethodID", Singular.Misc.NothingDBNull(PaymentMethodID))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(TradeBatchIDProperty, cm.Parameters("@TradeBatchID").Value)
                 LoadProperty(GuidProperty, cm.Parameters("@RecordUID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()

      UpdateChild(GetProperty(TradeRequestListProperty))

    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@TradeBatchID", GetProperty(TradeBatchIDProperty))
    End Sub

#End Region

  End Class

End Namespace