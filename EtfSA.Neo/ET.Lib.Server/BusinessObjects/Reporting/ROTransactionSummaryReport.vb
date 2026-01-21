' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class ROTransactionReport
    Inherits SingularReadOnlyBase(Of ROTransactionReport)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared PolicyNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.PolicyNo, "ID", "")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property PolicyNo() As String
      Get
        Return GetProperty(PolicyNoProperty)
      End Get
    End Property

    Public Shared ProductProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Product, "product", "")
    ''' <summary>
    ''' Gets the product value
    ''' </summary>
    <Display(Name:="product", Description:="")>
    Public ReadOnly Property Product() As String
      Get
        Return GetProperty(ProductProperty)
      End Get
    End Property

    Public Shared TransactionTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TransactionType, "TransactionType", "")
    ''' <summary>
    ''' Gets the transaction_type value
    ''' </summary>
    <Display(Name:="transaction_type", Description:="")>
    Public ReadOnly Property TransactionType() As String
      Get
        Return GetProperty(TransactionTypeProperty)
      End Get
    End Property

    Public Shared TransactionSubTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TransactionSubType, "TransactionSubType", "")
    ''' <summary>
    ''' Gets the transaction_sub_type value
    ''' </summary>
    <Display(Name:="transaction_sub_type", Description:="")>
    Public ReadOnly Property TransactionSubType() As String
      Get
        Return GetProperty(TransactionSubTypeProperty)
      End Get
    End Property

    Public Shared OrderTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.OrderType, "OrderType", "")
    ''' <summary>
    ''' Gets the order_type value
    ''' </summary>
    <Display(Name:="order_type", Description:="")>
    Public ReadOnly Property OrderType() As String
      Get
        Return GetProperty(OrderTypeProperty)
      End Get
    End Property

    Public Shared AmountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.Amount, "Amount", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="amount", Description:="")>
    Public ReadOnly Property Amount() As Decimal
      Get
        Return GetProperty(AmountProperty)
      End Get
    End Property

    Public Shared SettlementDateProperty As PropertyInfo(Of Date) = RegisterProperty(Of Date)(Function(c) c.SettlementDate, "SettlementDate")
    ''' <summary>
    ''' Gets the settlement_date value
    ''' </summary>
    <Display(Name:="settlement_date", Description:="")>
    Public ReadOnly Property SettlementDate() As Date
      Get
        Return GetProperty(SettlementDateProperty)
      End Get
    End Property

#End Region

#Region " Methods "

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROTransactionReport(dr As SafeDataReader) As ROTransactionReport

      Dim r As New ROTransactionReport()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(PolicyNoProperty, .GetString(0))
        LoadProperty(ProductProperty, .GetString(1))
        LoadProperty(TransactionTypeProperty, .GetString(2))
        LoadProperty(TransactionSubTypeProperty, .GetString(3))
        LoadProperty(OrderTypeProperty, .GetString(4))
        Dim tmp_amount As Decimal = 0
        Decimal.TryParse(.GetString(5), tmp_amount)
        LoadProperty(AmountProperty, tmp_amount)
        LoadProperty(SettlementDateProperty, .GetDateTime(6))
      End With

    End Sub

#End Region

  End Class

End Namespace