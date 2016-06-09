' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports MySql.Data.MySqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class ROTransactionReport
    Inherits SingularReadOnlyBase(Of ROTransactionReport)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared policy_noProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.policy_no, "ID", "")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property policy_no() As String
      Get
        Return GetProperty(policy_noProperty)
      End Get
    End Property

    Public Shared productProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.product, "product", "")
    ''' <summary>
    ''' Gets the product value
    ''' </summary>
    <Display(Name:="product", Description:="")>
    Public ReadOnly Property product() As String
      Get
        Return GetProperty(productProperty)
      End Get
    End Property

    Public Shared transaction_typeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.transaction_type, "transaction_type", "")
    ''' <summary>
    ''' Gets the transaction_type value
    ''' </summary>
    <Display(Name:="transaction_type", Description:="")>
    Public ReadOnly Property transaction_type() As String
      Get
        Return GetProperty(transaction_typeProperty)
      End Get
    End Property

    Public Shared transaction_sub_typeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.transaction_sub_type, "transaction_sub_type", "")
    ''' <summary>
    ''' Gets the transaction_sub_type value
    ''' </summary>
    <Display(Name:="transaction_sub_type", Description:="")>
    Public ReadOnly Property transaction_sub_type() As String
      Get
        Return GetProperty(transaction_sub_typeProperty)
      End Get
    End Property

    Public Shared order_typeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.order_type, "order_type", "")
    ''' <summary>
    ''' Gets the order_type value
    ''' </summary>
    <Display(Name:="order_type", Description:="")>
    Public ReadOnly Property order_type() As String
      Get
        Return GetProperty(order_typeProperty)
      End Get
    End Property

    Public Shared amountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.amount, "amount", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="amount", Description:="")>
    Public ReadOnly Property amount() As Decimal
      Get
        Return GetProperty(amountProperty)
      End Get
    End Property

    Public Shared settlement_dateProperty As PropertyInfo(Of Date) = RegisterProperty(Of Date)(Function(c) c.settlement_date, "settlement_date")
    ''' <summary>
    ''' Gets the settlement_date value
    ''' </summary>
    <Display(Name:="settlement_date", Description:="")>
    Public ReadOnly Property settlement_date() As Date
      Get
        Return GetProperty(settlement_dateProperty)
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
        LoadProperty(policy_noProperty, .GetString(0))
        LoadProperty(productProperty, .GetString(1))
        LoadProperty(transaction_typeProperty, .GetString(2))
        LoadProperty(transaction_sub_typeProperty, .GetString(3))
        LoadProperty(order_typeProperty, .GetString(4))
        Dim tmp_amount As Decimal = 0
        Decimal.TryParse(.GetString(5), tmp_amount)
        LoadProperty(amountProperty, tmp_amount)
        LoadProperty(settlement_dateProperty, .GetDateTime(6))
      End With

    End Sub

#End Region

  End Class

End Namespace