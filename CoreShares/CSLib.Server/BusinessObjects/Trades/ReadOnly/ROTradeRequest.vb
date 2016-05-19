' Generated 03 Feb 2016 19:57 - Singular Systems Object Generator Version 2.2.677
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
  Public Class ROTradeRequest
    Inherits CSReadOnlyBase(Of ROTradeRequest)

#Region " Properties and Methods "

#Region " Properties "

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

    Public Shared RecordUIDProperty As PropertyInfo(Of Guid) = RegisterProperty(Of Guid)(Function(c) c.RecordUID, "Record U", Guid.Empty)
    ''' <summary>
    ''' Gets the Record U value
    ''' </summary>
    <Display(Name:="Record U", Description:="GUID to unquely identify records with the font end application")>
  Public ReadOnly Property RecordUID() As Guid
      Get
        Return GetProperty(RecordUIDProperty)
      End Get
    End Property

    Public Shared PortfolioIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PortfolioID, "Portfolio", Nothing)
    ''' <summary>
    ''' Gets the Portfolio value
    ''' </summary>
    <Display(Name:="Portfolio", Description:="")>
  Public ReadOnly Property PortfolioID() As Integer?
      Get
        Return GetProperty(PortfolioIDProperty)
      End Get
    End Property

    Public Shared InstrumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InstrumentID, "Instrument", Nothing)
    ''' <summary>
    ''' Gets the Instrument value
    ''' </summary>
    <Display(Name:="Instrument", Description:="")>
  Public ReadOnly Property InstrumentID() As Integer?
      Get
        Return GetProperty(InstrumentIDProperty)
      End Get
    End Property

    Public Shared TradeTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.TradeTypeID, "Trade Type", Nothing)
    ''' <summary>
    ''' Gets the Trade Type value
    ''' </summary>
    <Display(Name:="Trade Type", Description:="")>
  Public ReadOnly Property TradeTypeID() As Integer?
      Get
        Return GetProperty(TradeTypeIDProperty)
      End Get
    End Property

    Public Shared RequestDateTimeProperty As PropertyInfo(Of Date) = RegisterProperty(Of Date)(Function(c) c.RequestDateTime, "Request Date Time")
    ''' <summary>
    ''' Gets the Request Date Time value
    ''' </summary>
    <Display(Name:="Request Date Time", Description:="")>
  Public ReadOnly Property RequestDateTime As Date
      Get
        Return GetProperty(RequestDateTimeProperty)
      End Get
    End Property

    Public Shared NoOfUnitsProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.NoOfUnits, "No Of Units", 0D)
    ''' <summary>
    ''' Gets the No Of Units value
    ''' </summary>
    <Display(Name:="No Of Units", Description:="")>
  Public ReadOnly Property NoOfUnits() As Decimal
      Get
        Return GetProperty(NoOfUnitsProperty)
      End Get
    End Property

    Public Shared AmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Amount, "Amount", 0D)
    ''' <summary>
    ''' Gets the Amount value
    ''' </summary>
    <Display(Name:="Amount", Description:="")>
  Public ReadOnly Property Amount() As Decimal
      Get
        Return GetProperty(AmountProperty)
      End Get
    End Property

    Public Shared SubmittedDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.SubmittedDateTime, "Submitted Date Time")
    ''' <summary>
    ''' Gets the Submitted Date Time value
    ''' </summary>
    <Display(Name:="Submitted Date Time", Description:="Date the Trade request was successfully submitted to Global.")>
  Public ReadOnly Property SubmittedDateTime As DateTime?
      Get
        Return GetProperty(SubmittedDateTimeProperty)
      End Get
    End Property

    Public Shared CancelledDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.CancelledDateTime, "Cancelled Date Time")
    ''' <summary>
    ''' Gets the Cancelled Date Time value
    ''' </summary>
    <Display(Name:="Cancelled Date Time", Description:="Date and time the request failed to submit")>
  Public ReadOnly Property CancelledDateTime As DateTime?
      Get
        Return GetProperty(CancelledDateTimeProperty)
      End Get
    End Property

    Public Shared CancelledReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CancelledReason, "Cancelled Reason", "")
    ''' <summary>
    ''' Gets the Cancelled Reason value
    ''' </summary>
    <Display(Name:="Cancelled Reason", Description:="reason/error for failed submission of trade request")>
  Public ReadOnly Property CancelledReason() As String
      Get
        Return GetProperty(CancelledReasonProperty)
      End Get
    End Property

    Public Shared PercentageProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Percentage, "Percentage", 0D)
    ''' <summary>
    ''' Gets the Percentage value
    ''' </summary>
    <Display(Name:="Percentage", Description:="")>
    Public ReadOnly Property Percentage() As Decimal
      Get
        Return GetProperty(PercentageProperty)
      End Get
    End Property

    Public Shared self_linkProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.self_link, "self_link", "")
    ''' <summary>
    ''' Gets and sets the Cancelled Reason value
    ''' </summary>
    <Display(Name:="self_link", Description:="Link to the trade on the Global system")>
    Public ReadOnly Property self_link() As String
      Get
        Return GetProperty(self_linkProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Friend Sub ClearLink()
      LoadProperty(self_linkProperty, "")
    End Sub

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(TradeRequestIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.CancelledReason

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROTradeRequest(dr As SafeDataReader) As ROTradeRequest

      Dim r As New ROTradeRequest()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(TradeRequestIDProperty, .GetInt32(0))
        LoadProperty(RecordUIDProperty, .GetGuid(1))
        LoadProperty(PortfolioIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
        LoadProperty(InstrumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
        LoadProperty(TradeTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
        LoadProperty(RequestDateTimeProperty, .GetValue(5))
        LoadProperty(NoOfUnitsProperty, .GetDecimal(6))
        LoadProperty(AmountProperty, .GetDecimal(7))
        LoadProperty(PercentageProperty, .GetDecimal(8))
        LoadProperty(SubmittedDateTimeProperty, .GetValue(9))
        LoadProperty(CancelledDateTimeProperty, .GetValue(10))
        LoadProperty(CancelledReasonProperty, .GetString(11))
        LoadProperty(self_linkProperty, .GetString(12))

      End With

    End Sub

#End Region

  End Class

End Namespace