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
  Public Class RecurringTradeRequestDetail
    Inherits SingularBusinessBase(Of RecurringTradeRequestDetail)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared RecurringTradeRequestDetailIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.RecurringTradeRequestDetailID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property RecurringTradeRequestDetailID() As Integer
      Get
        Return GetProperty(RecurringTradeRequestDetailIDProperty)
      End Get
    End Property

    Public Shared RecurringTradeRequestIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.RecurringTradeRequestID, "Recurring Trade Request", Nothing)
    ''' <summary>
    ''' Gets the Recurring Trade Request value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
  Public ReadOnly Property RecurringTradeRequestID() As Integer?
      Get
        Return GetProperty(RecurringTradeRequestIDProperty)
      End Get
    End Property

    Public Shared InstrumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InstrumentID, "Instrument", Nothing)
    ''' <summary>
    ''' Gets and sets the Instrument value
    ''' </summary>
    <Display(Name:="Instrument", Description:="Instrument to be included for the debit order"),
    Required(ErrorMessage:="Instrument required")>
  Public Property InstrumentID() As Integer?
      Get
        Return GetProperty(InstrumentIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InstrumentIDProperty, Value)
      End Set
    End Property

    Public Shared AmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Amount, "Amount", 0D)
    ''' <summary>
    ''' Gets and sets the Amount value
    ''' </summary>
    <Display(Name:="Amount", Description:="Amount to be invested in the instrument"),
    Required(ErrorMessage:="Amount required"), Range(0.01, Double.MaxValue)>
    Public Property Amount() As Decimal
      Get
        Return GetProperty(AmountProperty)
      End Get
      Set(ByVal Value As Decimal)
        SetProperty(AmountProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Public Function GetParent() As RecurringTradeRequest

      Return CType(CType(Me.Parent, RecurringTradeRequestDetailList).Parent, RecurringTradeRequest)

    End Function

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(RecurringTradeRequestDetailIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.RecurringTradeRequestDetailID.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Recurring Trade Request Detail")
        Else
          Return String.Format("Blank {0}", "Recurring Trade Request Detail")
        End If
      Else
        Return Me.RecurringTradeRequestDetailID.ToString()
      End If

    End Function

    Public Sub MarkAsNew()

      Me.MarkNew()

    End Sub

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
      'Set any variables here, not in the constructor or NewRecurringTradeRequestDetail() method.

    End Sub

    Public Shared Function NewRecurringTradeRequestDetail() As RecurringTradeRequestDetail

      Return DataPortal.CreateChild(Of RecurringTradeRequestDetail)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

    Friend Shared Function GetRecurringTradeRequestDetail(dr As SafeDataReader) As RecurringTradeRequestDetail

      Dim r As New RecurringTradeRequestDetail()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(RecurringTradeRequestDetailIDProperty, .GetInt32(0))
          LoadProperty(RecurringTradeRequestIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(InstrumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(AmountProperty, .GetDecimal(3))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, RecurringTradeRequestDetailIDProperty)

      cm.Parameters.AddWithValue("@RecurringTradeRequestID", Me.GetParent().RecurringTradeRequestID)
      cm.Parameters.AddWithValue("@InstrumentID", GetProperty(InstrumentIDProperty))
      cm.Parameters.AddWithValue("@Amount", GetProperty(AmountProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(RecurringTradeRequestDetailIDProperty, cm.Parameters("@RecurringTradeRequestDetailID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@RecurringTradeRequestDetailID", GetProperty(RecurringTradeRequestDetailIDProperty))
    End Sub

#End Region

  End Class

End Namespace