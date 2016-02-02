' Generated 17 Dec 2015 12:19 - Singular Systems Object Generator Version 2.2.677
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
    Inherits CSBusinessBase(Of TradeRequest)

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

    Public Shared PortfolioIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PortfolioID, "Portfolio", Nothing)
    ''' <summary>
    ''' Gets and sets the Portfolio value
    ''' </summary>
    <Display(Name:="Portfolio", Description:=""),
    Required(ErrorMessage:="Portfolio required")>
  Public Property PortfolioID() As Integer?
      Get
        Return GetProperty(PortfolioIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(PortfolioIDProperty, Value)
      End Set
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
      End Set
    End Property

    Public Shared TradeTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.TradeTypeID, "Trade Type", Nothing)
    ''' <summary>
    ''' Gets and sets the Trade Type value
    ''' </summary>
    <Display(Name:="Trade Type", Description:=""),
    Required(ErrorMessage:="Trade Type required")>
  Public Property TradeTypeID() As Integer?
      Get
        Return GetProperty(TradeTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(TradeTypeIDProperty, Value)
      End Set
    End Property

    Public Shared RequestDateTimeProperty As PropertyInfo(Of Date) = RegisterProperty(Of Date)(Function(c) c.RequestDateTime, "Request Date Time")
    ''' <summary>
    ''' Gets and sets the Request Date Time value
    ''' </summary>
    <Display(Name:="Request Date Time", Description:=""),
    Required(ErrorMessage:="Request Date Time required")>
  Public Property RequestDateTime As Date
      Get
        Return GetProperty(RequestDateTimeProperty)
      End Get
      Set(ByVal Value As Date)
        SetProperty(RequestDateTimeProperty, Value)
      End Set
    End Property

    '  Public Shared NoOfUnitsProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.NoOfUnits, "No Of Units", 0D)
    '  ''' <summary>
    '  ''' Gets and sets the No Of Units value
    '  ''' </summary>
    '  <Display(Name:="No Of Units", Description:=""),
    '  Required(ErrorMessage:="No Of Units required")>
    'Public Property NoOfUnits() As Decimal
    '    Get
    '      Return GetProperty(NoOfUnitsProperty)
    '    End Get
    '    Set(ByVal Value As Decimal)
    '      SetProperty(NoOfUnitsProperty, Value)
    '    End Set
    '  End Property

    Public Shared AmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Amount, "Amount", 0D)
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
        SetProperty(AmountProperty, Value)
      End Set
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
      End Set
    End Property

#End Region

#Region " Methods "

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

      '' TODO: Add this rule
      'MyBase.AddBusinessRules()
      'ValidationRules.AddRule(AddressOf Singular.CSLALib.Rules.CompareValue, New Singular.CSLALib.Rules.Args.CompareValueArgs("NoOfUnits", 0, ">"))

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
          LoadProperty(PortfolioIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(InstrumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
          LoadProperty(TradeTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(4)))
          LoadProperty(RequestDateTimeProperty, .GetValue(5))
          'LoadProperty(NoOfUnitsProperty, .GetDecimal(6))
          LoadProperty(AmountProperty, .GetDecimal(6))
          LoadProperty(SubmittedDateTimeProperty, .GetValue(7))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, TradeRequestIDProperty)

      If Me.IsNew Then
        cm.Parameters.AddWithValue("@RecordUID", GetProperty(GuidProperty))
      End If

      cm.Parameters.AddWithValue("@UserID", Singular.Security.CurrentIdentity.UserID)
      cm.Parameters.AddWithValue("@PortfolioID", GetProperty(PortfolioIDProperty))
      cm.Parameters.AddWithValue("@InstrumentID", GetProperty(InstrumentIDProperty))
      cm.Parameters.AddWithValue("@TradeTypeID", GetProperty(TradeTypeIDProperty))
      cm.Parameters.AddWithValue("@RequestDateTime", Singular.Misc.NothingDBNull(RequestDateTime))
      'cm.Parameters.AddWithValue("@NoOfUnits", GetProperty(NoOfUnitsProperty))
      cm.Parameters.AddWithValue("@Amount", GetProperty(AmountProperty))
      cm.Parameters.AddWithValue("@SubmittedDateTime", Singular.Misc.NothingDBNull(SubmittedDateTime))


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