' Generated 04 Mar 2016 12:24 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()> _
  Public Class ROInstrument
    Inherits ETReadOnlyBase(Of ROInstrument)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InstrumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InstrumentID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property InstrumentID() As Integer
      Get
        Return GetProperty(InstrumentIDProperty)
      End Get
    End Property

    Public Shared InstrumentCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InstrumentCode, "Instrument Code", "")
    ''' <summary>
    ''' Gets the Instrument Code value
    ''' </summary>
    <Display(Name:="Instrument Code", Description:="Code used to Uniquely identify an Instrument")>
  Public ReadOnly Property InstrumentCode() As String
      Get
        Return GetProperty(InstrumentCodeProperty)
      End Get
    End Property

    Public Shared InstrumentProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Instrument, "Instrument", "")
    ''' <summary>
    ''' Gets the Instrument value
    ''' </summary>
    <Display(Name:="Instrument", Description:="Instrument name. ")>
  Public ReadOnly Property Instrument() As String
      Get
        Return GetProperty(InstrumentProperty)
      End Get
    End Property

    Public Shared MoneyMarketIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.MoneyMarketInd, "Money Market", False)
    ''' <summary>
    ''' Gets the Money Market value
    ''' </summary>
    <Display(Name:="Money Market", Description:="Indicates that this Instrument is a Money market intrument which is the default instument used for holding Cash.")>
  Public ReadOnly Property MoneyMarketInd() As Boolean
      Get
        Return GetProperty(MoneyMarketIndProperty)
      End Get
    End Property

    Public Shared CashIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.CashInd, "Cash", False)
    ''' <summary>
    ''' Gets the Cash value
    ''' </summary>
    <Display(Name:="Cash", Description:="Indicates that this Instrument is a cash holding instrument.")>
    Public ReadOnly Property CashInd() As Boolean
      Get
        Return GetProperty(CashIndProperty)
      End Get
    End Property

    Public Shared OldIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.OldInd, "Old", False)
    ''' <summary>
    ''' Gets the Old value
    ''' </summary>
    <Display(Name:="Old", Description:="Used to mark instruments that are no longer available.")>
    Public ReadOnly Property OldInd() As Boolean
      Get
        Return GetProperty(OldIndProperty)
      End Get
    End Property

    Public Shared IsTradeableProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.IsTradeable, "Is Tradeable?", True)
    ''' <summary>
    ''' Gets and sets the IsTradeable value
    ''' </summary>
    Public ReadOnly Property IsTradeable() As Boolean
      Get
        Return GetProperty(IsTradeableProperty)
      End Get
    End Property

    Public Shared BuyPriceProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.BuyPrice, "Amount", CDec(0))
    ''' <summary>
    ''' Gets and sets the Amount value
    ''' </summary>
    <Display(Name:="Buy Price", Description:="", AutoGenerateField:=False)>
    Public ReadOnly Property BuyPrice() As Decimal
      Get
        Return GetProperty(BuyPriceProperty)
      End Get
    End Property

    Public Shared SellPriceProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.SellPrice, "Amount", CDec(0))
    ''' <summary>
    ''' Gets and sets the Amount value
    ''' </summary>
    <Display(Name:="Sell Price", Description:="", AutoGenerateField:=False)>
    Public ReadOnly Property SellPrice() As Decimal
      Get
        Return GetProperty(SellPriceProperty)
      End Get
    End Property

    Public Shared UnderlyingInstrumentsCountProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.UnderlyingInstrumentsCount, "Underlying Instruments Count")
    ''' <summary>
    ''' Gets the Underlying Instruments Count value, this is the number of instruments linked to a Model Portfolio
    ''' </summary>
    Public ReadOnly Property UnderlyingInstrumentsCount() As Integer
      Get
        Return GetProperty(UnderlyingInstrumentsCountProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InstrumentIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.Instrument

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Friend Shared Function GetROInstrument(dr As SafeDataReader) As ROInstrument

      Dim r As New ROInstrument()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InstrumentIDProperty, .GetInt32(0))
        LoadProperty(InstrumentCodeProperty, .GetString(1))
        LoadProperty(InstrumentProperty, .GetString(2))
        LoadProperty(MoneyMarketIndProperty, .GetBoolean(3))
        LoadProperty(CashIndProperty, .GetBoolean(4))
        LoadProperty(OldIndProperty, .GetBoolean(5))
        LoadProperty(BuyPriceProperty, .GetDecimal(6))
        LoadProperty(SellPriceProperty, .GetDecimal(7))
        LoadProperty(IsTradeableProperty, .GetBoolean(9))
        LoadProperty(UnderlyingInstrumentsCountProperty, .GetInt32(10))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace