' Generated 01 Mar 2016 14:28 - Singular Systems Object Generator Version 2.2.677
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
  Public Class RecurringTradeRequest
    Inherits SingularBusinessBase(Of RecurringTradeRequest)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared RecurringTradeRequestIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.RecurringTradeRequestID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property RecurringTradeRequestID() As Integer
      Get
        Return GetProperty(RecurringTradeRequestIDProperty)
      End Get
    End Property

    Public Shared PortfolioIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PortfolioID, "Portfolio", Nothing)
    ''' <summary>
    ''' Gets and sets the Portfolio value
    ''' </summary>
    <Display(Name:="Portfolio", Description:="Tax free or normal portfolio"),
    Required(ErrorMessage:="Portfolio required")>
  Public Property PortfolioID() As Integer?
      Get
        Return GetProperty(PortfolioIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(PortfolioIDProperty, Value)
      End Set
    End Property

    Public Shared DebitOrderFrequencyIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.DebitOrderFrequencyID, "Debit Order Frequency", 1)
    ''' <summary>
    ''' Gets and sets the Debit Order Frequency value
    ''' </summary>
    <Display(Name:="Debit Order Frequency", Description:="Frequency of debit order (monthly)"),
    Required(ErrorMessage:="Debit Order Frequency required")>
  Public Property DebitOrderFrequencyID() As Integer?
      Get
        Return GetProperty(DebitOrderFrequencyIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(DebitOrderFrequencyIDProperty, Value)
      End Set
    End Property

    Public Shared EscalationPercentageProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.EscalationPercentage, "Escalation Percentage", CDec(0))
    ''' <summary>
    ''' Gets and sets the Escalation Percentage value
    ''' </summary>
    <Display(Name:="Escalation Percentage", Description:="Annual percentage increase"),
    Required(ErrorMessage:="Escalation Percentage required")>
  Public Property EscalationPercentage() As Decimal
      Get
        Return GetProperty(EscalationPercentageProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(EscalationPercentageProperty, Value)
      End Set
    End Property


    Public Shared DebitOrderDayProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.DebitOrderDay, "Debit Order Day")
    ''' <summary>
    ''' Gets and sets the Debit Order Day value
    ''' </summary>
    <Display(Name:="Debit Order Day", Description:="Day of the month that the debit order must go off the investors bank account"),
    Required(ErrorMessage:="Debit Order Day required")>
    Public Property DebitOrderDay As Integer
      Get
        Return GetProperty(DebitOrderDayProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(DebitOrderDayProperty, Value)
      End Set
    End Property

    Public Shared StartDateProperty As PropertyInfo(Of Date?) = RegisterProperty(Of Date?)(Function(c) c.StartDate, "Start Date")
    ''' <summary>
    ''' Gets and sets the Start Date value
    ''' </summary>
    <Display(Name:="Start Date", Description:="Date that the debit order is set to start")>
    Public Property StartDate As Date?
      Get
        Return GetProperty(StartDateProperty)
      End Get
      Set(ByVal Value As Date?)
        SetProperty(StartDateProperty, Value)
      End Set
    End Property

    Public Shared EndDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.EndDate, "End Date")
    ''' <summary>
    ''' Gets and sets the End Date value
    ''' </summary>
    <Display(Name:="End Date", Description:="Date the recurring debit order was cancelled")>
    Public Property EndDate As DateTime?
      Get
        Return GetProperty(EndDateProperty)
      End Get
      Set(value As DateTime?)
        SetProperty(EndDateProperty, value)
      End Set
    End Property

    Public Shared SubmittedDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.SubmittedDateTime, "Submitted Date Time")
    ''' <summary>
    ''' Gets and sets the Submitted Date Time value
    ''' </summary>
    <Display(Name:="Submitted Date Time", Description:="Date and time the scheduler sent the recurring debit order instruction to Global")>
    Public Property SubmittedDateTime As DateTime?
      Get
        Return GetProperty(SubmittedDateTimeProperty)
      End Get
      Set(value As DateTime?)
        SetProperty(SubmittedDateTimeProperty, value)
      End Set
    End Property

    Public Shared CreatedDateTimeProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.CreatedDateTime, "Created Date Time", New SmartDate(DateTime.Now()))
    ''' <summary>
    ''' Gets the Created Date Time value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property CreatedDateTime() As SmartDate
      Get
        Return GetProperty(CreatedDateTimeProperty)
      End Get
    End Property

    Public Shared ModifiedDateTimeProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.ModifiedDateTime, "Modified Date Time", New SmartDate(DateTime.Now()))
    ''' <summary>
    ''' Gets the Modified Date Time value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property ModifiedDateTime() As SmartDate
      Get
        Return GetProperty(ModifiedDateTimeProperty)
      End Get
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

    Public Shared CancelSubmittedDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.CancelSubmittedDateTime, "Cancel Submitted Date Time")
    ''' <summary>
    ''' Gets and sets the Submitted Date Time value
    ''' </summary>
    <Display(Name:="Cancel Submitted Date Time", Description:="Date and time the scheduler sent the cancel recurring debit order instruction to Global")>
    Public Property CancelSubmittedDateTime As DateTime?
      Get
        Return GetProperty(CancelSubmittedDateTimeProperty)
      End Get
      Set(value As DateTime?)
        SetProperty(CancelSubmittedDateTimeProperty, value)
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

    Public Shared SourceOfFundsAdditionalInfoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.SourceOfFundsAdditionalInfo, "Source Of Funds Additional Info", "")
    ''' <summary>
    ''' Gets and sets the Source of Funds Additional Info 
    ''' </summary>
    <Display(Name:="Source of Funds Additional Info", Description:="Source of Funds Additional Info when required")>
    Public Property SourceOfFundsAdditionalInfo As String
      Get
        Return GetProperty(SourceOfFundsAdditionalInfoProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(SourceOfFundsAdditionalInfoProperty, Value)
      End Set
    End Property

#End Region

#Region " Child Lists "

    Public Shared RecurringTradeRequestDetailListProperty As PropertyInfo(Of RecurringTradeRequestDetailList) = RegisterProperty(Of RecurringTradeRequestDetailList)(Function(c) c.RecurringTradeRequestDetailList, "Recurring Trade Request Detail List")

    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property RecurringTradeRequestDetailList() As RecurringTradeRequestDetailList
      Get
        If GetProperty(RecurringTradeRequestDetailListProperty) Is Nothing Then
          LoadProperty(RecurringTradeRequestDetailListProperty, Trades.RecurringTradeRequestDetailList.NewRecurringTradeRequestDetailList())
        End If
        Return GetProperty(RecurringTradeRequestDetailListProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Sub MarkAsSent()

      Me.SubmittedDateTime = Now

    End Sub

    Public Sub MarkAsNew()

      Me.MarkNew()

    End Sub

    Public Function GetParent() As Scheduler.SchedulerTradeRequest

      If Me.Parent Is Nothing Then
        Return Nothing
      ElseIf CType(Me.Parent, TradeRequestList).Parent Is Nothing Then
        Return Nothing
      ElseIf TypeOf CType(Me.Parent, TradeRequestList).Parent Is Scheduler.SchedulerTradeRequest Then
        Return CType(Me.Parent, TradeRequestList).Parent
      Else
        Return Nothing
      End If

    End Function

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(RecurringTradeRequestIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.CreatedDateTime.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Recurring Trade Request")
        Else
          Return String.Format("Blank {0}", "Recurring Trade Request")
        End If
      Else
        Return Me.CreatedDateTime.ToString()
      End If

    End Function

    Protected Overrides ReadOnly Property TableReferencesToIgnore() As String()
      Get
        Return New String() {"RecurringTradeRequestDetails"}
      End Get
    End Property

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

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
      'Set any variables here, not in the constructor or NewRecurringTradeRequest() method.

    End Sub

    Public Shared Function NewRecurringTradeRequest() As RecurringTradeRequest

      Return DataPortal.CreateChild(Of RecurringTradeRequest)()

    End Function

    Public Shared Function NewRecurringTradeRequest(RecurringTradeRequest As RecurringTradeRequest) As RecurringTradeRequest

      Dim obj = DataPortal.CreateChild(Of RecurringTradeRequest)()

      With obj
        .PortfolioID = RecurringTradeRequest.PortfolioID
        .DebitOrderFrequencyID = RecurringTradeRequest.DebitOrderFrequencyID
        .EscalationPercentage = RecurringTradeRequest.EscalationPercentage
        .DebitOrderDay = RecurringTradeRequest.DebitOrderDay
        .StartDate = Now
      End With
      For Each RecurringTradeRequestDetail In RecurringTradeRequest.RecurringTradeRequestDetailList
        With obj.RecurringTradeRequestDetailList.AddNew()
          .InstrumentID = RecurringTradeRequestDetail.InstrumentID
          .Amount = RecurringTradeRequestDetail.Amount
        End With
      Next

      Return obj

    End Function

    Public Sub New()

    End Sub

    Friend Shared Function GetRecurringTradeRequest(dr As SafeDataReader) As RecurringTradeRequest

      Dim r As New RecurringTradeRequest()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(RecurringTradeRequestIDProperty, .GetInt32(0))
          LoadProperty(PortfolioIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(DebitOrderFrequencyIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(EscalationPercentageProperty, .GetDecimal(3))
          LoadProperty(DebitOrderDayProperty, .GetInt32(4))
          LoadProperty(StartDateProperty, .GetValue(5))
          LoadProperty(EndDateProperty, .GetValue(6))
          LoadProperty(SubmittedDateTimeProperty, .GetValue(7))
          LoadProperty(CreatedDateTimeProperty, .GetSmartDate(8))
          LoadProperty(ModifiedDateTimeProperty, .GetSmartDate(9))
          LoadProperty(InvestorIDProperty, .GetInt32(10))
          LoadProperty(CancelSubmittedDateTimeProperty, .GetValue(11))
          LoadProperty(SourceOfFundsIDProperty, Misc.ZeroNothing(.GetInt32(12)))
          LoadProperty(SourceOfFundsAdditionalInfoProperty, .GetString(13))
        End With
      End Using

      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, RecurringTradeRequestIDProperty)

      cm.Parameters.AddWithValue("@PortfolioID", GetProperty(PortfolioIDProperty))
      cm.Parameters.AddWithValue("@DebitOrderFrequencyID", GetProperty(DebitOrderFrequencyIDProperty))
      cm.Parameters.AddWithValue("@EscalationPercentage", GetProperty(EscalationPercentageProperty))
      cm.Parameters.AddWithValue("@DebitOrderDay", GetProperty(DebitOrderDayProperty))
      cm.Parameters.AddWithValue("@StartDate", New SmartDate(GetProperty(StartDateProperty)).DBValue)
      cm.Parameters.AddWithValue("@EndDate", Singular.Misc.NothingDBNull(EndDate))
      cm.Parameters.AddWithValue("@SubmittedDateTime", Singular.Misc.NothingDBNull(SubmittedDateTime))
      cm.Parameters.AddWithValue("@CancelSubmittedDateTime", Singular.Misc.NothingDBNull(CancelSubmittedDateTime))
      cm.Parameters.AddWithValue("@SourceOfFundsID", GetProperty(SourceOfFundsIDProperty))
      cm.Parameters.AddWithValue("@SourceOfFundsAdditionalInfo", GetProperty(SourceOfFundsAdditionalInfoProperty))
      cm.Parameters.AddWithValue("@SourceOfFundsAdditionalInfo", GetProperty(SourceOfFundsAdditionalInfoProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(RecurringTradeRequestIDProperty, cm.Parameters("@RecurringTradeRequestID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()

      UpdateChild(GetProperty(RecurringTradeRequestDetailListProperty))

    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@RecurringTradeRequestID", GetProperty(RecurringTradeRequestIDProperty))
    End Sub

#End Region

  End Class

End Namespace